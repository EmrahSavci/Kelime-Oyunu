# WEP — Moğol Final Mini Bulmacası: Han'ın Gizli Sandığı

Unity 2D prototip paketi — orijinal beğenilen görsel esas alınmıştır.

## Oynanış
- Sandığın üzerinde altı **aynı kapalı mühür** görünür.
- Oyuncu iki mühür açar. Aynı semboller ise açık kalır, farklıysa 0,85 sn sonra kapanır.
- At / Otağ / Damga sembollerinin üç çifti tamamlandığında sandık açma olayı tetiklenir.
- Bu ödül ekranı değildir: Unity'de mevcut üçüncü medeniyet hazinesine **onAllPairsMatched** bağlanmalıdır.

## Paket klasörleri
- `01_ArkaPlan/Mogol_ArkaPlan_Bos_Muhur.png`: Altı kartın görseli çıkarılmış ve yerleri basit ahşap panel ile kapatılmış sabit ekran.
- `01_ArkaPlan/Mogol_Orijinal_Konsept.png`: Referans amaçlı, üzerinde açılmış semboller bulunan ilk tasarım.
- `02_Muhurler/Muhur_Kapali.png`: 6 yuva için aynı kullanılan kapalı mühür (şeffaf PNG).
- `02_Muhurler/Muhur_At.png`, `Muhur_Otag.png`, `Muhur_Damga.png`: Birer kez gereken üç eşleşme görseli (şeffaf PNG).
- `02_Muhurler/Kart_01_* ... Kart_06_*`: Kolay takip için 6 ayrı isimle aynı eşleşme görsellerinin kopyaları.
- `03_Onizlemeler`: Başlangıç, bir çift bulundu ve tüm çiftler bulundu örnekleri.
- `04_Unity/MongolSealMatchPuzzle.cs`: Oynanabilir eşleştirme mantığı.
- `04_Unity/kart_yerlesim.json`: Yerleşim ölçüleri.

## Unity'de sahne kurulumu
1. Canvas kurun. `Canvas Scaler / Scale With Screen Size` ve `Reference Resolution: 941x1672` kullanın. Ekranı **dikey 9:16** tutun.
2. Arka plan PNG'sini tam ekran bir `UI > Image` olarak ekleyin.
3. Kartlar için 2 satır × 3 sütun toplam **6 Button** oluşturun. Her butonda tam boy bir `Image` olsun.
4. Hepsinin başlangıç sprite'ı `Muhur_Kapali.png`, görünür boyutu 180 × 148 olsun.
5. Pozisyonlar Canvas merkezi bazında sırayla: (-195.5,+125), (-0.5,+125), (+194.5,+125), (-195.5,-34), (-0.5,-34), (+194.5,-34). Anchors = center ve pivot = center.
6. Bir GameObject üzerine `MongolSealMatchPuzzle` ekleyin; 6 butonu ve Image'ı aynı sırayla sürükleyin.
7. Back / Horse / Yurt / Tamga Sprite alanlarına PNG'leri atayın.
8. `onAllPairsMatched` olayına sandık açma animasyonunu ve **üçüncü Moğol hazinesini verme** işlemini bağlayın. İsteğe bağlı Animator Trigger: `Open`.
9. PNG Import Settings: `Texture Type = Sprite (2D and UI)`, alpha açık, `Filter Mode = Bilinear`, sıkıştırmayı görüntüye göre seçin.

## Dikkat
- Bu **ilk prototip** paketidir; Unity sahnesi veya `.unitypackage` değildir. Unity editöründe çalıştırma testi yapılmadı.
- Semboller ve mühürler önceki tek konsept görselinden ayrıldığı için gölgeler kareden kareye küçük farklılık gösterebilir.
- Arka plandaki kart alanı, basit ahşap bir kapatma paneli ile yeniden oluşturuldu; nihai üretimde görsel rötuş önerilir.
- Başlık ve açıklama orijinal ekranın içinde çizilidir; yerelleştirme için ayrı UI öğeleri hazırlanması gerekir.
- Ödülün kullanıcıya iki kez verilmemesi için tamamlanma durumunu oyun verisinde ayrıca kaydedin.
