# KuzeyYıldızı — Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu

## Proje Özeti

**KuzeyYıldızı — Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu**; afet ve acil durum süreçlerinde yardım depolarına gelen bağış malzemelerinin stok ve hacim ($m^3$) takibini yapmak, gıda ve tıbbi ürünlerde son kullanma tarihi (SKT) kontrolünü sağlamak, saha yardım taleplerini yetki hiyerarşisine göre onaylamak ve araç kapasitesine uygun sevkiyat planlaması oluşturmak amacıyla geliştirilmiş uçtan uca bir kriz lojistiği platformudur.

## Mimari Yapı

Sistem, **İstemci-Sunucu (REST)** modeliyle ayrık (decoupled) bir backend + frontend yapısında ve backend tarafında **4 Katmanlı Mimari (`Entities` → `DAL` → `BLL` → `API / Client`)** üzerine inşa edilmiştir:

1. **`AfetLojistik.Entities` (`net8.0`):** Hiçbir katmana bağımlılığı olmayan saf POCO varlıklar ve `enum` tanımları.
2. **`AfetLojistik.DAL` (`net8.0`):** Yalnızca `Entities` katmanına referans veren Entity Framework Core + SQLite veri erişim ve Seed Data katmanı.
3. **`AfetLojistik.BLL` (`net8.0`):** `Entities` ve `DAL` katmanlarına referans veren; tüm iş kurallarını ve 8 GoF tasarım desenini barındıran çekirdek iş mantığı katmanı.
4. **`AfetLojistik.API` (`net8.0`) & `AfetLojistik.Client` (React SPA):** `API` katmanı yalnızca `BLL` ve `Entities` katmanlarına referans verir (`DAL` erişimi yoktur); React istemcisi ise tüm veriyi REST uç noktaları üzerinden tüketir.

**Neden Mikro Hizmetler Yerine Katmanlı Mimari?** Afet anında ağ kesintilerine ve sahadaki kısıtlı altyapıya karşı tek bir kurulum paketiyle hızlı devreye alınabilen, ACID veri bütünlüğünü tek bir SQLite/SQL veritabanı üzerinde garanti eden bir yapı gerekiyordu. Mikro hizmetlerin getireceği dağıtık işlem karmaşıklığı ve ağ gecikmesi yerine, modülerliği ve test edilebilirliği arayüzler ile sağlayan 4 Katmanlı Mimari tercih edilmiştir.

## Teknoloji Yığını

- **Backend:** C# (.NET 8.0), ASP.NET Core Web API, Swagger / OpenAPI
- **Veritabanı & ORM:** Entity Framework Core + SQLite (`AfetLojistikDbContext`, otomatik Seed Data)
- **Frontend:** React (Vite), Tailwind CSS, Lucide Icons (`AfetLojistik.Client`)
- **Test:** xUnit (`AfetLojistik.Tests`)

## 8 GoF Tasarım Deseni Tablosu

