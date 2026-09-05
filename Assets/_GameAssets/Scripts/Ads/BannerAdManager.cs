using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

public class BannerAdManager : MonoBehaviour
{
    public static BannerAdManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private bool useTestAds = true;

    [Tooltip("Oyun açıldığında banner otomatik gösterilsin mi?")]
    [SerializeField] private bool showBannerOnStart = true;

    [Header("Banner Position")]
    [SerializeField] private bool showAtBottom = true;

    [Header("Android")]
    [SerializeField] private string androidAdUnitId;

    [Header("iOS")]
    [SerializeField] private string iosAdUnitId;


    // =====================================================
    // GOOGLE TEST IDS
    // =====================================================

    private const string AndroidTestId =
        "ca-app-pub-3940256099942544/6300978111";

    private const string IOSTestId =
        "ca-app-pub-3940256099942544/2934735716";


    // =====================================================
    // PRIVATE
    // =====================================================

    private BannerView bannerView;

    private bool isLoaded;
    private bool isLoading;

    /*
     * Sahne değişse bile banner'ın görünür
     * olması gerekip gerekmediğini saklarız.
     */
    private bool shouldBeVisible;


    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded +=
            OnSceneLoaded;
    }


    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        shouldBeVisible =
            showBannerOnStart;

        StartCoroutine(
            WaitForAdMobInitialization()
        );
    }


    // =====================================================
    // WAIT ADMOB
    // =====================================================

    private IEnumerator WaitForAdMobInitialization()
    {
        Debug.Log(
            "BANNER -> AdMob initialization bekleniyor."
        );


        // AdMobInitializer oluşmasını bekle
        while (AdMobInitializer.Instance == null)
        {
            yield return null;
        }


        // SDK initialize olmasını bekle
        while (!AdMobInitializer.Instance.IsInitialized)
        {
            yield return null;
        }


        Debug.Log(
            "BANNER -> AdMob hazır."
        );


        if (shouldBeVisible)
        {
            LoadBanner();
        }
    }


    // =====================================================
    // LOAD
    // =====================================================

    public void LoadBanner()
    {
        if (isLoading)
            return;


        // Remove Ads satın alınmışsa
        if (IsAdsRemoved())
        {
            Debug.Log(
                "BANNER -> Remove Ads aktif."
            );

            DestroyBanner();

            return;
        }


        /*
         * Hazır ve çalışan banner varsa
         * tekrar oluşturmaya gerek yok.
         */
        if (bannerView != null &&
            isLoaded)
        {
            if (shouldBeVisible)
            {
                bannerView.Show();
            }

            return;
        }


        DestroyBanner();


        isLoading = true;
        isLoaded = false;


        string adUnitId =
            GetAdUnitId();


        Debug.Log(
            "BANNER -> Load başlıyor: " +
            adUnitId
        );


        AdPosition position =
            showAtBottom
                ? AdPosition.Bottom
                : AdPosition.Top;


        /*
         * Standart 320x50 Banner
         */
        bannerView =
            new BannerView(
                adUnitId,
                AdSize.Banner,
                position
            );


        RegisterEvents();


        /*
         * Reklam yüklenmeden önce
         * görünürlük durumuna göre gizle.
         */
        if (!shouldBeVisible)
        {
            bannerView.Hide();
        }


        AdRequest request =
            new AdRequest();


        bannerView.LoadAd(
            request
        );
    }


    // =====================================================
    // EVENTS
    // =====================================================

    private void RegisterEvents()
    {
        if (bannerView == null)
            return;


        // -----------------------------------------
        // LOADED
        // -----------------------------------------

        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log(
                "BANNER -> Başarıyla yüklendi."
            );


            MobileAdsEventExecutor.ExecuteInUpdate(
                () =>
                {
                    isLoading = false;
                    isLoaded = true;


                    if (IsAdsRemoved())
                    {
                        DestroyBanner();
                        return;
                    }


                    if (shouldBeVisible)
                    {
                        bannerView?.Show();

                        Debug.Log(
                            "BANNER -> Gösteriliyor."
                        );
                    }
                    else
                    {
                        bannerView?.Hide();
                    }
                }
            );
        };


        // -----------------------------------------
        // LOAD FAILED
        // -----------------------------------------

        bannerView.OnBannerAdLoadFailed +=
            error =>
            {
                Debug.LogError(
                    "BANNER -> Load failed:\n" +
                    error
                );


                isLoading = false;
                isLoaded = false;
            };


        // -----------------------------------------
        // IMPRESSION
        // -----------------------------------------

        bannerView.OnAdImpressionRecorded +=
            () =>
            {
                Debug.Log(
                    "BANNER -> Impression."
                );
            };


        // -----------------------------------------
        // CLICK
        // -----------------------------------------

        bannerView.OnAdClicked +=
            () =>
            {
                Debug.Log(
                    "BANNER -> Click."
                );
            };


        // -----------------------------------------
        // FULL SCREEN OPEN
        // -----------------------------------------

        bannerView.OnAdFullScreenContentOpened +=
            () =>
            {
                Debug.Log(
                    "BANNER -> Full screen opened."
                );
            };


        // -----------------------------------------
        // FULL SCREEN CLOSED
        // -----------------------------------------

        bannerView.OnAdFullScreenContentClosed +=
            () =>
            {
                Debug.Log(
                    "BANNER -> Full screen closed."
                );
            };
    }


    // =====================================================
    // SHOW
    // =====================================================

    public void ShowBanner()
    {
        Debug.Log(
            "BANNER -> ShowBanner()"
        );


        shouldBeVisible = true;


        if (IsAdsRemoved())
        {
            Debug.Log(
                "BANNER -> Remove Ads aktif, gösterilmiyor."
            );

            DestroyBanner();

            return;
        }


        /*
         * Banner yoksa yeniden yükle.
         */
        if (bannerView == null)
        {
            LoadBanner();
            return;
        }


        /*
         * Banner henüz yükleniyorsa
         * OnBannerAdLoaded geldiğinde
         * shouldBeVisible true olduğu için
         * otomatik gösterilecek.
         */
        if (!isLoaded)
        {
            Debug.Log(
                "BANNER -> Henüz yükleniyor."
            );

            return;
        }


        bannerView.Show();


        Debug.Log(
            "BANNER -> Show."
        );
    }


    // =====================================================
    // HIDE
    // =====================================================

    public void HideBanner()
    {
        Debug.Log(
            "BANNER -> HideBanner()"
        );


        shouldBeVisible = false;


        if (bannerView == null)
            return;


        bannerView.Hide();
    }


    // =====================================================
    // DESTROY
    // =====================================================

    public void DestroyBanner()
    {
        if (bannerView == null)
        {
            isLoaded = false;
            isLoading = false;

            return;
        }


        Debug.Log(
            "BANNER -> Destroy."
        );


        bannerView.Destroy();

        bannerView = null;

        isLoaded = false;
        isLoading = false;
    }


    // =====================================================
    // SCENE LOAD
    // =====================================================

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        Debug.Log(
            "BANNER -> Scene Loaded: " +
            scene.name
        );


        if (!shouldBeVisible)
            return;


        if (IsAdsRemoved())
        {
            DestroyBanner();
            return;
        }


        StartCoroutine(
            HandleBannerAfterSceneLoad()
        );
    }


    private IEnumerator HandleBannerAfterSceneLoad()
    {
        /*
         * Yeni sahnenin Canvas/UI sisteminin
         * tamamen oluşması için birkaç frame bekle.
         */
        yield return null;
        yield return null;


#if UNITY_EDITOR

        /*
         * Google Mobile Ads Editor'da banner'ı
         * placeholder/mock GameObject olarak gösterir.
         *
         * Sahne değişince eski placeholder
         * yok olabildiği için Editor'da banner'ı
         * yeniden oluşturuyoruz.
         */

        Debug.Log(
            "BANNER -> Editor scene change, " +
            "banner yeniden oluşturuluyor."
        );


        DestroyBanner();


        yield return null;


        LoadBanner();

#else

        /*
         * Android / iOS'ta BannerView native
         * view olduğu için normalde sahne
         * değişiminde yeniden oluşturmaya gerek yok.
         */

        if (bannerView == null)
        {
            LoadBanner();
        }
        else if (isLoaded)
        {
            bannerView.Show();
        }
        else if (!isLoading)
        {
            LoadBanner();
        }

#endif
    }


    // =====================================================
    // READY
    // =====================================================

    public bool IsBannerLoaded()
    {
        return isLoaded;
    }


    // =====================================================
    // REMOVE ADS
    // =====================================================

    private bool IsAdsRemoved()
    {
        if (IAPManager.Instance == null)
            return false;


        return IAPManager.Instance.AdsRemoved;
    }


    // =====================================================
    // AD UNIT ID
    // =====================================================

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

        // Unity Editor
        return AndroidTestId;

#endif
    }


    // =====================================================
    // DESTROY
    // =====================================================

    private void OnDestroy()
    {
        if (Instance != this)
            return;


        SceneManager.sceneLoaded -=
            OnSceneLoaded;


        DestroyBanner();


        Instance = null;
    }
}