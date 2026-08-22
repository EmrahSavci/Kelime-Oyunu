using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

public class DailyRewardManager : MonoBehaviour
{
    [Serializable]
    public class DailyRewardItem
    {
        public Button button;
        public Image backgroundImage;
        public TMP_Text rewardText;

        public int rewardAmount;

        
    }

    [Header("Daily Rewards")]
    [SerializeField] private DailyRewardItem[] rewards;
    [SerializeField] private GameObject dailyRewardPanel;
    [SerializeField] private Animator dailyButtonsBgAnimator;
    private  string ClaimedCountKey = "DailyReward_ClaimedCount";
    private  string LastClaimDateKey = "DailyReward_LastClaimDate";

    [Header("Button Sprites")]
    public Sprite claimedSprite;     // Yeşil
    public Sprite claimableSprite;   // Sarı
    public Sprite lockedSprite;      // Gri

    private int claimedCount;
    private string lastClaimDate;

    private void Start()
    {
        LoadData();

        CheckNewRewardCycle();

        SetupButtons();

        RefreshUI();
    }
    public void ShowDailyRewardPanel()
    {
        dailyRewardPanel.SetActive(true);
        dailyButtonsBgAnimator.Play("Open");
    }
    private async void LoadData()
    {
        claimedCount = PlayerPrefs.GetInt(ClaimedCountKey, 0);
        lastClaimDate = PlayerPrefs.GetString(LastClaimDateKey, "");

        await UniTask.Delay(3000);
        if (!HasClaimedToday())
            ShowDailyRewardPanel();
    }

    private void SetupButtons()
    {
        for (int i = 0; i < rewards.Length; i++)
        {
            int index = i;

            rewards[i].button.onClick.AddListener(() =>
            {
                ClaimReward(index);
            });

            if (rewards[i].rewardText != null)
                rewards[i].rewardText.text = "x" + rewards[i].rewardAmount;
        }
    }

    private void ClaimReward(int index)
    {
        // Sadece sıradaki ödül alınabilir
        if (index != claimedCount)
            return;

        // Bugün zaten ödül alınmışsa tekrar alınamaz
        if (HasClaimedToday())
            return;


        int rewardAmount =
        rewards[index].rewardAmount;

        // Tekrar basılmasını engelle
        rewards[index].button.interactable = false;

        RectTransform startPosition =
            rewards[index]
            .backgroundImage
            .rectTransform;

        CoinEarnAnimation.Instance.Play(
            rewardAmount,
            startPosition,
            () =>
            {
                claimedCount++;

                lastClaimDate =
                    GetTodayDate();

                SaveData();

                RefreshUI();
            }
        );
    }

    private void RefreshUI()
    {
        bool claimedToday = HasClaimedToday();

        for (int i = 0; i < rewards.Length; i++)
        {
            DailyRewardItem item = rewards[i];

            // Daha önce alınmış ödüller
            if (i < claimedCount)
            {
                item.backgroundImage.sprite = claimedSprite;
                //item.button.interactable = false;
            }

            // Şu an alınması gereken ödül
            else if (i == claimedCount && !claimedToday)
            {
                item.backgroundImage.sprite = claimableSprite;
                item.button.interactable = true;
            }

            // Gelecek ödüller
            else
            {
                item.backgroundImage.sprite =lockedSprite;
                //item.button.interactable = false;
            }
        }
    }

    private bool HasClaimedToday()
    {
        if (string.IsNullOrEmpty(lastClaimDate))
            return false;

        return lastClaimDate == GetTodayDate();
    }

    private string GetTodayDate()
    {
        return DateTime.Now.ToString("yyyy-MM-dd");
    }

    private void CheckNewRewardCycle()
    {
        // 7 günlük döngü bittiyse ve yeni bir güne geçildiyse
        // tekrar Day 1'den başlat.
        if (claimedCount >= rewards.Length && !HasClaimedToday())
        {
            claimedCount = 0;

            PlayerPrefs.SetInt(ClaimedCountKey, claimedCount);
            PlayerPrefs.Save();
        }
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt(ClaimedCountKey, claimedCount);
        PlayerPrefs.SetString(LastClaimDateKey, lastClaimDate);
        PlayerPrefs.Save();
    }

    private void AddCoins(int amount)
    {
        
        CoinManager.Instance.AddGold(amount);
    }
}