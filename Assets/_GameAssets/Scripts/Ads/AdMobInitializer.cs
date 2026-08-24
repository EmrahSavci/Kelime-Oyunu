using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

public class AdMobInitializer : MonoBehaviour
{
    public static AdMobInitializer Instance { get; private set; }

    public bool IsInitialized { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Vibration.Init();
        Initialize();
    }

    private void Initialize()
    {
        RequestConfiguration requestConfiguration =
            new RequestConfiguration
            {
                TagForChildDirectedTreatment =
                    TagForChildDirectedTreatment.True,

                MaxAdContentRating =
                    MaxAdContentRating.G
            };

        MobileAds.SetRequestConfiguration(
            requestConfiguration
        );

        MobileAds.Initialize(initStatus =>
        {
            if (initStatus == null)
            {
                Debug.LogError(
                    "AdMob initialization failed."
                );

                return;
            }

            Debug.Log(
                "AdMob initialized."
            );

            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                IsInitialized = true;

                if (InterstitialAdManager.Instance != null)
                    InterstitialAdManager.Instance.LoadAd();

                if (RewardedAdManager.Instance != null)
                    RewardedAdManager.Instance.LoadAd();
            });
        });
    }
}