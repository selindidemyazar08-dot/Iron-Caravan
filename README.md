# Iron Caravan · Windows x64 v0.2.0

Unity 6000.3.29f1 LTS · URP · Windows x64 · C#

Nevra Demirci, Black Devotion ile Bozkır'dan Çınar'a yolcu ve mal taşır. Bu sürüm dersin altı sprintlik oynanabilir kesitini hedefler. Öykünün beş bölümlük tam sürümünü içermez.

## Windows teslim paketi

`Builds/IronCaravan-Windows-x64-v0.2.0.zip` arşivini tümüyle çıkar. `IronCaravan.exe` dosyasını yanındaki veri klasörleriyle birlikte çalıştır. Önceki sürüm ayrı tutulur.

## Unity projesini çalıştırma

1. Git LFS ile kaynakları al ve `git lfs pull` çalıştır. Unity'yi açmadan önce lisanslı yerel içerikleri orijinal `.meta` dosyalarıyla geri yükle.
2. `Assets/KoreanRailroadMika3-161`, `Assets/Polyeler`, `Assets/Bad_Raccoon`, `Assets/Pizza&Games` ve `Assets/_Project/Environment/PolyMolly` Git dışında tutulur. Eski prototip ve vadi farklı bağımlılıklar kullanır. Paketleri sıfırdan içe aktarmak özel mesh ve materyal GUID'lerini geri getirmeyebilir.
3. Unity Hub'dan projeyi aç. [Mountain Valley](Assets/_Project/Environment/Scenes/ENV_MountainValley_01.unity) sahnesine çift tıkla ve Play'e bas. SampleScene eski prototiptir.
4. Windows derlemesinde başlangıç sahnesi olarak yalnızca Mountain Valley'i kullan. Mevcut projenin varsayılan sahne listesini değiştirmeden BuildPipeline'a bu yolu doğrudan verebilirsin. Yerel çıktı `Builds/IronCaravan-v0.2.0/IronCaravan.exe` ve yanındaki veri klasörleri birlikte çalışır.

## İlk sefer

1. **Play** ile başla. Üst göstergeler bakiye, yük, yolcu, hat, hava, hız ve geri sarma süresini gösterir. **Back** veya Esc önceki panele döner. **Main Menu** ana menüye döner. **Exit** Windows oyununu kapatır.
2. **Passengers → Platform view → Board passengers** ile kuyruğu izle. VIP önce biner, kalanlar FIFO sırasıyla devam eder. Başlangıçtaki son normal bilet oyuncu iptali veya 120 saniye bekleme sonucu atlanabilir. Bindirme başladıktan sonra iptal kapanır.
3. **Market** ekranında önce nadirlik sonra fiyat gibi ardışık sıralamalar yap. Eşit fiyatlarda önceki sıra korunur. Her satır tek parti maldır. **Inventory → Auto-Load**, değer/ağırlık oranını kullanır ve uygun partileri bakiyeden öder.
4. **Train** ekranında ek yük vagonu satın al, zırhlı vagonu araya yerleştir, ayır, yeniden bağla, ters çevir veya Auto-Arrange kullan. **Workshop** kapasite, koruma ve motor yükseltmelerini içerir.
5. **Track** ekranında her bölümü 25 altına döşe. Dört bölüm 100 altın tutar. Remove ile ücret geri gelir. Ctrl+Z ve Ctrl+Y geri alır ve yineler. **Routes** üzerinde altın çizgi seçilen yolu gösterir. Onarımdan sonra kanyon açılır. **Top 5 profitable** aynı yükle farklı hat ve hedefleri karşılaştırır.
6. **Depart** ile paneller kapanır. Tab veya sol üstteki ikon menüyü açıp kapatır. W hızlandırır, S frenler. Fare tekeri yakınlaştırır. Otomatik seçim fırtınada güzergâhı yeniden hesaplar. 981 m'den sonra makas kilitlenir. **Events** telgraf geçmişini gösterir.
7. Baskında tren durur. **5 saniye içinde Recouple** düğmesine bas. Süre dolarsa bağlantının arkasındaki ilk vagon ve ona yüklenen mallar ya da yolcular kaybolur. **R** veya **Compass → Hold to rewind** ile geri sayımın sürdüğü bir ana dön. Tuşu bırak ve **Recouple** düğmesine bas. En fazla 10 saniye geri sarabilirsin. Manuel ayırmada geri sayım işlemez. Tren uzaklaştıysa S ile geri gel.
8. Çınar'da **Sell at terminal → Sell all & unload** ile yolcu ve yük gelirini tahsil et. **Scores** yerel sıralamayı, **Next service** yeni seferi açar. Aynı oturumda bakiye, raylar ve yükseltmeler korunur.

## Teknik teslim

- [Gereksinimler, sınırlar ve test yöntemi](Documentation/Integration.md)
- [Karmaşıklık analizi](Documentation/Big-O.md)
- [Oyun tasarımı](GDD.md)
- [Arayüz için teknik kabul kaydı](Documentation/UI-Acceptance.md)

Unity Test Runner'da EditMode ve PlayMode sekmelerini ayrı çalıştır. Performans testi Unity Editor içinde çalışır. Ana dal üzerinde otomatik yayın veya push yapılmaz.
