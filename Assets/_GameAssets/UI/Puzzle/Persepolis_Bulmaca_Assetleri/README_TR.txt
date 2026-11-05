PERSEPOLIS'IN SIRRI — WEP MINI OYUN ASSET PAKETI
Referans tuval: 864 x 1536 px (dikey)
Kaynak: Tek katmanli JPG ekran goruntusu.

01_Taslar
- tas_01 ... tas_04: 2 x 2 kabartmanin ayri PNG taslari (seffaf kose maskeli).
- *_unity_268.png: Tamami 268 x 268 px, birbirinin yerine gecirilebilir Unity sprite boyutu.
- Cozum dizilisi: [1,2] / [3,4]. Oyun basinda taslari karistirin.

02_Arayuz
- ust_baslik.png: Altin kartal ve Persepolis'in Sirri yazisi.
- gorev_parsomen.png: Gorev metni dahil parsomen.
- sure_cubugu.png: Soldaki zaman cubugu (kaynak doluluk hali sabittir).
- ipucu_butonu.png ve sifirla_butonu.png: Iki ayri dugme.
- pano_cercevesi_ici_seffaf.png: Bulmaca panosunun dekoratif cercevesi, merkezi seffaf.

03_Referans_ve_Oynanis
- referans_orijinal.jpg: 864 x 1536 kaynak, hizalama referansi.
- bos_yuvalar_overlay.png: Kaynak resimdeki sabit kabartmayi kapatmak icin SONRADAN URETILMIS basit bos yuva katmani; tum ekran tuvalinde etrafi seffaf. Referans ustune, hareketli taslar altina yerlesir.
- birlesik_test_onizleme.jpg: Bos yuva + dogru dizilis ile hizalama denemesi.
- karistirilmis_ornek.jpg: Ornek karistirilmis 2x2 oyun goruntusu.
- yerlesim.json: Her sprite'in orijinal kaynak koordinatlari ve oyun siralamasi.

UNITY YERLESIMI
1. Kaynak JPG'yi gelistirme surecinde arka plan referansi olarak kullanin.
2. bos_yuvalar_overlay.png dosyasini kaynakla tam 864x1536 hizalayin (alpha preserve).
3. 268x268 normalize 4 tasi su piksel noktalara (sol ust) yerlestirin:
   Ust sol (193,447), ust sag (469,447), alt sol (193,722), alt sag (469,722).
4. Oyun baslangicinda tas pozisyonlarini karistirin; tap-to-swap mekanigi uygulayin.
5. Tam cozum dizilisi 1-2 / 3-4 olunca mini oyunu tamamlayin.

ONEMLI SINIRLAMA
Orijinal gorsel katmanli PSD veya ayri assetlerden degil JPG ekran goruntusunden kesildi.
Bu nedenle orijinal sahnenin arkasinda gizli kalan tas desenlerini bire bir geri getirmek
mümkun degildir. Bos yuva katmani yaklasik olusturuldu. Kesilen UI sprite'larinin bazi
kenarlarinda ekran goruntusundeki isik / tas pikselleri kalabilir. Canli metin, timer
animasyonu ve gercek temiz arka plan icin ayri kaynak tasarim dosyalari gereklidir.
