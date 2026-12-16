# Iron Caravan

Unity 6000.3.29f1 LTS · URP · Windows x64 · C#

Nevra Demirci, Black Devotion ile Bozkır'dan Çınar'a yolcu ve mal taşır. Bu sürüm dersin altı sprintlik oynanabilir kesitini hedefler. Öykünün beş bölümlük tam sürümünü içermez.

## Çalıştırma

1. Git LFS ile kaynakları al ve `git lfs pull` çalıştır. Unity'yi açmadan önce lisanslı yerel içerikleri orijinal `.meta` dosyalarıyla geri yükle.
2. `Assets/KoreanRailroadMika3-161`, `Assets/Polyeler`, `Assets/Bad_Raccoon`, `Assets/Pizza&Games` ve `Assets/_Project/Environment/PolyMolly` Git dışında tutulur. Eski prototip ve vadi farklı bağımlılıklar kullanır. Paketleri sıfırdan içe aktarmak özel mesh ve materyal GUID'lerini geri getirmeyebilir.
3. Unity Hub'dan projeyi aç. [Mountain Valley](Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity) sahnesine çift tıkla ve Play'e bas. SampleScene eski prototiptir.
4. Windows derlemesinde başlangıç sahnesi olarak yalnızca Mountain Valley'i kullan. Mevcut projenin varsayılan sahne listesini değiştirmeden BuildPipeline'a bu yolu doğrudan verebilirsin. Yerel çıktı `Builds/IronCaravan/IronCaravan.exe` ve yanındaki veri klasörleri birlikte çalışır.

## İlk sefer

1. **Play** ile başla. Üst göstergeler bakiye, yük, yolcu, hat, hava, hız ve geri sarma süresini gösterir. **Back** veya Esc önceki panele döner. **Main Menu** ana menüye döner. **Exit** Windows oyununu kapatır.
2. **Passengers → Platform view → Board passengers** ile kuyruğu izle. VIP önce biner, kalanlar FIFO sırasıyla devam eder. Başlangıçtaki son normal bilet oyuncu iptali veya 120 saniye bekleme sonucu atlanabilir. Bindirme başladıktan sonra iptal kapanır.
3. **Market** ekranında önce nadirlik sonra fiyat gibi ardışık sıralamalar yap. Eşit fiyatlarda önceki sıra korunur. Her satır tek parti maldır. **Inventory → Auto-Load**, değer/ağırlık oranını kullanır ve uygun partileri bakiyeden öder.
4. **Train** ekranında ek yük vagonu satın al, zırhlı vagonu araya yerleştir, ayır, yeniden bağla, ters çevir veya Auto-Arrange kullan. **Workshop** kapasite, koruma ve motor yükseltmelerini içerir.
5. **Track** ekranında 12 altına ray al. Dört bölümü döşe. Ctrl+Z ve Ctrl+Y geri alır ve yineler. **Routes** üzerinde altın çizgi seçilen yolu gösterir. Onarımdan sonra kanyon açılır. **Top 5 profitable** aynı yükle farklı hat ve hedefleri karşılaştırır.
6. **Depart** ile hareket moduna geç. W hızlandırır, S frenler. Fare tekeri yakınlaştırır. Otomatik seçim fırtınada güzergâhı yeniden hesaplar. 1225 m'den sonra makas kilitlenir. **Events** telgraf geçmişini gösterir.
7. Baskında bağlantı koparsa S ile ayrılma noktasına geri gel ve **Recouple** düğmesine bas. R tuşunu veya **Compass → Hold to rewind** düğmesini basılı tutarak en fazla 10 saniye geri sar. Bırakınca yolculuk sürer.
8. Çınar'da **Sell at terminal → Sell all & unload** ile yolcu ve yük gelirini tahsil et. **Scores** yerel sıralamayı, **Next service** yeni seferi açar. Aynı oturumda bakiye, raylar ve yükseltmeler korunur.

## Teknik teslim

- [Gereksinimler, sınırlar ve test yöntemi](Documentation/Integration.md)
- [Karmaşıklık analizi](Documentation/Big-O.md)
- [Oyun tasarımı](GDD.md)
- [Arayüz için teknik kabul kaydı](Documentation/UI-Acceptance.md)

Unity Test Runner'da EditMode ve PlayMode sekmelerini ayrı çalıştır. Performans testi Unity Editor içinde çalışır. Ana dal üzerinde otomatik yayın veya push yapılmaz.
