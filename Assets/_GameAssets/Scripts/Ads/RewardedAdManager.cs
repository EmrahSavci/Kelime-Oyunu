using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;

public class RewardedAdManager : MonoBehaviour
{
    public static RewardedAdManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField]
    private bool useTestAds = true;

    [Header("Android")]
    [SerializeField]
    private string androidAdUnitId;

    [Header("iOS")]
    [SerializeField]
    private string iosAdUnitId;


    private const string AndroidTestId =
        "ca-app-pub-3940256099942544/5224354917";

    private const string IOSTestId =
        "ca-app-pub-3940256099942544/1712485313";


    private RewardedAd rewardedAd;

    private bool isLoading;


    // Ödül bilgileri
    private int pendingRewardAmount;

    private RectTransform
        pendingCoinStartPosition;


    private bool rewardEarned;

    private bool adClosed;

    private bool rewardGiven;


    private void Awake()
    {
       
        Instance = this;

        
    }


    private void Start()
    {
        if (AdMobInitializer.Instance != null &&
            AdMobInitializer.Instance.IsInitialized)
        {
            LoadAd();
        }
    }


    // ========================================
    // LOAD
    // ========================================

    public void LoadAd()
    {
        if (isLoading)
            return;


        if (rewardedAd != null &&
            rewardedAd.CanShowAd())
        {
            return;
        }


        DestroyCurrentAd();


        isLoading = true;


        AdRequest request =
            new AdRequest();


        RewardedAd.Load(
            GetAdUnitId(),
            request,
            (RewardedAd ad, LoadAdError error) =>
            {
                isLoading = false;


                if (error != null)
                {
                    Debug.LogWarning(
                        "Rewarded load failed: " +
                        error
                    );

                    return;
                }


                if (ad == null)
                    return;


                rewardedAd = ad;


                RegisterEvents(ad);


                Debug.Log(
                    "Rewarded loaded."
                );
            }
        );
    }


    // ========================================
    // SHOW
    // ========================================

    public void ShowGoldReward(
        int rewardAmount,
        RectTransform coinStartPosition)
    {
        if (rewardAmount <= 0)
        {
            Debug.LogWarning(
                "Reward amount yanlış."
            );

            return;
        }


        if (rewardedAd == null ||
            !rewardedAd.CanShowAd())
        {
            Debug.Log(
                "Rewarded reklam hazır değil."
            );

            LoadAd();

            return;
        }


        pendingRewardAmount =
            rewardAmount;

        pendingCoinStartPosition =
            coinStartPosition;


        rewardEarned = false;

        adClosed = false;

        rewardGiven = false;


        rewardedAd.Show(
            reward =>
            {
                /*
                 * Bu callback geldiyse
                 * oyuncu ödülü hak etti.
                 */
                rewardEarned = true;

                Debug.Log(
                    "User earned rewarded ad."
                );


                TryGiveReward();
            }
        );
    }
    public void ShowPuzzleAds(Action action)
    {
        rewardedAd.Show(
            reward =>
            {
                action?.Invoke();
                rewardEarned = true;

                Debug.Log(
                    "User earned rewarded ad."
                );


                TryGiveReward();
            }
        );
    }

    // ========================================
    // EVENTS
    // ========================================

    private void RegisterEvents(
        RewardedAd ad)
    {
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log(
                "Rewarded opened."
            );
        };


        ad.OnAdFullScreenContentClosed += () =>
        {
            adClosed = true;


            TryGiveReward();


            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                DestroyCurrentAd();

                LoadAd();
            });
        };


        ad.OnAdFullScreenContentFailed +=
            error =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.LogWarning(
                        "Rewarded show failed: " +
                        error
                    );


                    DestroyCurrentAd();

                    LoadAd();
                });
            };
    }


    // ========================================
    // REWARD
    // ========================================

    private void TryGiveReward()
    {
        /*
         * Reklam kapanmış olmalı.
         */
        if (!adClosed)
            return;


        /*
         * Google ödül callback'i
         * göndermiş olmalı.
         */
        if (!rewardEarned)
            return;


        /*
         * Aynı reklam iki kere
         * ödül vermesin.
         */
        if (rewardGiven)
            return;


        rewardGiven = true;


        int rewardAmount =
            pendingRewardAmount;


        RectTransform startPosition =
            pendingCoinStartPosition;


        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            GiveGoldReward(
                rewardAmount,
                startPosition
            );
        });
    }


    private void GiveGoldReward(
        int amount,
        RectTransform startPosition)
    {
        /*
         * CoinEarnAnimation zaten
         * animasyon sonunda:
         *
         * CoinManager.Instance.AddGold(amount)
         *
         * çalıştırdığı için burada ayrıca
         * AddGold kullanmıyoruz.
         */

        if (CoinEarnAnimation.Instance != null &&
            startPosition != null)
        {
            CoinEarnAnimation.Instance.Play(
                amount,
                startPosition
            );

            return;
        }


        /*
         * Coin animasyonu yoksa
         * direkt ödülü ver.
         */
        CoinManager.Instance.AddGold(
            amount
        );
    }


    // ========================================
    // READY
    // ========================================

    public bool IsReady()
    {
        return rewardedAd != null &&
               rewardedAd.CanShowAd();
    }


    // ========================================
    // DESTROY
    // ========================================

    private void DestroyCurrentAd()
    {
        if (rewardedAd == null)
            return;


        rewardedAd.Destroy();

        rewardedAd = null;
    }


    // ========================================
    // ID
    // ========================================

    private string GetAdUnitId()
    {
#if UNITY_ANDROID

        return useTestAds
            ? AndroidTestId
            : androidAdUnitId;

#elif UNITY_IOS

        return useTestAds
            ? IOSTestId
            : iosAdUnitId;

#else

        return AndroidTestId;

#endif
    }


    private void OnDestroy()
    {
        DestroyCurrentAd();

        if (Instance == this)
            Instance = null;
    }
}