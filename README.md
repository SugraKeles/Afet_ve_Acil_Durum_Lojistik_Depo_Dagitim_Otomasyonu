# KuzeyYıldızı — Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu

## Proje Özeti

**KuzeyYıldızı — Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu**; afet ve acil durum süreçlerinde yardım depolarına gelen bağış malzemelerinin stok ve hacim ($m^3$) takibini yapmak, gıda ve tıbbi ürünlerde son kullanma tarihi (SKT) kontrolünü sağlamak, saha yardım taleplerini yetki hiyerarşisine göre onaylamak ve araç kapasitesine uygun sevkiyat planlaması oluşturmak amacıyla geliştirilmiş uçtan uca bir kriz lojistiği platformudur.

## Mimari Yapı

Sistem, **İstemci-Sunucu (REST)** modeliyle ayrık (decoupled) bir backend + frontend yapısında ve backend tarafında **4 Katmanlı Mimari (`Entities` → `DAL` → `BLL` → `API / Client`)** üzerine inşa edilmiştir:

1. **`AfetLojistik.Entities` (`net8.0`):** Hiçbir katmana bağımlılığı olmayan saf POCO varlıklar ve `enum` tanımları.
2. **`AfetLojistik.DAL` (`net8.0`):** Yalnızca `Entities` katmanına referans veren Entity Framework Core + SQLite veri erişim (`AfetLojistikDbContext`), şifre hash'leme (`SifreHasher`) ve Seed Data katmanı. Ayrı bir Repository katmanı yoktur; EF Core `DbContext` Repository ve Unit of Work görevini görür (**YAGNI**).
3. **`AfetLojistik.BLL` (`net8.0`):** `Entities` ve `DAL` katmanlarına referans veren; iş kurallarını, kimlik doğrulama servisini, sorgu servisini ve 8 GoF tasarım desenini (Adapter ve Strategy tabanlarında kullanılan Template Method ile birlikte) barındıran çekirdek iş mantığı katmanı.
4. **`AfetLojistik.API` (`net8.0`) & `AfetLojistik.Client` (React SPA):** `API` katmanı yalnızca `BLL` ve `Entities` katmanlarına referans verir (`DAL` erişimi yoktur); JWT Bearer kimlik doğrulama ve rol bazlı yetkilendirme içerir; React istemcisi tüm veriyi REST uç noktaları üzerinden tüketir.

**Neden Mikro Hizmetler Yerine Katmanlı Mimari?** Afet anında ağ kesintilerine ve sahadaki kısıtlı altyapıya karşı tek bir kurulum paketiyle hızlı devreye alınabilen, ACID veri bütünlüğünü tek bir SQLite/SQL veritabanı üzerinde garanti eden bir yapı gerekiyordu. Mikro hizmetlerin getireceği dağıtık işlem karmaşıklığı ve ağ gecikmesi yerine, modülerliği ve test edilebilirliği arayüzler ile sağlayan 4 Katmanlı Mimari tercih edilmiştir.

## Teknoloji Yığını

- **Backend:** C# (.NET 8.0), ASP.NET Core Web API, JWT Bearer Auth, Swagger / OpenAPI
- **Veritabanı & ORM:** Entity Framework Core + SQLite (`AfetLojistikDbContext`, otomatik Seed Data)
- **Frontend:** React (Vite), Tailwind CSS, Lucide Icons (`AfetLojistik.Client`)
- **Test:** xUnit (`AfetLojistik.Tests`, **80 test**)

## Tasarım Desenleri Özeti

Projede **8 GoF tasarım deseni** (`Singleton`, `Strategy`, `Chain of Responsibility`, `State`, `Observer`, `Adapter`, `Builder`, `Facade`) uygulanmıştır; ayrıca `VeriAktarimAdapterTabani` ve `StokCikisStratejisiTabani` taban sınıflarında **Template Method** kullanılmaktadır. Ayrıntılı rol, DI ve test eşleştirmesi için [DESEN_HARITASI.md](DESEN_HARITASI.md) dosyasına bakın.

