# v0.2.0 teknik teslim

## Hareket ve kamera

Unity sabit zaman adımı 0,02 saniyedir. CaravanController, FixedUpdate öncesi ve sonrası iki simülasyon durumunu tutar. LateUpdate, geçen süre oranıyla rota mesafesini ara değerler. ValleyView lokomotif, vagonlar ve kamera hedefini aynı ara mesafeden çıkarır. Bağlantı ve hat değişimlerinde eski konumla karışımı keser. Yön, rayın iki tarafındaki örneklerden hesaplanır. Takip yönü yumuşatılır. Normal kamera eğimi 44 derecedir. Fareyle seçilen yakınlaştırma saldırı sonrasında korunur. Makaslarda üst üste gelen yüzeylere milimetrik kot farkı uygulanır.

## Baskın ve geri sarma

JourneyFrame içinde StrikeTick ve LostMask saklanır. Bağlantı koptuğunda 250 adımlık kurtarma penceresi açılır. Süre bitince ayrılan dizinin ilk düğümü önceden ayrılmış bir DoublyLinkedList içinde tutulur. Kalan düğümler bağlanır. Geçmişe dönüldüğünde aynı düğüm geri takılır ve o karedeki bağlantı durumu uygulanır. Yolcu sayısı kalkış bileti sayısı ile yolcu vagonunun kayıp bitinden türetilir. İkinci baskında ilk kayıp korunur.

Market kalkışta yük listesini sabitler. Yükleri ağırdan hafife ana vagona, sığmayan partileri ek vagona atar. Yolculuk sırasında alım ve satış kapalıdır. Kayıp maskesi değişince envanter başlangıç listesinden yeniden hesaplanır. Bu işlem para hareketi oluşturmaz. Satıştan sonra geri sarma kapanır. Yeni seferde standart vagonlar yeniden sağlanır. Kaybedilen ek yük vagonu aktarılmaz.

Normal kare kaydı ve geri alma O(1) maliyetlidir. Kayıp sınırında yük listesini tekrar kurmak O(n), olay takvimini yeniden kurmak O(e log e) sürer. n parti, e planlı olay sayısıdır. Sabit 500 karelik tamponun veri yükü 18.000 bayttır. Dizinin nesne başlığı ve kalkış listesi bu sayıya dahil değildir.

## Ölçüm

Unity 6000.3.29f1 Edit Mode turunda 242 test geçti. PerformanceBudget, 1.000 Dijkstra sorgusunda ortalama 0,02639 ms ve 0 GC.Alloc kaydetti. Time Compass simülasyonu 20.000 ileri ve geri adımda 0 GC.Alloc kaydetti. Ölçüm oyun arayüzünü, çizimi veya tüm çalıştırılabilir dosyayı kapsamaz.

Ortak Wagon_Base varyantı mevcut değildir. Üç prefabın GUID ve bağlantıları korunmuştur. SM_LittleRock_04 ve SM_LittleRock_06 dış kaynaklı modellerindeki konveks gövdelerde Unity 256 çokgen sınırından dolayı kısmi gövde kullanıyor. Kaynak paket değiştirilmedi.

---

## Önceki sürüm kayıtları

# Güncel arayüz ve testler

[Son kabul kaydı](UI-Acceptance.md) arayüz yenilemesinin sonuçlarını içerir. Aşağıdaki ilk entegrasyon ölçümleri tarihsel karşılaştırma içindir.

# Iron Caravan · Entegrasyon ve kabul

Kaynak sürüm `fd82ca0`, çalışma dalı `feature/codex-integration`. Temel belge Ekim 2026 tarihli Unity-101 Iron Caravan sunumunun 22 sayfasıdır. Teslim senaryosu sayfa 21'deki oynanabilir kesittir.

## Kod ve içerik eşlemesi

