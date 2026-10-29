WEP Türk Medeniyeti – DİKEY Unity prototip dosyaları

ÖNEMLİ: Önceki yataya yakın ZIP yerine bu düzeltme kullanılmalıdır.
Dikey oran: 941 × 1671 piksel (~9:16).

04_Referans/Ilk_Begenilen_Dikey_Tasarim.png
  İlk onaylanan 941×1672 görselin AYNEN saklanan referansı.
  Bu görselde 4 ok tuşu ve başlık yerleşiktir, Unity'nin hareketli arka planına koymayın.

01_ArkaPlan/Dikey_Kapi_Bos_Yuvalar.png
  Aynı bozkır atmosferini koruyan, ok tuşları olmayan yeni dikey 2D prototip arka planı.
  Gömülü oyuklar basitleştirilmiş örnek çizimdir (üretim finali değildir).

02_Donen_Taslar/Tas_01..04.png
  Tamamlanmış TEK bir 2D kare mekanizmasından ortak ölçülerle alınmış 4 şeffaf 256×256 PNG.
  Bir parça sprite'ının merkezi pivot (%50,%50) ile döndürülmesi gerekir.

03_Onizlemeler
  Başlangıçta karışık ve çözülmüş iki dikey referans görünüm.

Unity önerisi:
  Canvas: Screen Space - Overlay, referans yaklaşık 1080×1920, Match Width Or Height = 0.5.
  4 Image sprite aynı z-sırasına, sabit kare yuvalara konulmalıdır.
  Kullanıcı parçaya dokununca Z açısı +90 derece artmalı.
  Her bir parça için rotasyon 0 mod 360 ise bitmiş kabul edilir.
  İlk ekran en az iki taş yanlış açılı başlamalı.
  Ok tuşu ve ayrı buton yoktur; taşların üzerine dokunularak dönülür.

Uyarı: Görsel 2D konseptten ayrılmıştır, gerçek 3D katman verisi değildir.
Halka/taş kenarlarında rötuş, gölge ayarları ve bazı birleşim toleransları gerekebilir.
İlk dikey tasarıma görsel olarak yakındır ama okların kaldırılması nedeniyle birebir piksel kopyası değildir.
