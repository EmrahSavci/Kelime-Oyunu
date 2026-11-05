using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
public class OpenChest : MonoBehaviour
{
    [SerializeField] private VideoPlayer chestOpenVideo;
    [SerializeField] private Button openChestButton;
    [SerializeField] private Button collectRewardButton;
    [SerializeField] private Button gotoGameButton;
    [SerializeField] private ChestReward[] chestReward;
    [SerializeField] private List<ChestReward> chestRewardList;
    [SerializeField] private GameObject rewardIconTrailPrefab;
    [SerializeField] private Transform rewardIconTrailSpawnPos;
    [SerializeField] private Transform[] rewardIconTrailTargetPos;
    [SerializeField] private ParticleSystem starsParticle;
    [SerializeField] private List<BuildRewardData> buildRewardDatas = new List<BuildRewardData>();
    [SerializeField] private float trailMoveDuration = 1f;
    [SerializeField] private float trailSpawnInterval = 0.35f;
    [SerializeField] private float cardRevealDuration = 0.8f;

    private readonly List<GameObject> activeTrails = new List<GameObject>();
    private RawImage videoImage;
    private bool playbackRequested;
    private bool firstFrameReceived;
    private bool preparing;
    private bool opening;
    private bool videoEnded;
    private bool rewardsStarted;

    private void Awake()
    {
        openChestButton.onClick.RemoveAllListeners();
        openChestButton.onClick.AddListener(Open);

        collectRewardButton.onClick.RemoveAllListeners();
        collectRewardButton.onClick.AddListener(CollectRewards);

        gotoGameButton.onClick.RemoveAllListeners();
        gotoGameButton.onClick.AddListener(GotoGame);

        videoImage = chestOpenVideo.GetComponent<RawImage>();
        chestOpenVideo.playOnAwake = false;
    }

    private void OnEnable()
    {
        buildRewardDatas.Clear();
        chestRewardList.Clear();
        playbackRequested = firstFrameReceived = preparing = opening = videoEnded = rewardsStarted = false;
        openChestButton.gameObject.SetActive(true);
        openChestButton.interactable = true;
        collectRewardButton.gameObject.SetActive(false);
        gotoGameButton.gameObject.SetActive(false);
        foreach (var card in chestReward)
            if (card != null) card.ResetReveal();

        chestOpenVideo.prepareCompleted += OnVideoPrepared;
        chestOpenVideo.frameReady += OnVideoFrameReady;
        chestOpenVideo.loopPointReached += HandleVideoEnded;
        chestOpenVideo.errorReceived += OnVideoError;
        chestOpenVideo.playOnAwake = false;
        chestOpenVideo.isLooping = false;
        chestOpenVideo.waitForFirstFrame = true;
        chestOpenVideo.skipOnDrop = false;
        chestOpenVideo.sendFrameReadyEvents = true;
        chestOpenVideo.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
        chestOpenVideo.playbackSpeed = 1f;
        if (videoImage != null) videoImage.enabled = false;
        chestOpenVideo.Stop();
        ClearVideoTexture();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        chestOpenVideo.prepareCompleted -= OnVideoPrepared;
        chestOpenVideo.frameReady -= OnVideoFrameReady;
        chestOpenVideo.loopPointReached -= HandleVideoEnded;
        chestOpenVideo.errorReceived -= OnVideoError;
        chestOpenVideo.Stop();
        if (videoImage != null) videoImage.enabled = false;
        foreach (var trail in activeTrails)
        {
            if (trail == null) continue;
            LeanTween.cancel(trail);
            Destroy(trail);
        }
        activeTrails.Clear();
        foreach (var card in chestReward)
            if (card != null) card.ResetReveal();
        playbackRequested = firstFrameReceived = preparing = opening = videoEnded = rewardsStarted = false;
    }

    public void SetBuildRewards(BuildRewardData buildRewardData)
    {
        buildRewardDatas.Add(buildRewardData);
    }

    private void Open()
    {
        if (opening || rewardsStarted) return;
        opening = true;
        openChestButton.interactable = false;
        openChestButton.gameObject.SetActive(false);
        BeginPrepare();
    }

    private void BeginPrepare()
    {
        playbackRequested = firstFrameReceived = false;
        if (videoImage != null) videoImage.enabled = false;
        chestOpenVideo.gameObject.SetActive(true);
        chestOpenVideo.Stop();
        ClearVideoTexture();
        preparing = true;
        chestOpenVideo.Prepare();
        StartCoroutine(WaitForPreparation());
    }
    private IEnumerator WaitForPreparation()
    {
        float deadline = Time.realtimeSinceStartup + 20f;
        while (preparing && Time.realtimeSinceStartup < deadline)
            yield return null;
        if (preparing)
            OnVideoError(chestOpenVideo, "Video preparation timed out.");
    }

    private void OnVideoPrepared(VideoPlayer player)
    {
        preparing = false;
        if (opening) PlayPreparedVideo();
    }