| Sunum | Çözüm | Doğrulama |
|---|---|---|
| 3–6, 21–22 | Bozkır → vadi → Çınar. İstasyon, yolculuk, satış, sonraki sefer | Mountain Valley sahnesi |
| 7–12 | Game.Collections ve Game.Simulation saf C#. Game.Runtime Unity bağdaştırıcıları ve görünüm. Valley.asset taşınan mallar, vagonlar, istasyonlar, hat koordinatları ve olay takvimi için ortak ScriptableObject. | asmdef, BannedApiTests |
| 13 | TrainChain düğümlerin önceki bağlantısından konum alır. Ayrılan taraf durur. Ters çevirme ve sıralama düğümleri yeniden bağlar. | ReversedConsistKeepsTheCorrectHeadAfterSplit |
| 14 | Normal bilet RingQueue, VIP MinHeap, iptal işaretli bilet atlama. Telgraf ve baskın kuyrukları. Baskın aktörü ObjectPool'dan alınır. | PriorityAndNavigation, CancelledTicketIsSkippedAndRankingHandlesLargeBoards |
| 15 | Dört kesimli ray açıklığı, IEditorCommand ve TrackEditHistory. İki menüde UIScreenStack. | 200 geri alma, yeni komut sonrası redo iptali |
| 16 | Journey.Step FixedUpdate'ta çalışır. RingBuffer konum, hız, ayrılma noktası, hat seçimi, hava ve olay durumunu tutar. LateUpdate CSV örneklerini kullanır. | RewindRestoresWeatherWavesAndCouplings, PerformanceBudget |
| 17 | Envanter Insertion Sort, pazar kararlı Merge Sort, puanlar Hybrid Quick Sort, vagonlar bağlı liste Merge Sort, yük GreedyAutoLoad, ilk beş HeapPartialSort. | MarketAndRouteChangeGameplay ve 10.001 puanlı sıralama testi |
| 18 | Dört önceden kurulmuş ağ, açık/kapalı kanyon ile açık/fırtınalı hava kombinasyonlarını temsil eder. BFS bağlantı sayısını, Dijkstra en düşük maliyetli hattı verir. | DijkstraTests, BreadthFirstSearchTests, PerformanceBudget |
| 19–20 | Test Framework, Git LFS, izlenen .meta dosyaları, teslim notları. | Test Runner ve Git durum kontrolü |

## Ölçümü tekrarlama

EditMode içinden `IntegrationTests.PerformanceBudget` çalıştırılır. 200 düğümün her birinden üç yönlü kenar çıkar. Ağırlıklar 1, 8 ve 22, hedef başlangıcın halka üzerindeki bir önceki düğümüdür. DecreaseKey kullanılan 32 ısınma turundan sonra 1.000 aramanın toplam süresi ölçülür. Eşik ortalama 1 ms'dir. Tekil en kötü süre veya tüm bilgisayarlar için garanti değildir.

Time Compass 50 Hz × 10 s = 500 kayıttır. Test, 500 ileri ve 500 geri adımı 20 defa yürütür. Önce bilerek bir dizi tahsis ederek Unity ProfilerRecorder GC.Alloc işaretçisini denetler. Gövde belleği MemoryMarshal ile ölçülür. Nesne başlıkları, çizim sistemi, önceden ayrılan diğer oyun dizileri ve arayüz bu değere dahil değildir. Tüm editörün veya tüm karelerin sıfır tahsisle çalıştığı iddia edilmez.

PlayMode testi gerçek sahneyi yükler, düğme olaylarını çağırır, binişi hızlandırılmış Unity süresinde bekler. Zamanı durdurup simülasyonu belirli adım sayılarıyla ilerletir. Motor konumunu, saldırıyı, geri sarmayı, varışı ve satış bakiyesini denetler. Bu düzenek klavyeden 10 saniyelik fiziksel giriş veya bütün güzergâhta çarpışma denetimi yapmaz.

## Tasarım kararları ve sınırlar