| # | Desen | Tam Dosya Yolu | Sınıf Ad(lar)ı | Tetiklendiği API Endpoint | Sunumda 1 Cümlelik Savunma |
|---|-------|----------------|----------------|---------------------------|----------------------------|
| 1 | **Singleton** | `src/AfetLojistik.BLL/Patterns/Singleton/DepoKonfigurasyon.cs` | `DepoKonfigurasyon` | `GET /api/sistemdurum/saglik`, `GET /api/dashboard`, `GET /api/stok` | Depo kapasite limiti ve 7 günlük SKT uyarı eşiği gibi uygulama geneli sabitleri `Lazy<T>` ile thread-safe tekil örnekte tutarak farklı modüllerde tutarsız kopya oluşmasını engelledik. |
| 2 | **Strategy** | `src/AfetLojistik.BLL/Patterns/Strategy/FefoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/AcilOncelikStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/FifoStrategy.cs`<br>`src/AfetLojistik.BLL/Patterns/Strategy/StokCikisStrategySecici.cs` | `FefoStrategy`, `AcilOncelikStrategy`, `FifoStrategy`, `StokCikisStrategySecici` | `GET /api/stok/strateji-onizle`, `POST /api/sevkiyatlar` | Gıda/tıbbi ürünlerde FEFO, barınmada aciliyet önceliği ve giyimde FIFO algoritmalarını `IStokCikisStrategy` arkasına alarak kategoriye göre çalışma zamanında `if-else` yığını kurmadan dinamik seçim yaptık. |
| 3 | **Chain of Responsibility** | `src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/TalepOnayHandlerBase.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/SahaSorumlusuHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/DepoMuduruHandler.cs`<br>`src/AfetLojistik.BLL/Patterns/ChainOfResponsibility/AfetKoordinatoruHandler.cs` | `TalepOnayHandlerBase`, `SahaSorumlusuHandler`, `DepoMuduruHandler`, `AfetKoordinatoruHandler` | `POST /api/talepler`, `PUT /api/talepler/{id}/durum` | Koli miktarı ve kritik tıbbi ürün eşiğine göre talebi Saha Sorumlusu → Depo Müdürü → Afet Koordinatörü halkalarından geçirerek onay yetki hiyerarşisini esnek ve genişletilebilir hale getirdik. |
| 4 | **State** | `src/AfetLojistik.BLL/Patterns/State/HazirlaniyorState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/YoldaState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/TeslimEdildiState.cs`<br>`src/AfetLojistik.BLL/Patterns/State/SevkiyatDurumStateFabrikasi.cs` | `HazirlaniyorState`, `YoldaState`, `TeslimEdildiState`, `SevkiyatDurumStateFabrikasi` | `PUT /api/sevkiyatlar/{id}/durum` | Sevkiyat yaşam döngüsündeki her durumu ayrı bir nesne olarak modelleyip `TeslimEdildi` olan bir sevkiyatın tekrar `Yolda` durumuna çekilmesi gibi geçersiz geçişleri doğrudan durum sınıfı içinde engelledik. |
| 5 | **Observer** | `src/AfetLojistik.BLL/Patterns/Observer/StokIzleyici.cs`<br>`src/AfetLojistik.BLL/Patterns/Observer/KritikUyariGozlemcisi.cs` | `StokIzleyici`, `KritikUyariGozlemcisi` | `GET /api/dashboard`, `POST /api/stok`, `POST /api/sevkiyatlar`, `POST /api/veri-aktarim` | Stok giriş veya çıkış işlemlerinden sonra kritik eşik altı ve `SKT < 7 gün` ihlallerini `StokIzleyici` üzerinden abone gözlemcilere yayınlayarak Dashboard uyarı akışını olay güdümlü besledik. |
| 6 | **Adapter** | `src/AfetLojistik.BLL/Patterns/Adapter/JsonVeriAktarimAdapter.cs`<br>`src/AfetLojistik.BLL/Patterns/Adapter/CsvVeriAktarimAdapter.cs` | `JsonVeriAktarimAdapter`, `CsvVeriAktarimAdapter` | `POST /api/veri-aktarim` | AFAD'ın JSON ve Kızılay/Belediyelerin CSV şemalarındaki harici dosyaları `IVeriAktarimAdapter` arayüzüyle sistemin standart `StokPartisi` ve `YardimTalebi` modellerine dönüştürdük. |
| 7 | **Builder** | `src/AfetLojistik.BLL/Patterns/Builder/SevkiyatPaketiBuilder.cs` | `SevkiyatPaketiBuilder` | `POST /api/sevkiyatlar` | Gönderici depo, hedef bölge, araç plakası/kapasitesi, soğuk zincir gereksinimi ve malzeme kalemlerinden oluşan karmaşık `SevkiyatPaketi` nesnesini kapasite doğrulamasıyla adım adım inşa ettik. |
| 8 | **Facade** | `src/AfetLojistik.BLL/Patterns/Facade/SevkiyatOperasyonFacade.cs` | `SevkiyatOperasyonFacade` | Tüm API Controller'ları (`/api/dashboard`, `/api/stok`, `/api/talepler`, `/api/sevkiyatlar`, `/api/veri-aktarim`) | `API` katmanını `DAL` ve 7 alt desenin karmaşıklığından izole ederek tek bir giriş kapısı üzerinden Strategy, Builder, stok düşümü ve Observer bildirimlerini atomik biçimde koordine ettik. |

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

Proje kök dizininde aşağıdaki komutu çalıştırarak xUnit test paketini doğrulayabilirsiniz:

```bash
dotnet test
```
