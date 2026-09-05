using System;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

public class InterstitialAdManager : MonoBehaviour
{
    public static InterstitialAdManager Instance { get; private set; }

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
        "ca-app-pub-3940256099942544/1033173712";

    private const string IOSTestId =
        "ca-app-pub-3940256099942544/4411468910";


    private InterstitialAd interstitialAd;

    private bool isLoading;

    private Action onAdClosed;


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

        if (interstitialAd != null &&
            interstitialAd.CanShowAd())
        {
            return;
        }

        DestroyCurrentAd();

        isLoading = true;

        AdRequest request =
            new AdRequest();

        InterstitialAd.Load(
            GetAdUnitId(),
            request,
            (InterstitialAd ad, LoadAdError error) =>
            {
                isLoading = false;

                if (error != null)
                {
                    Debug.LogWarning(
                        "Interstitial load failed: " +
                        error
                    );

                    return;
                }

                if (ad == null)
                    return;

                interstitialAd = ad;

                RegisterEvents(ad);

                Debug.Log(
                    "Interstitial loaded."
                );
            }
        );
    }


    // ========================================
    // SHOW
    // ========================================

    public void ShowAd(
        Action closedCallback = null)
    {
        // Remove Ads kontrolü
        if (IAPManager.Instance != null &&
            IAPManager.Instance.AdsRemoved)
        {
            closedCallback?.Invoke();

            return;
        }


        if (interstitialAd != null &&
            interstitialAd.CanShowAd())
        {
            onAdClosed =
                closedCallback;

            interstitialAd.Show();
        }
        else
        {
            Debug.Log(
                "Interstitial hazır değil."
            );

            // Oyuncunun akışını durdurma.
            closedCallback?.Invoke();

            LoadAd();
        }
    }


    // ========================================
    // EVENTS
    // ========================================

    private void RegisterEvents(
        InterstitialAd ad)
    {
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log(
                "Interstitial opened."
            );
        };


        ad.OnAdFullScreenContentClosed += () =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log(
                    "Interstitial closed."
                );

                Action callback =
                    onAdClosed;

                onAdClosed = null;


                DestroyCurrentAd();

                // Sonraki reklamı hazırla
                LoadAd();

                GameManager.Instance.interstitialAdsShowCount = 0;
                callback?.Invoke();
            });
        };


        ad.OnAdFullScreenContentFailed +=
            error =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.LogWarning(
                        "Interstitial show failed: " +
                        error
                    );

                    Action callback =
                        onAdClosed;

                    onAdClosed = null;

                    DestroyCurrentAd();

                    LoadAd();

                    callback?.Invoke();
                });
            };
    }


    // ========================================
    // READY
    // ========================================

    public bool IsReady()
    {
        return interstitialAd != null &&
               interstitialAd.CanShowAd();
    }


    // ========================================
    // DESTROY
    // ========================================

    private void DestroyCurrentAd()
    {
        if (interstitialAd == null)
            return;

        interstitialAd.Destroy();

        interstitialAd = null;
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