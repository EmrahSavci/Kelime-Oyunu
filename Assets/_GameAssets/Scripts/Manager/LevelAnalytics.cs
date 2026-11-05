using System; // Testlerde olayları ağa göndermeden doğrulayabilmek için Action kullanılır.
using GameAnalyticsSDK; // GameAnalytics başlatma ve progression olay API'lerini kullanır.
using UnityEngine; // Editor kontrolü ve kalıcı SDK nesnesi için Unity API'lerini kullanır.

public sealed class LevelAnalytics // Her GameManager için aktif level denemesini takip eder.
{
    private readonly Action<GAProgressionStatus, string, string> sendEvent; // Olay gönderimini testlerde değiştirilebilir tutar.
    private string civilization; // Başlanan medeniyeti sonraki medeniyete geçişten bağımsız saklar.
    private string level; // Başlanan levelın GA üzerindeki sabit adını saklar.
    private bool attemptActive; // Aynı denemeye ikinci kez Complete gönderilmesini önler.

    public LevelAnalytics(Action<GAProgressionStatus, string, string> eventSender = null) // Varsayılan SDK göndericisini veya test göndericisini alır.
    {
        sendEvent = eventSender ?? SendEvent; // Gerçek oyunda SDK'ya, testte verilen kayıt listesine gönderir.
    }

    public static void Initialize() // SDK'yı oyun açıldığında yalnızca bir kez başlatır.
    {
#if !UNITY_EDITOR // Editor denemelerinin gerçek oyuncu istatistiklerine karışmasını önler.
        if (GameAnalytics.Initialized) return; // Başka bir sistem SDK'yı başlattıysa tekrar başlatmaz.
        if (UnityEngine.Object.FindFirstObjectByType<GameAnalytics>(FindObjectsInactive.Include) == null) // Sahnede mevcut SDK bileşeni olup olmadığını kontrol eder.
            new GameObject("GameAnalytics").AddComponent<GameAnalytics>(); // SDK'nın oturum takibini yapan kalıcı bileşenini oluşturur.
        GameAnalytics.Initialize(); // Resources/GameAnalytics/Settings içindeki platform anahtarlarıyla SDK'yı başlatır.
#endif
    }

    public void StartLevel(CivilizationType civilizationType, int levelNumber, bool testLevel) // Gerçekten açılan medeniyet ve level için yeni bir deneme başlatır.
    {
        attemptActive = false; // Önceki denemenin tamamlanma durumunu yeni denemeye taşımaz.
        if (testLevel || levelNumber < 1) return; // Test levelını ve geçersiz level numaralarını rapora dahil etmez.
        civilization = civilizationType.ToString(); // Egypt, Persia gibi yerelleştirmeden etkilenmeyen medeniyet adını kullanır.
        level = "Level_" + levelNumber; // GA ikinci hiyerarşi alanını Level_1 ile Level_10 arasında oluşturur.
        attemptActive = true; // Bu denemenin bir Complete olayı gönderebilmesini sağlar.
        sendEvent(GAProgressionStatus.Start, civilization, level); // Oyuncunun bu levelı oynamaya başladığını kaydeder.
    }

    public void CompleteLevel() // Aktif denemenin başarıyla tamamlandığını kaydeder.
    {
        if (!attemptActive) return; // Başlamamış veya daha önce tamamlanmış denemeyi tekrar saymaz.
        attemptActive = false; // Tekrarlanan tamamlama çağrılarından önce denemeyi kapatır.
        sendEvent(GAProgressionStatus.Complete, civilization, level); // Başlangıçta saklanan medeniyet ve level için bitirme olayını gönderir.
    }

    private static void SendEvent(GAProgressionStatus status, string civilizationName, string levelName) // Tüm progression olaylarını tek noktadan gönderir.
    {
#if UNITY_EDITOR // Editor'da gerçek oyuncu verisi üretmeden olay akışının kontrol edilmesini sağlar.
        Debug.Log("[GameAnalytics Preview] " + status + ": " + civilizationName + "/" + levelName); // Beklenen olayı Console'a yazar.
#else
        Initialize(); // İlk level Start'tan önce açılmış olsa bile SDK'nın başlatıldığından emin olur.
        GameAnalytics.NewProgressionEvent(status, civilizationName, levelName); // GA Progression raporuna medeniyet ve level hiyerarşisini gönderir.
#endif
    }
}