| # | Desen | Tam Dosya Yolu | Sınıf Ad(lar)ı | Kullanıldığı Controller / Endpoint | Kısa Açıklama |
|---|-------|----------------|----------------|------------------------------------|---------------|
| 1 | **Singleton** | `src/AfetLojistik.BLL/Patterns/Singleton/DepoKonfigurasyon.cs` | `DepoKonfigurasyon` | `GET /api/sistemdurum/saglik`, `GET /api/dashboard`, `GET /api/stok` | Depo kapasite limiti ve 7 günlük SKT uyarı eşiği gibi uygulama geneli sabitleri `Lazy<T>` ile thread-safe tekil örnekte tutar. |
| 2 | **Strategy** | `src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStratejisiTabani.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/FefoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/AcilOncelikStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/FifoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStrategySecici.cs` | `StokCikisStratejisiTabani`, `FefoStrategy`, `AcilOncelikStrategy`, `FifoStrategy`, `StokCikisStrategySecici` | `GET /api/stok/strateji-onizle`, `POST /api/sevkiyatlar` | Gıda/tıbbi ürünlerde FEFO, barınmada aciliyet önceliği ve giyimde FIFO algoritmalarını `IStokCikisStrategy` arkasında seçiciyle belirler. |
| 3 | **Chain of Responsibility** | `src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/TalepOnayHandlerBase.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/SahaSorumlusuHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/DepoMuduruHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/AfetKoordinatoruHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/ZincirAdimi.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/TalepOnayZinciriFabrikasi.cs` | `TalepOnayHandlerBase`, `SahaSorumlusuHandler`, `DepoMuduruHandler`, `AfetKoordinatoruHandler`, `ZincirAdimi`, `TalepOnayZinciriFabrikasi` | `GET /api/talepler`, `POST /api/talepler`, `PUT /api/talepler/{id}/durum` | Koli miktarı (50 / 250) ve kritik tıbbi ürün kuralına göre talebin yetkili onay makamını ve devir izini belirler (`SahaSorumlusu → DepoMuduru → AfetKoordinatoru`). |
| 4 | **State** | `src/AfetLojistik.BLL/Patterns/State/HazirlaniyorState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/YoldaState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/TeslimEdildiState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/SevkiyatDurumStateFabrikasi.cs` | `HazirlaniyorState`, `YoldaState`, `TeslimEdildiState`, `SevkiyatDurumStateFabrikasi` | `PUT /api/sevkiyatlar/{id}/durum` | Sevkiyat yaşam döngüsündeki her durumu ayrı sınıfta modelleyip `TeslimEdildi → Yolda` gibi geçersiz geçişleri engeller. |
| 5 | **Observer** | `src/AfetLojistik.BLL/Patterns/Observer/StokIzleyici.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/KritikUyariGozlemcisi.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/StokUyariGunlukGozlemcisi.cs` | `StokIzleyici`, `KritikUyariGozlemcisi`, `StokUyariGunlukGozlemcisi` | `GET /api/dashboard`, `POST /api/stok`, `POST /api/sevkiyatlar`, `POST /api/veri-aktarim` | Depo bazlı kritik stok ve parti bazlı `SKT ≤ 7 gün` uyarılarını **senkron** olarak tüm abonelere yayınlar (panel uyarı listesi ve uygulama günlüğü). |
| 6 | **Adapter** *(+ Template Method)* | `src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterTabani.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimTipleri.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/JsonVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/AfadJsonOkuyucu.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/CsvVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/BelediyeCsvOkuyucu.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/KizilayCsvVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/KizilayCsvOkuyucu.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/VeriAktarimAdapterSecici.cs` | `VeriAktarimAdapterTabani`, `JsonVeriAktarimAdapter`, `CsvVeriAktarimAdapter`, `KizilayCsvVeriAktarimAdapter`, `AfadJsonOkuyucu`, `BelediyeCsvOkuyucu`, `KizilayCsvOkuyucu`, `VeriAktarimAdapterSecici` | `POST /api/veri-aktarim` | AFAD JSON, Belediye konumsal CSV ve Türk Kızılay barkod tabanlı CSV şemalarını okuyan sınıfları (Adaptee) adaptörlerle sisteme uyarlar, ortak Template Method akışıyla dönüştürür ve satır bazlı hata raporu üretir. |
| 7 | **Builder** | `src/AfetLojistik.BLL/Patterns/Builder/SevkiyatPaketiBuilder.cs` | `SevkiyatPaketiBuilder` | `POST /api/sevkiyatlar` | Gönderici depo, hedef bölge, araç plakası/kapasitesi, soğuk zincir ve malzeme kalemlerinden oluşan `SevkiyatPaketi` nesnesini hacim doğrulamasıyla adım adım inşa eder. |
| 8 | **Facade** *(Komut / Sorgu Ayrımı)* | `src/AfetLojistik.BLL/Patterns/Facade/SevkiyatOperasyonFacade.cs`<br>`src/AfetLojistik.BLL/Services/SevkiyatKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/StokKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/TalepKomutServisi.cs`<br>`src/AfetLojistik.BLL/Services/VeriAktarimServisi.cs`<br>`src/AfetLojistik.BLL/Services/OperasyonSorguServisi.cs`<br>`src/AfetLojistik.BLL/Services/OperasyonDtoHaritalayici.cs` | `SevkiyatOperasyonFacade`, `SevkiyatKomutServisi`, `StokKomutServisi`, `TalepKomutServisi`, `VeriAktarimServisi`, `OperasyonSorguServisi`, `OperasyonDtoHaritalayici` | Komut (`ISevkiyatOperasyonFacade`): `StokController.Post`, `TaleplerController.Post`/`DurumGuncelle`, `SevkiyatlarController.Post`/`DurumGuncelle`, `VeriAktarimController.Post`<br>Sorgu (`IOperasyonSorguServisi`): `DashboardController.Get`, `StokController.Get`/`StratejiOnizle`, `TaleplerController.Get`, `SevkiyatlarController.Get` | Facade iş kuralı içermez; yazma isteklerini dört komut servisine yönlendirir. Salt okuma sorguları `OperasyonSorguServisi`'ndedir (`AuthController` ve `SistemDurumController` Facade kullanmaz). |

## Yerelde Çalıştırma (2 Terminal Adımı)

**Terminal 1 (Backend — .NET 8 Web API & Swagger):**
```bash
dotnet run --project src/AfetLojistik.API
```
*(Varsayılan adres: `http://localhost:5048` — Swagger UI: `http://localhost:5048/swagger`)*

**Terminal 2 (Frontend — React + Vite):**
```bash
cd AfetLojistik.Client && npm run dev
```
*(Varsayılan adres: `http://localhost:5173`)*

## Birim Testleri Çalıştırma

Proje kök dizininde aşağıdaki komutu çalıştırarak **80 testlik** xUnit paketini doğrulayabilirsiniz:

```bash
dotnet test
```
