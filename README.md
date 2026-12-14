# Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu

Afet ve acil durum süreçlerinde yardım depolarına gelen bağış malzemelerinin stok takibini yapan, gıda ve tıbbi ürünlerde son kullanma tarihi (SKT) kontrolünü sağlayan, saha yardım taleplerini yetki hiyerarşisine göre onaylayan ve araç kapasitesine göre öncelikli sevkiyat planlaması oluşturan ayrık (decoupled) **.NET 8 Web API + React (Vite)** uygulaması.

## Mimari Yapı

Proje backend ve frontend olarak iki ana bileşenden oluşur:

### Backend (`AfetLojistik.sln` — 4 Katmanlı Mimari)
1. **`AfetLojistik.Entities`** (`net8.0`): Saf varlık (POCO) modelleri ve `enum` tanımları. Hiçbir katmana bağımlılığı yoktur.
2. **`AfetLojistik.DAL`** (`net8.0`): Veri erişim katmanı. Yalnızca `AfetLojistik.Entities` katmanına referans verir.
3. **`AfetLojistik.BLL`** (`net8.0`): İş kuralları, doğrulamalar ve 8 GoF tasarım deseninin bulunduğu çekirdek katman. `Entities` ve `DAL` katmanlarına referans verir.
4. **`AfetLojistik.API`** (`net8.0` - ASP.NET Core Web API): Sunum/API katmanı. Yalnızca `BLL` ve `Entities` katmanlarına referans verir (`DAL` katmanına doğrudan erişimi yoktur). Swagger ve React geliştirme portları için CORS yapılandırılmıştır.

### Frontend (`AfetLojistik.Client` — React + Vite + Tailwind CSS)
- Modern koyu lacivert/slate kriz kontrol merkezi arayüzü (SPA).
- Modüller: **Dashboard**, **Stok Yönetimi**, **Talep Onay Merkezi**, **Sevkiyat Planlama**, **Dış Veri Aktarımı**.

## Fonksiyonel Modüller

1. **Bağış ve Depo Stok Kabul Modülü:** Kategori, barkod, birim hacim ($m^3$), kritik eşik ve parti bazlı SKT/raf konumu takibi; anlık depo doluluk kontrolü.
2. **Saha Talep ve Onay Yönetimi Modülü:** *Kritik / Yüksek / Normal* öncelikli saha talepleri, kademeli onay akışı ve dış kurumlardan (AFAD, Kızılay, Belediyeler) CSV/JSON veri içe aktarımı.
3. **Akıllı Sevkiyat ve Araç Planlama Modülü:** Malzeme kategorisine göre dinamik stok çıkış stratejileri, araç kapasitesine uygun yükleme planı ve sevkiyat yaşam döngüsü takibi.
4. **Kritik Uyarı ve İzleme Merkezi:** Kritik stok eşiği ve SKT'sine 7 günden az kalan partiler için canlı uyarı akışı.

## Uygulanan Tasarım Desenleri (8 GoF Deseni)

- **Strategy (`IStokCikisStrategy`):** Kategoriye göre dinamik stok çıkışı (*FEFO, Acil Öncelik, FIFO*).
- **Chain of Responsibility (`ITalepOnayHandler`):** Koli miktarı ve kritikliğe göre kademeli talep onayı (*Saha Sorumlusu → Depo Müdürü → Afet Bölge Koordinatörü*).
- **State (`ISevkiyatDurumState`):** Sevkiyat yaşam döngüsü (*Hazırlanıyor → Yolda → Teslim Edildi*) durum geçişleri.
- **Observer (`IStokGozlemci`, `IStokSubject`):** Kritik eşik ve SKT uyarılarının canlı bildirilmesi.
- **Adapter (`IVeriAktarimAdapter`):** Farklı dış kurum CSV/JSON şemalarının sistem modellerine dönüştürülmesi.
- **Builder (`ISevkiyatPaketiBuilder`):** Sevkiyat paketi ve manifestosunun adım adım oluşturulması.
- **Facade (`ISevkiyatOperasyonFacade`):** API katmanının karmaşık BLL operasyonlarını tek bir kapı üzerinden çağırması.
- **Singleton (`DepoKonfigurasyon`):** `Lazy<T>` tabanlı thread-safe merkezi depo konfigürasyon yönetimi (veritabanı bağlantısı EF Core ile yönetilir).
