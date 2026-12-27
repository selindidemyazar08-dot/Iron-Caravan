# Windows x64 v0.2.0 · 27 Aralık 2026

Unity 6000.3.29f1 ile çalıştırılan son turda 242 Edit Mode ve 10 Play Mode testi geçti. Atlanan test yok. BuildPipeline, ENV_MountainValley_01 sahnesini tek başlangıç sahnesi olarak derledi. Sonuç 0 hata ve 1 uyarı.

| Play Mode hareket testi | Ölçülen kare | En büyük mesafe farkı (Unity birimi) |
|---|---:|---:|
| Main | 72 | 0,0001351 |
| Pass | 72 | 0,0001812 |
| Canyon | 72 | 0,0001855 |

Her hatta 300, 1140, 1340 ve 1550 ilerleme değerleri çevresinde yolcu vagonunun ardışık konumları hız × kare süresi ile karşılaştırıldı. Vagon aralığı ve kamera açısı da kontrol edildi. Bu örnekler tam sefer FPS ölçümü değildir.

Play Mode'da ilk saldırıda Recouple ile yük korundu. İkinci saldırı sonrasında 41 kg yük sıfıra indi. R ile süre dolmadan önceye dönülüp tekrar bağlandığında 41 kg ve 116 altın doğrulandı. Edit Mode ayrıca yolcu vagonu kaybını, iki kaybı geri almayı, son adımda müdahaleyi, satış ve ek yük vagonunu kapsıyor. Yerel görüntüler MountainValley_Previews/Routes altında RescueClock, Saved, Lost, RewindRescue ve Restored adlarıyla saklanır.

Windows EXE aynı bilgisayarda 1920×1080 açıldı. Play → Inventory → Auto-Load ile 240 altın ve 0 kg, 116 altın ve 41 kg oldu. Depart sonrası fırtına, Pass seçimi, haydutlar, geri sayım ve kayıp görüldü. Main Menu → Exit pencereyi kapattı. Player.log içinde C# istisnası görülmedi. Kısa W girdileriyle sürekli hızlanma ve tüm sefer Windows'ta doğrulanamadı. Windows'ta kurtarma düğmesine süre dolmadan basılamadı. Kurtarma ve geri sarma doğrulaması Play Mode'a aittir.

---

## Önceki sürümün kabul kaydı

# Iron Caravan · Windows ve arayüz kabul kaydı

16 Aralık 2026 · Unity 6000.3.29f1 · URP · Windows x64

Gereksinim kaynağı 22 sayfalık Unity-101 Iron Caravan sunumudur. Arayüz koleksiyonu renk, malzeme ve yerleşim referansı olarak kullanıldı. Yakıt, rüşvet, savaş, görev, onarım veya ayarlar mekaniği eklenmedi.

## Sayfalara göre eksikler ve uygulama

| Sayfa | Önceki sürümdeki açık | Uygulama |
|---|---|---|
| 3–6, 21–22 | Akış farklı prototip panellerine dağılmıştı. | Play ve Exit, on sekmeli HUD, biniş, yolculuk, satış, yükseltme ve sonraki sefer. Aynı Mountain Valley sahnesi kullanılır. |
| 7–12 | Sekme geçişi ve gösterge verileri ayrılmalıydı. | Game.Runtime içindeki CaravanController girdi ve yaşam döngüsünü bağlar. CaravanPanel, CaravanPages ve TradePages görünümü yönetir. Brass, Unity UI nesnelerini ObjectPool ile geri kullanır. Game.Simulation ve Game.Collections Unity'ye bağımlı değildir. Valley.asset içinde hat, yük, istasyon, vagon, bekleme süresi ve dalga tanımları birlikte saklanır. |
| 13 | Zırhlı vagonu özellikle araya koyma denetimi eksikti. | Train → Insert armor, bağlı listedeki zırhlı düğümü çıkarıp başın arkasına koyar. Add cargo ek yük vagonu satın alır. Reverse, Auto-Arrange, Decouple ve Recouple gerçek listeyi günceller. Elle ayırma haydut üretmez. |
| 14 | VIP sayısı ve beklerken iptal görünmüyordu. | Passengers ekranında normal ve VIP sayıları, kapasite ve sıradaki sınıf gösterilir. Beşinci bilet önceliklidir. Son normal yolcunun ayarlanabilir bekleme süresi 120 saniyedir. İptal işareti kuyruktan çekilirken atlanır. Telgraf ve saldırılar RingQueue kullanır. |
| 15 | Ray geçmişi ve menü yönlendirmesi tek yerde görünmüyordu. | Track ekranında dört açıklık, geri alma ve yineleme vardır. Kısayollar Ctrl+Z ve Ctrl+Y. Back ve Esc, UIScreenStack geçmişini kullanır. |
| 16 | Kalan süre ve fare kontrolü yoktu. | Compass ekranı, gösterge çubuğu, basılı tutma ve R tuşu. 500 kayıt, 50 Hz. Hava, hız, hat, kopma ve baskın durumu geri yüklenir. |
| 17 | Stoklar, yükleme ve yerel sıralama yeterince görünür değildi. | Market'ta kararlı çok sütunlu sıralama, Inventory'de yük partileri ve Auto-Load, Train'de bağlı liste sıralaması, Scores'ta gerçek yerel puanlar. Boş envanterde kâr hesabının örnek ürünü belirtilir. |
| 18 | Rota seçimi, baskın ve fırtına kolay fark edilmiyordu. | Routes ekranı altı ağ düğümünü, seçilen hattı, BFS bağlantı sayısını, Dijkstra önerisini ve ilk beş kârlı rotayı gösterir. Otomatik modda fırtına rota kararını değiştirir. Baskında havuzdan üç karakter görünür. Events son altı bildirimi gösterir. |
| 19–20 | Yeni ekranların regresyon ve Windows kontrolü gerekiyordu. | Test Runner, iki çözünürlükte düzen kontrolü, grafik arayüzlü Windows testi ve Profiler kaydı. Git işlemi yapılmadı. |