- Harita iki fiziksel terminale ve ana çizgiye ek iki geçişe sahiptir. Bozkır, Kanyon, Geçit, Maden, Kavşak, Çınar ağın altı düğümüdür. 200 istasyon yalnızca ölçüm için oluşturulur.
- Kârlılık tablosu farklı hedef ve koridorları karşılaştırır. Ara nokta marjları Valley.asset içindeki oranlardan gelir. Envanter boşsa pazardaki ilk ürün örnektir. Satış ekranı Çınar'dadır. Tüm rotalar ayrı ayrı yeni haritalar değildir.
- Başlangıçta kuyruktaki beşinci yolcu VIP kabul edilir. Son sıradaki normal bilet oyuncu tarafından iptal edilebilir. Yolcular araca bağlandığında gizlenir. Koltuk animasyonu yoktur.
- Aktif yolculukta vagon sırası ve yük değişmez. Geri sarma istasyon alışverişinden önceye geçmez. Satış seferi kesinleştirir. Yerel sıralama PlayerPrefs ile saklanır. Sonraki sefer aynı oturumda bakiye, raylar ve yükseltmeleri taşır.
- Prototipteki BlackDevotion.prefab ve SampleScene değiştirilmez. Mevcut vagon prefabları ayrı kalır. Yeni bir Wagon_Base kalıtım zincirine dönüştürülmez.
- Sunumun 20. sayfasındaki PR ve birleştirme adımları ayrıca yürütülmelidir. Kaynak depo, hariç tutulan üçüncü taraf içerikleri tek başına geri yüklemez.
## Önceki sürümün ölçümleri (arayüz yenilemesi öncesi)

| Kontrol | Sonuç |
|---|---|
| Unity Test Runner EditMode | 234 geçti, 0 başarısız, 0 atlandı. 2,987 s. |
| Unity Test Runner PlayMode | 1 geçti, 0 başarısız, 0 atlandı. 3,672 s. |
| Dijkstra | 1.000 arama, 0,08322 ms ortalama, 0 GC.Alloc olayı |
| Time Compass | 500 × 28 = 14.000 bayt kayıt verisi. 20.000 adımda 0 GC.Alloc olayı |
| Fırtına kontrolü | Play Mode'da ana hat yerine Geçit seçildi. Kamera görüntüsü yerel MountainValley_Previews/ValleyStorm.png dosyasındadır. |
| Unity Profiler | Yerel ProfilerCaptures/Integration.raw, 2.597.606 bayt. Kaydedilirken oyun zamanı 0,2 hızındaydı. FPS karşılaştırması için kullanılmamalı. |

GC.GetAllocatedBytesForCurrentThread bu editörde kontrol dizisi için dahi sıfır döndürdüğünden ölçüm için kullanılmadı. Profil verisi çalışma klasöründe kalır. Puan tablosunda 10.001 giriş ayrı bir sentetik testtir. Gerçek sıralama yalnızca yerel tamamlanmış seferleri kullanır.

## Bakım notları

DoublyLinkedList.SplitAfter eski çağrılarda yeni liste üretmeye devam eder. İki parametreli sürüm, boş olduğu doğrulanmış ve önceden ayrılmış listeyi doldurur. Bu ekleme simülasyon sırasında kopma ve tekrar bağlanma için ayrılan belleği ortadan kaldırır. Ters çevirmeden sonra baş düğüm ayrıca saklanır. Böylece yolcu vagonu ayrılan gruptaysa lokomotifi yanlış grup takip etmez.

Ortam yüklenirken SM_LittleRock_04 ve SM_LittleRock_06 için Unity'nin 256 yüz sınırı nedeniyle basitleştirilmiş dışbükey çarpışma gövdesi uyarıları görüldü. Tren konumları CSV ray örneklerinden hesaplanır. Bu uyarıların diğer fizik etkileşimleri üzerindeki etkisi ölçülmedi.
## Önceki Windows paketi

16 Aralık 2026 tarihli son StandaloneWindows64 derlemesi Unity BuildReport'a göre 392,74 MB, 0 hata, 1 uyarı ile sonuçlandı. Yerel denemede oyuncu süreci grafik aygıtı olmadan 55 saniye çalıştırıldı. C# istisnası saptanmadı. Unity bulut hizmetlerinin adres çözümleme girişimleri kısıtlı ortamda başarısız oldu. Görsel ve etkileşimli kontroller Unity Editor Play Mode'da yapıldı. Paket başka bir Windows bilgisayarda denenmedi.

Arşivi tümüyle çıkar ve IronCaravan.exe dosyasını aynı klasördeki veri dosyalarıyla birlikte çalıştır. Kaynakların lisans koşullarını ayrıca kontrol etmeden üçüncü taraf içerikleri herkese açık bir depoya koyma.
