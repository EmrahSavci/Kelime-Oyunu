using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class OpenChest : MonoBehaviour
{
    [SerializeField] private VideoPlayer chestOpenVideo;
    [SerializeField] private Button openChestButton;
    [SerializeField] private Button collectRewardButton;

    [SerializeField] private ChestReward[] chestReward;
    [SerializeField] private GameObject rewardIconTrailPrefab;
    [SerializeField] private Transform rewardIconTrailSpawnPos;
    [SerializeField] private Transform[] rewardIconTrailTargetPos;
    [SerializeField] private List<BuildRewardData> buildRewardDatas;
    private void OnEnable()
    {
        buildRewardDatas.Clear();
    }
    void Start()
    {
        openChestButton.onClick.RemoveAllListeners();
        openChestButton.onClick.AddListener(() =>
        {
            chestOpenVideo.gameObject.SetActive(true);
            chestOpenVideo.Play();
            openChestButton.gameObject.SetActive(false);
         OnVideoFinished();

        });
        //OnVideoFinished();
    }
    public void SetBuildRewards(BuildRewardData buildRewardData)
    {
        buildRewardDatas.Add(buildRewardData);
        
    }
    public void OnVideoFinished()
    {
        //collectRewardButton.gameObject.SetActive(true);
       // chestOpenVideo.gameObject.SetActive(false);
        // Ödül simgesi animasyonunu başlat
        PlayRewardIconTrailAnimation();
    }

    private async void PlayRewardIconTrailAnimation()
    {
        await UniTask.WaitUntil(() => !chestOpenVideo.isPlaying);

        int TargetIndex = 0;
        for (int i = 0; i < rewardIconTrailTargetPos.Length; i++)
        {
            GameObject trail = Instantiate(rewardIconTrailPrefab, rewardIconTrailSpawnPos.position, Quaternion.identity);
            trail.transform.parent = transform;
            LeanTween.move(trail, rewardIconTrailTargetPos[i].position, 1f).setEase(LeanTweenType.easeInOutQuad).setOnComplete(() =>
            {
                Destroy(trail);
                LeanTween.scale(rewardIconTrailTargetPos[TargetIndex].gameObject, Vector3.one , 0.5f).setEase(LeanTweenType.easeOutBack);
                TargetIndex++;
            });
            chestReward[i].Init(buildRewardDatas[i].rewardIcon, buildRewardDatas[i].rewardName, buildRewardDatas[i].rewardCount);//CardData ile eşleştir //Kart üzerinde görünecek bilgileri gönderiyoruz
            await UniTask.Delay(500); // Her bir ödül simgesi için 0.5 saniye bekle
        }
    }
}