    private void PlayPreparedVideo()
    {
        if (playbackRequested || !opening) return;
        playbackRequested = true;
        StartCoroutine(StartPreparedVideo());
    }

    private IEnumerator StartPreparedVideo()
    {
        // Stop + fresh Prepare already reset time to zero. A redundant seek here can pause playback.
        // Let preparation finish its native state transition before requesting playback.
        yield return null;
        if (!opening || !chestOpenVideo.isPrepared) yield break;
        chestOpenVideo.Play();
    }

    private void ClearVideoTexture()
    {
        if (chestOpenVideo.targetTexture == null) return;
        var previous = RenderTexture.active;
        try
        {
            RenderTexture.active = chestOpenVideo.targetTexture;
            GL.Clear(true, true, Color.clear);
        }
        finally
        {
            RenderTexture.active = previous;
        }
    }

    private void OnVideoFrameReady(VideoPlayer player, long frameIndex)
    {
        if (!playbackRequested || !opening || rewardsStarted) return;
        firstFrameReceived = true;
        if (videoImage != null) videoImage.enabled = true;
    }

    private void HandleVideoEnded(VideoPlayer player)
    {
        if (!opening || !playbackRequested || !firstFrameReceived || rewardsStarted) return;
        videoEnded = true;
        OnVideoFinished();
    }

    public void OnVideoFinished()
    {
        // isPlaying is also false while preparing; only the end-of-clip event may unlock rewards.
        if (!opening || !videoEnded || rewardsStarted) return;
        rewardsStarted = true;
        StartCoroutine(PlayRewardIconTrailAnimation());
    }

    private void OnVideoError(VideoPlayer player, string message)
    {
        Debug.LogError("Chest video playback failed: " + message, this);
        playbackRequested = firstFrameReceived = preparing = opening = false;
        chestOpenVideo.Stop();
        if (videoImage != null) videoImage.enabled = false;
        openChestButton.gameObject.SetActive(true);
        openChestButton.interactable = true;
    }

    private IEnumerator PlayRewardIconTrailAnimation()
    {
        int count = Mathf.Min(buildRewardDatas.Count, Mathf.Min(chestReward.Length, rewardIconTrailTargetPos.Length));
        if (count == 0 || rewardIconTrailPrefab == null || rewardIconTrailSpawnPos == null)
        {
            Debug.LogError("Chest reward animation is missing rewards, targets or a trail prefab.", this);
            yield break;
        }

        int completed = 0;
        Canvas.ForceUpdateCanvases();
        chestRewardList.Clear();
        for (int i = 0; i < count; i++)
        {
            var card = chestReward[i];
            var target = rewardIconTrailTargetPos[i];
            var reward = buildRewardDatas[i];
            if (card == null || target == null || reward == null)
            {
                completed++;
                continue;
            }
            chestRewardList.Add(card);
            card.Init(reward.rewardIcon, reward.rewardName, reward.rewardCount, reward.rewardType);
           // var trail = Instantiate(rewardIconTrailPrefab, rewardIconTrailSpawnPos.position, Quaternion.identity, transform);
          //  trail.transform.localScale = Vector3.one * 150;
            //trail.transform.SetParent(transform, true);
           // activeTrails.Add(trail);
            //foreach (var particles in trail.GetComponentsInChildren<ParticleSystem>())
            //{
            //    var main = particles.main;
            //    main.useUnscaledTime = true;
            //}
            card.Reveal(cardRevealDuration, () => completed++);
            SoundManager.Instance.PlayRewardShow();
            //LeanTween.move(trail, target.position, Mathf.Max(0.01f, trailMoveDuration))
            //    .setIgnoreTimeScale(true).setEase(LeanTweenType.easeInOutQuad).setOnComplete(() =>
            //    {
            //        activeTrails.Remove(trail);
            //          Destroy(trail);

            //    });
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, trailSpawnInterval));
        }
        starsParticle.Play();
        yield return new WaitUntil(() => completed >= count);
        collectRewardButton.gameObject.SetActive(true);
        GetComponentInParent<Discovery>().topPanel.gameObject.SetActive(true);
        TopPanel.Instance.ShowCoinArea();

    }
    public async void CollectRewards()
    {
        // Implement reward collection logic here
        Debug.Log("Rewards collected!");
        collectRewardButton.gameObject.SetActive(false);
        
        int completed = 0;
        foreach (var card in chestRewardList)
        {
            if (card != null)
            {
                card.CollectReward(() => completed++);
            }
        }
        if (gotoGameButton.gameObject.activeSelf == false)
        {
            await UniTask.Delay(3000);
            gotoGameButton.gameObject.SetActive(true);
        }
        await UniTask.WaitUntil(() => completed >= chestRewardList.Count);
        gotoGameButton.gameObject.SetActive(true);

    }
   public void GotoGame()
    {
        // Implement logic to go to the game scene or main menu
        gameObject.SetActive(false);
        Discovery.Instance.ShowDiscoveryInfo();
        //transform.parent.gameObject.SetActive(false);
       // TopPanel.Instance.ShowAllArea();
    }
}