## Ölçümler

- EditMode 236/236 geçti, 0 atlandı, toplam 2,294 s. BannedApiTests ve 200 geri alma sınamaları dahildir.
- PlayMode 1/1 geçti, 0 atlandı, 4,684 s. ValleyPlayTests, gerçek sahne ve düğme olaylarıyla başlar. Menü geçmişi, zırhlı vagon ekleme, ters çevirme, ayırma ve bağlama, dokuz yolcu, pazar, sıralama, Auto-Load, ilk beş, ray onarımı, Undo/Redo, Compass erişimi, kopma, geri sarma, varış ve satış kontrol edilir. Yolculuk kısmı belirli simülasyon adımlarıyla yürütülür.
- Dijkstra ortalaması 0,04180 ms. 200 düğüm, 600 yönlü kenar, 32 ısınma ve 1.000 ölçüm. ProfilerRecorder 0 GC.Alloc olayı kaydetti.
- Time Compass 500 × 28 = 14.000 bayt kayıt verisi. 20.000 ileri/geri adımda 0 GC.Alloc olayı. Dizi başlığı ve arayüz bu değere dahil değildir. Ölçüm yöntemi Integration.md içinde açıklanmıştır.
- 1366×768 ve 1920×1080 Play Mode'da on sekme açıldı. Her çözünürlükte yinelenen HUD düğmeleri dahil 165 düğme örneğinin bulunduğu ekranlarda etkin RectTransform köşeleri ile Text.preferredHeight kontrol edildi. Taşma saptanmadı. Denetim her olası veri ve dil kombinasyonunu kapsamaz.
- Play Mode'da fırtınada Pass seçimi, üç haydut, bağlantı kopması ve işaretçi basılıyken sürenin 10,00'dan 9,00 saniyeye inmesi gözlendi.
- Windows x64, 392,77 MB, 0 hata, 1 derleme uyarısı. EXE 1920×1080 grafik arayüzünde fareyle Play → Inventory → Auto-Load → Main Menu → Exit adımlarıyla kontrol edildi. 240 altın ve 0 kg ile başlandı. Watch, Silk, Tea ve Copper toplam 41 kg tuttu ve 116 altın kaldı. Exit pencereyi kapattı. Player.log içinde C# istisnası görülmedi.

## Sınırlar ve kanıtlar

- Windows EXE'de tüm sefer fare ve klavyeyle baştan sona tekrarlanmadı. Farklı bilgisayarda kurulum ve genel FPS sınaması yapılmadı. Ölçülen sıfır tahsis simülasyon çekirdeğine aittir.
- İki fiziksel terminal ve üç hat kullanılıyor. Altı düğümden bazıları ağ geçiş noktasıdır. İlk beş, varış ve ara noktalara ait karşılaştırmalı kâr hesabıdır. Ara noktalarda yeni satış mekanikleri eklenmedi.
- Mevcut üç vagon prefabı bağımsızdır. Sayfa 8'de örneklenen ortak Wagon_Base prefab varyant zincirine dönüştürülmedi. Model referansları korundu.
- SM_LittleRock_04 ve SM_LittleRock_06 çarpışma gövdelerinde Unity'nin 256 yüz sınırı uyarıları devam ediyor. Yerel kayıt ProfilerCaptures/CaravanUI.raw ve sekiz Play Mode görüntüsü teslim arşivindedir. Kaynak dosyalar, lisanslı ham paketler ve Burst hata ayıklama klasörü Windows arşivinde yer almaz.
