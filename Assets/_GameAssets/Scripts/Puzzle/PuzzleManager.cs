using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [SerializeField] private PuzzleBase[] civilizationPuzzles;
    [SerializeField] private TextMeshProUGUI civilizationPuzzleTitle;
    [SerializeField] private TextMeshProUGUI civilizationPuzzleDesc;

    [SerializeField] private Button resetButton;
    [SerializeField] private Button puzzleSkipAdsButton;
    [SerializeField] private Button puzzleSlipAdsButton_2;
    [SerializeField] private Button puzzleRestartButton;
    [SerializeField] private Animator puzzleTimerAnimation;

    [SerializeField] private GameObject timerEndPanel;
    [SerializeField] private WepPersTimer wepPersTimer;
    [SerializeField] private GameObject infoText;
    private const float BaseAnimationDuration = 60f;
    float duration = 60f;
    private void Awake()
    {
        Instance = this;
    }
    private async void OnEnable()
    {

        await UniTask.Delay(4000);
        wepPersTimer.RestartTimer();
      infoText.SetActive(false);
       
    }

    public async void GetPuzzleInfo(CivilizationType civilizationType)
    {
        gameObject.SetActive(true);
         duration = 60f;
        foreach (var item in civilizationPuzzles)
        {
            item.gameObject.SetActive(false);
            if (item.CivilizationType == civilizationType)
            {
                item.gameObject.SetActive(true);
                civilizationPuzzleTitle.text = item.civilizationPuzzleTitle;
                civilizationPuzzleDesc.text = item.civilizationPuzzleDescription;
                duration = item.GetPuzzleDuration();
            }

        }
        
       
    }
    void ResetTimerBar()
    {
        float animationSpeed = BaseAnimationDuration / duration;

        puzzleTimerAnimation.SetFloat("TimerSpeed", animationSpeed);

        puzzleTimerAnimation.Play("Puzzle Timer", 0, 0f);
    }
    public void ResetPuzzle(Action action)
    {
        resetButton.onClick.RemoveAllListeners();
        resetButton.onClick.AddListener(() => action?.Invoke());

        puzzleRestartButton.onClick.RemoveAllListeners();
        puzzleRestartButton.onClick.AddListener(() => { action?.Invoke(); ResetTimerBar(); });
    }
    public void PuzzleComplete(Action action)
    {
        puzzleSkipAdsButton.onClick.RemoveAllListeners();
        puzzleSkipAdsButton.onClick.AddListener(() => RewardedAdManager.Instance.ShowPuzzleAds(action));

        puzzleSlipAdsButton_2.onClick.RemoveAllListeners();
        puzzleSlipAdsButton_2.onClick.AddListener(() => RewardedAdManager.Instance.ShowPuzzleAds(action));

    }
   
}
