# Afet Lojistik — Tasarım Desenleri Haritası

Bu rehber, projede uygulanan **8 GoF tasarım desenini** (ek olarak Adapter ve Strategy tabanlarında kullanılan **Template Method** yapısıyla birlikte) kod tabanındaki gerçek dosya yolları, rolleri, çözdükleri problemler, çağrıldıkları yerler ve ilgili test sınıflarıyla özetler.

> **Not — Repository Deseni:** Projede ayrı bir Repository katmanı yoktur; EF Core `AfetLojistikDbContext` sınıfı doğrudan Repository ve Unit of Work görevini üstlenir (**YAGNI**).

## Desen Tablosu

| Desen | Rol | Dosya Yolu | Hangi Probleme Çözüm | Nerede Kullanılıyor (`dosya:sınıf.metot`) | İlgili Test Sınıfı |
|---|---|---|---|---|---|
| **Singleton** | Tekil Örnek (`Lazy<T>`) | `src/AfetLojistik.BLL/Patterns/Singleton/DepoKonfigurasyon.cs` | Depo kapasitesi ve 7 günlük SKT uyarı eşiği gibi uygulama geneli sabitlerin farklı modüllerde tutarsız kopyalarının oluşmasını önler. | `SistemDurumController.cs:GetSaglik`<br>`StokIzleyici.cs:SktKontrolEt`<br>`OperasyonSorguServisi.cs:DashboardGetir`<br>`OperasyonDtoHaritalayici.cs:PartiDetayOlustur` | `TasarimDesenleriTests` |
| **Strategy** | Arayüz, Ortak Taban, Somut Stratejiler ve Seçici | `src/AfetLojistik.BLL/Interfaces/IStokCikisStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStratejisiTabani.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/FefoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/AcilOncelikStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/FifoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStrategySecici.cs` | Gıda/tıbbi ürünlerde FEFO, barınmada aciliyet önceliği ve giyimde FIFO algoritmalarını `if-else` yığını olmadan değiştirilebilir hale getirir. Süresi geçmiş partiler hiçbir stratejide seçilmez. | `SevkiyatKomutServisi.cs:SevkiyatOlustur`<br>`OperasyonSorguServisi.cs:StratejiOnizle` | `TasarimDesenleriTests`<br>`MimariTests` |
| **State** | Arayüz, Somut Durumlar ve Çözümleyici | `src/AfetLojistik.BLL/Interfaces/ISevkiyatDurumState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/HazirlaniyorState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/YoldaState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/TeslimEdildiState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/SevkiyatDurumStateFabrikasi.cs` | Sevkiyat yaşam döngüsü geçişlerini durum sınıflarına bölerek geçersiz geçişleri (ör. `TeslimEdildi` → `Yolda`) doğrudan durum içinde engeller. | `SevkiyatKomutServisi.cs:SevkiyatDurumIlerlet` (çağrı zinciri: `SevkiyatlarController.cs:DurumGuncelle` → Facade → `SevkiyatDurumGuncelle`) | `TasarimDesenleriTests` |
| **Chain of Responsibility** | Arayüz, Soyut Taban, 3 Halka, İz Modeli ve Zincir Kurucu | `src/AfetLojistik.BLL/Interfaces/ITalepOnayHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/TalepOnayHandlerBase.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/SahaSorumlusuHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/DepoMuduruHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/AfetKoordinatoruHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/ZincirAdimi.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/TalepOnayZinciriFabrikasi.cs` | Koli miktarı (50 / 250 eşiği, `TalepOnayHandlerBase` içinde tek tanım) ve kritik tıbbi ürün kuralına göre talebin yetkili onay makamını ve devir izini belirler (`SahaSorumlusu → DepoMuduru → AfetKoordinatoru`). | `TalepKomutServisi.cs:TalepDegerlendir`, `TalepDurumGuncelle`<br>`OperasyonSorguServisi.cs:TalepleriGetir`<br>`OperasyonDtoHaritalayici.cs:TalepDetayOlustur` | `TasarimDesenleriTests`<br>`TalepOnayZinciriTests`<br>`TalepKararTests`<br>`OperasyonSorguServisiTests` |
| **Observer** | Subject / Observer Arayüzleri, Özne ve 2 Gözlemci | `src/AfetLojistik.BLL/Interfaces/IStokObserver.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/StokIzleyici.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/KritikUyariGozlemcisi.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/StokUyariGunlukGozlemcisi.cs` | Depo bazlı kritik stok ve parti bazlı SKT ihlallerini **senkron** olarak tüm abonelere yayınlar: biri panel uyarı listesini tutar, diğeri uygulama günlüğüne yazar. Yeni gözlemci, yayınlayan sınıflar değişmeden eklenir (**OCP**). | `ServiceCollectionExtensions.cs` (abonelik)<br>`StokKomutServisi.cs:StokGirisYap`<br>`SevkiyatKomutServisi.cs:SevkiyatOlustur`<br>`OperasyonSorguServisi.cs:TumStoklariTarayarakUyarilariGuncelle` | `StokKritikTests`<br>`OperasyonSorguServisiTests`<br>`MimariTests` |
| **Template Method** *(Adapter ve Strategy tabanı)* | Soyut Şablon Sınıfları | `src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterTabani.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimTipleri.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStratejisiTabani.cs` | Ortak akışın iskeletini tabanda tutar, değişen adımı alt sınıfa bırakır: adaptörlerde **ayrıştır → eşle/doğrula → satır hatalarını topla**, stratejilerde **süz → sırala → miktar dolana kadar topla**. *(`TalepOnayHandlerBase` de küçük bir şablon akışı içerir.)* | `JsonVeriAktarimAdapter.cs`, `CsvVeriAktarimAdapter.cs`, `KizilayCsvVeriAktarimAdapter.cs` (kalıtım)<br>`FefoStrategy.cs`, `FifoStrategy.cs`, `AcilOncelikStrategy.cs` (kalıtım) | `VeriAktarimAdapterTests`<br>`TasarimDesenleriTests` |
| **Adapter — AFAD (JSON)** | Target Arayüzü, ConcreteAdapter, Adaptee ve Seçici | `src/AfetLojistik.BLL/Interfaces/IVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/JsonVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/AfadJsonOkuyucu.cs` *(Adaptee)*<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterSecici.cs` | AFAD'ın JSON dizi şemasındaki stok ve talep kayıtlarını sistemin `StokPartisi` ve `YardimTalebi` modellerine uyarlar. | `VeriAktarimAdapterSecici.cs:AdapterGetir`<br>`VeriAktarimServisi.cs:HariciVeriIceAktar` | `TasarimDesenleriTests`<br>`VeriAktarimAdapterTests`<br>`MimariTests` |
| **Adapter — Belediye (CSV)** | Target Arayüzü, ConcreteAdapter, Adaptee ve Seçici | `src/AfetLojistik.BLL/Interfaces/IVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/CsvVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/BelediyeCsvOkuyucu.cs` *(Adaptee)*<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterSecici.cs` | Konumsal kolon düzenindeki Belediye CSV verilerini sistem modellerine uyarlar. | `VeriAktarimAdapterSecici.cs:AdapterGetir`<br>`VeriAktarimServisi.cs:HariciVeriIceAktar` | `VeriAktarimAdapterTests` |
| **Adapter — Türk Kızılay (CSV)** | Target Arayüzü, ConcreteAdapter, Adaptee, Seçici ve Referans Çözümleyici | `src/AfetLojistik.BLL/Interfaces/IVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/KizilayCsvVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/KizilayCsvOkuyucu.cs` *(Adaptee)*<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterSecici.cs`<br>`src/AfetLojistik.BLL/Interfaces/IVeriReferansCozumleyici.cs`<br>`src/AfetLojistik.BLL/Services/VeriReferansCozumleyici.cs` | Başlık sırası serbest, barkod ve depo adı/şehir tabanlı Kızılay CSV şemasını tek sorguluk bellek içi çözümleyiciyle sistem modellerine uyarlar. | `VeriAktarimAdapterSecici.cs:AdapterGetir`<br>`VeriAktarimServisi.cs:HariciVeriIceAktar` | `VeriAktarimAdapterTests` |
| **Builder** | Builder Arayüzü ve ConcreteBuilder | `src/AfetLojistik.BLL/Interfaces/ISevkiyatPaketiBuilder.cs`<br>`src/AfetLojistik.BLL/Patterns/Builder/SevkiyatPaketiBuilder.cs` | Gönderici depo, hedef bölge, araç plakası/tipi/kapasitesi, soğuk zincir ve malzeme kalemlerinden oluşan `SevkiyatPaketi` nesnesini hacim doğrulamasıyla adım adım inşa eder. | `ServiceCollectionExtensions.cs` (DI: Scoped)<br>`SevkiyatKomutServisi.cs:SevkiyatOlustur` | `SevkiyatOlusturTests`<br>`TalepKararTests`<br>`MimariTests` |
| **Facade (Komut)** | Komut Arayüzü, Facade ve 4 Alt Sistem Servisi | `src/AfetLojistik.BLL/Interfaces/ISevkiyatOperasyonFacade.cs`<br>`src/AfetLojistik.BLL/Patterns/Facade/SevkiyatOperasyonFacade.cs`<br>`src/AfetLojistik.BLL/Services/SevkiyatKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/StokKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/TalepKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/VeriAktarimServisi.cs` | Controller katmanı yazma işlemlerinde tek arayüz tanır. Facade iş kuralı içermez, isteği ilgili servise iletir; her servis tek işten sorumludur (**SRP / DIP**). Salt okuma sorguları ayrılmıştır. | `ServiceCollectionExtensions.cs` (DI: Scoped)<br>`StokController.cs:Post`<br>`TaleplerController.cs:Post`, `DurumGuncelle`<br>`SevkiyatlarController.cs:Post`, `DurumGuncelle`<br>`VeriAktarimController.cs:Post` | `SevkiyatOlusturTests`<br>`TalepDurumTests`<br>`TalepKararTests`<br>`VeriAktarimAdapterTests`<br>`StokKritikTests`<br>`MimariTests` |
| **Facade (Sorgu Ayrımı)** | Sorgu Arayüzü, Sorgu Servisi ve Ortak Haritalayıcı | `src/AfetLojistik.BLL/Interfaces/IOperasyonSorguServisi.cs`<br>`src/AfetLojistik.BLL/Services/OperasyonSorguServisi.cs`<br>`src/AfetLojistik.BLL/Services/OperasyonDtoHaritalayici.cs` | Salt okuma sorgularını (`Dashboard`, listeler, strateji önizleme) komut Facade'inden ayırır ve DTO dönüştürmelerini tek merkezde tutar. | `ServiceCollectionExtensions.cs` (DI: Scoped)<br>`DashboardController.cs:Get`<br>`StokController.cs:Get`, `StratejiOnizle`<br>`TaleplerController.cs:Get`<br>`SevkiyatlarController.cs:Get` | `OperasyonSorguServisiTests`<br>`StokKritikTests` |

> **Controller Özeti:** `DashboardController` yalnızca `IOperasyonSorguServisi` kullanır. `VeriAktarimController` yalnızca `ISevkiyatOperasyonFacade` kullanır. `StokController`, `TaleplerController` ve `SevkiyatlarController` ikisini birlikte kullanır. `SevkiyatlarController` rol–durum kuralını `SevkiyatYetkisi` sınıfına sorar. `AuthController` (`IKimlikDogrulamaServisi`, `TokenUretici`) ve `SistemDurumController` (`DepoKonfigurasyon.Instance`) Facade veya sorgu servisini kullanmaz.

## Desenlerin Sisteme Bağlanışı

### 1. Dependency Injection Kayıtları (`src/AfetLojistik.BLL/ServiceCollectionExtensions.cs`)

| Kayıt | Yaşam Süresi | Desen / Rol |
|---|---|---|
| `AfetLojistikDbContext` | `Scoped` (`AddDbContext`) | EF Core SQLite bağlamı (ayrı Repository yok) |
| `StokIzleyici` (fabrika kaydı: tüm `IStokGozlemci` örneklerini abone eder) | `Singleton` | Observer — Subject |
| `KritikUyariGozlemcisi` (aynı örnek `IStokGozlemci` olarak da) | `Singleton` | Observer — ConcreteObserver (panel listesi) |
| `IStokGozlemci → StokUyariGunlukGozlemcisi` | `Singleton` | Observer — ConcreteObserver (günlük) |
| `ITalepOnayHandler → TalepOnayZinciriFabrikasi.Olustur()` | `Singleton` | Chain of Responsibility — kurulu zincir |
| `ISevkiyatPaketiBuilder → SevkiyatPaketiBuilder` | `Scoped` | Builder |
| `StokKomutServisi`, `TalepKomutServisi`, `SevkiyatKomutServisi`, `VeriAktarimServisi` | `Scoped` | Facade alt sistemleri |
| `ISevkiyatOperasyonFacade → SevkiyatOperasyonFacade` | `Scoped` | Facade (komut tarafı) |
| `IOperasyonSorguServisi → OperasyonSorguServisi` | `Scoped` | Facade (sorgu tarafı) |
| `IKimlikDogrulamaServisi → KimlikDogrulamaServisi` | `Scoped` | Kimlik doğrulama servisi |

### 2. Statik Fabrikalar, Seçiciler ve Tekil Erişimler

| Sınıf | Metot / Özellik | Çağrıldığı Yerler |
|---|---|---|
| `DepoKonfigurasyon` | `Instance` (`Lazy<T>`) | `SistemDurumController.GetSaglik`, `StokIzleyici.SktKontrolEt`, `OperasyonSorguServisi.DashboardGetir`, `OperasyonDtoHaritalayici.PartiDetayOlustur` |
| `StokCikisStrategySecici` | `StratejiGetir(kategori)` | `SevkiyatKomutServisi.SevkiyatOlustur`, `OperasyonSorguServisi.StratejiOnizle` |
| `SevkiyatDurumStateFabrikasi` | `DurumGetir(durum)` | `SevkiyatKomutServisi.SevkiyatDurumIlerlet` |
| `TalepOnayZinciriFabrikasi` | `Olustur()` | `ServiceCollectionExtensions.AddAfetLojistikServices` (zincir DI ile enjekte edilir) |
| `VeriAktarimAdapterSecici` | `AdapterGetir(kaynakFormat)` | `VeriAktarimServisi.HariciVeriIceAktar` |

### 3. Ortak İş Kuralları

| Kural | Sınıf | Kullanan |
|---|---|---|
| Süresi geçmiş veya boş parti sevk edilemez | `StokKurallari` | `StokCikisStratejisiTabani`, `SevkiyatKomutServisi` |
| Talebi hangi rol onaylayabilir/reddedebilir | `OnayYetkisi` | `TalepKomutServisi` |
| Sevkiyat durumunu hangi rol değiştirebilir | `SevkiyatYetkisi` | `SevkiyatlarController` |

### 4. Doğrulanan Birim Test Paketi

`dotnet test` çalıştırıldığında toplam **80 test** geçmektedir (`0` başarısız, `0` atlanan).
