using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Loading : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private CanvasGroup transitation;
    [SerializeField] private VideoPlayer loadingVideo;
    [SerializeField] private float videoTimeout = 20f; // Hazırlama veya takılan oynatım için bekleme sınırıdır.

    private UnityEngine.UI.RawImage videoImage; // İlk gerçek video karesi gelene kadar eski görüntüyü gizler.
    private bool videoPrepared; // Yerel çözücünün prepareCompleted olayını gerçekten gönderdiğini takip eder.
    private bool videoFinished; // Yalnızca videonun gerçek bitiş olayı tarafından işaretlenir.
    private bool videoFailed; // Video hatasında yükleme ekranının sonsuza kadar beklemesini önler.
    private bool applicationPaused; // Telefon arka plandayken zaman aşımı sayacını durdurur.
    private bool sceneLoading; // Sonraki sahnenin birden fazla kez yüklenmesini önler.

    private void Awake()
    {
        if (loadingVideo == null) return; // Eksik video referansını Start içindeki güvenli geçiş ele alır.
        loadingVideo.playOnAwake = false; // Telefon videoyu hazırlamadan otomatik oynatmaya başlamasın.
        loadingVideo.isLooping = false; // Bitişten sonra sonraki sahneye geçilebilmesini sağlar.
        loadingVideo.waitForFirstFrame = true; // Görüntü hazır olmadan oynatma saatinin ilerlemesini engeller.
        loadingVideo.skipOnDrop = false; // Yavaş hazırlanan cihazlarda başlangıç karelerinin atlanmasını önler.
        loadingVideo.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime; // Video Time.timeScale değerinden etkilenmez.
        loadingVideo.playbackSpeed = 1f; // Açılış videosunu normal hızda oynatır.
        loadingVideo.sendFrameReadyEvents = true; // Yeni görüntü geldiğinde RawImage'i görünür yapabilmeyi sağlar.
        videoImage = loadingVideo.GetComponent<UnityEngine.UI.RawImage>(); // Canvas'taki mevcut görüntü bileşenini kullanır.
        if (videoImage != null) videoImage.enabled = false; // RenderTexture içindeki önceki kareyi göstermez.
    }

    private IEnumerator Start()
    {
        yield return PlayLoadingVideo(); // Video hazırlanıp bitmeden sahne yüklemesini başlatmaz.
        yield return LoadMainMenu(); // Normal bitişte veya video hatası/zaman aşımında bir kez ilerler.
    }

    private IEnumerator PlayLoadingVideo()
    {
        if (loadingVideo == null)
        {
            Debug.LogWarning("Loading: VideoPlayer referansı eksik; sonraki sahne açılıyor.", this); // Eksik atamayı Console'da bildirir.
            yield break; // Video atanmamışsa yükleme ekranında takılı kalmaz.
        }

        videoPrepared = videoFinished = videoFailed = false; // Yeni oynatma için önceki sonucu temizler.
        loadingVideo.prepareCompleted += OnVideoPrepared; // Hazırlama bayrağı yerine gerçek hazırlama olayını bekler.
        loadingVideo.loopPointReached += OnVideoFinished; // Gerçek bitiş olayını dinler.
        loadingVideo.errorReceived += OnVideoError; // Telefonda çözücü veya dosya hatasını yakalar.
        loadingVideo.frameReady += OnVideoFrameReady; // İlk görüntü geldiğinde videoyu gösterir.
        loadingVideo.gameObject.SetActive(true); // Canvas içindeki video nesnesinin açık olduğundan emin olur.
        loadingVideo.enabled = true; // Devre dışı bırakılmış VideoPlayer'ı çalıştırır.
        loadingVideo.Stop(); // Oynatma konumunu başlangıca döndürür.
        loadingVideo.Prepare(); // Telefonda video dosyasının ve çözücünün hazırlanmasını başlatır.

        float idleTime = 0f; // Hazırlama süresini gerçek zamana göre takip eder.
        while (!videoPrepared && !videoFailed)
        {
            yield return null; // Hazırlama sırasında Unity'nin çalışmaya devam etmesini sağlar.
            idleTime = applicationPaused ? 0f : idleTime + Mathf.Min(Time.unscaledDeltaTime, 0.5f); // Arka planda geçirilen süreyi zaman aşımına dahil etmez.
            if (idleTime >= Mathf.Max(1f, videoTimeout))
                OnVideoError(loadingVideo, "Video hazırlama zaman aşımı."); // Hazırlanamayan videoda güvenli geçişi başlatır.
        }

        if (videoFailed) yield break; // Hazırlama başarısızsa oynatmaya çalışmaz.

        long lastFrame = loadingVideo.frame; // Görüntünün gerçekten ilerlediğini takip eder.
        idleTime = 0f; // Oynatma için ayrı takılma sayacı başlatır.
        while (!videoFinished && !videoFailed)
        {
            yield return null; // isPlaying=false durumunu video bitişi olarak değerlendirmez.
            if (applicationPaused || loadingVideo.frame != lastFrame)
            {
                lastFrame = loadingVideo.frame; // İlerleyen veya arka plandan dönen videonun sayacını sıfırlar.
                idleTime = 0f; // Uzun videoları toplam sürelerine göre kesmez.
            }
            else
            {
                idleTime += Mathf.Min(Time.unscaledDeltaTime, 0.5f); // Yalnızca aynı karede takılı kalınan süreyi ölçer.
                if (idleTime >= Mathf.Max(1f, videoTimeout))
                    OnVideoError(loadingVideo, "Video oynatma zaman aşımı."); // Oynatılamayan videonun uygulamayı kilitlemesini önler.
            }
        }

        if (!videoFailed) yield return null; // Son karenin çizilmesine fırsat verip ardından sahne değiştirir.
    }

    private void OnVideoPrepared(VideoPlayer player)
    {
        if (videoPrepared) return; // Aynı hazırlama için birden fazla oynatma başlatmaz.
        videoPrepared = true; // Oynatma isteğinin hazırlama işlemiyle yarışmasını engeller.
        StartCoroutine(StartPreparedVideo()); // Yerel hazırlama callback'i tamamlandıktan sonra oynatır.
    }

    private IEnumerator StartPreparedVideo()
    {
        yield return null; // Yerel video çözücüsünün hazırlama durumundan çıkması için bir kare bekler.
        if (videoFailed || !isActiveAndEnabled) yield break; // Sahne kapanmış veya video hata vermişse oynatmaz.
        loadingVideo.Play(); // Hazırlanmış videoyu başlangıçtan oynatır.
    }

    private void OnVideoFrameReady(VideoPlayer player, long frameIndex)
    {
        if (videoImage != null) videoImage.enabled = true; // Hazırlama görüntüsü yerine gerçek video karesini gösterir.
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        videoFinished = true; // Sahne geçişine yalnızca video gerçekten sona erdiğinde izin verir.
    }

    private void OnVideoError(VideoPlayer player, string message)
    {
        if (videoFailed) return; // Aynı hata için tekrar tekrar işlem yapmaz.
        videoFailed = true; // Bekleme döngülerinden güvenli çıkışı sağlar.
        Debug.LogWarning("Loading: " + message + " Sonraki sahne açılıyor.", this); // Cihazdaki video sorununu teşhis edilebilir tutar.
        player.Stop(); // Hatalı oynatmayı durdurur.
        if (videoImage != null) videoImage.enabled = false; // Bozuk veya eski video görüntüsünü gizler.
    }

    private IEnumerator LoadMainMenu()
    {
        if (sceneLoading) yield break; // Tekrarlanan geçişi engeller.
        int nextSceneIndex = gameObject.scene.buildIndex + 1; // Loading sahnesinin Build Settings sırasındaki sonraki sahnesini seçer.
        if (nextSceneIndex <= 0 || nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Loading: Sonraki sahne Build Settings içinde bulunamadı.", this); // Hatalı build sırasını açıkça bildirir.
            yield break; // Geçersiz sahne indeksini yüklemeye çalışmaz.
        }

        sceneLoading = true; // Yükleme başlatıldıktan sonra yeni istek oluşmasını önler.
        yield return SceneManager.LoadSceneAsync(nextSceneIndex); // Video bittikten sonra ana menüyü asenkron yükler.
    }

    private void OnApplicationPause(bool paused)
    {
        applicationPaused = paused; // Telefon arka plana alındığında bekleme sayaçlarını durdurur.
        if (!paused && videoPrepared && !videoFinished && !videoFailed && loadingVideo != null && loadingVideo.isPaused)
            loadingVideo.Play(); // Telefon tekrar öne getirildiğinde yarım kalan videoyu devam ettirir.
    }

    private void OnDisable()
    {
        StopAllCoroutines(); // Loading paneli veya sahnesi kapanınca bekleyen işlemleri iptal eder.
        if (loadingVideo == null) return; // Eksik referansta temizlik hatası oluşturmaz.
        loadingVideo.prepareCompleted -= OnVideoPrepared; // Önceki sahneden hazırlama dinleyicisi bırakmaz.
        loadingVideo.loopPointReached -= OnVideoFinished; // Önceki sahneden bitiş dinleyicisi bırakmaz.
        loadingVideo.errorReceived -= OnVideoError; // Önceki sahneden hata dinleyicisi bırakmaz.
        loadingVideo.frameReady -= OnVideoFrameReady; // Önceki sahneden görüntü dinleyicisi bırakmaz.
        loadingVideo.Stop(); // Sahne kapanınca video çözücüsünü serbest bırakır.
    }

    public void Transation(
        float firstAlphaValue,
        float secondAlphaValue,
        Action onComplete = null)
    {
        LeanTween.value(firstAlphaValue, secondAlphaValue, 1f)
            .setOnUpdate((float value) =>
            {
                transitation.alpha = value;
            }).setOnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }
}
