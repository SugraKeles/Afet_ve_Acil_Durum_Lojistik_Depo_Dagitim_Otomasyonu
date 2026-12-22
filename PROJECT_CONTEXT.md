# Proje Bağlam ve Mimari Rehberi (AI Agent Instruction Document)

Bu doküman; **Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu** projesinin fonksiyonel gereksinimlerini, ayrık yazılım mimarisini, kodlama kurallarını ve uygulanacak tasarım desenlerini tanımlamak amacıyla hazırlanmıştır.

## 1. Proje Özeti ve Teknoloji Yığını

* **Proje Adı:** Afet ve Acil Durum Lojistik & Depo Dağıtım Otomasyonu
* **Mimari Yaklaşım:** Ayrık (Decoupled) Backend + Frontend Mimarisi
* **Backend:** C# (.NET 8.0), ASP.NET Core Web API (`AfetLojistik.API`), Entity Framework Core (SQLite), Swagger/OpenAPI
* **Frontend:** React + Vite (`AfetLojistik.Client`), Tailwind CSS, Lucide Icons
* **Çözülen Problem:** Afet ve acil durum süreçlerinde yardım depolarına gelen bağış malzemelerinin stok takibini yapmak, gıda ve tıbbi ürünlerde son kullanma tarihi (SKT) kontrolünü sağlamak, saha yardım taleplerini yetki hiyerarşisine göre onaylamak ve araç kapasitesine göre öncelikli sevkiyat planlaması oluşturmak.

## 2. Fonksiyonel Modüller

1. **Bağış ve Depo Stok Kabul Modülü:** Malzemelerin kategori, barkod, birim hacim ($m^3$), kritik eşik ve parti bazlı SKT/raf konumu ile kaydı; depo toplam hacim kapasitesi ($m^3$) kontrolü.
2. **Saha Talep ve Onay Yönetimi Modülü:** *Kritik, Yüksek, Normal* öncelikli saha talepleri; koli miktarı ve kritikliğe göre otomatik kademeli onay zinciri (*Saha Sorumlusu → Depo Müdürü → Afet Bölge Koordinatörü*); AFAD/Kızılay/Belediye CSV/JSON veri aktarımı.
3. **Akıllı Sevkiyat ve Araç Planlama Modülü:** Kategoriye göre dinamik stok çıkış algoritmaları (*FEFO, Acil Öncelik, FIFO*), araç kapasitesine (*Tır, Kamyon, Soğuk Hava Aracı, Panelvan*) uygun sevkiyat paketi oluşturma ve yaşam döngüsü (*Hazırlanıyor → Yolda → Teslim Edildi*) takibi.
4. **Kritik Uyarı ve İzleme Merkezi:** Kritik stok eşiği altına düşen ürünler ve SKT'sine 7 günden az kalan partiler için canlı uyarı akışı.

## 3. Yazılım Mimarisi ve Katman Kuralları

### Backend (`AfetLojistik.sln`)
1. **`AfetLojistik.Entities`:** Veritabanı tablolarına karşılık gelen saf varlık (POCO) sınıfları ve `enum` tanımları (`Kullanici`, `Depo`, `Malzeme`, `StokPartisi`, `YardimTalebi`, `Sevkiyat`, `SevkiyatPaketi`). Hiçbir katmana bağımlılığı yoktur.
2. **`AfetLojistik.DAL`:** Veritabanı bağlantısı (EF Core `DbContext`), şifre hash'leme ve başlangıç verisi. Ayrı Repository katmanı yoktur; `DbContext` Repository ve Unit of Work görevini görür. Yalnızca `Entities` katmanına referans verir.
3. **`AfetLojistik.BLL`:** Tüm iş kuralları, doğrulamalar ve 8 tasarım deseninin uygulandığı çekirdek katman. `Entities` ve `DAL` katmanlarına referans verir.
4. **`AfetLojistik.API`:** ASP.NET Core Web API katmanı. **Kesin Kural:** `API` katmanı yalnızca `BLL` ve `Entities` katmanlarına referans verebilir; `DAL` katmanına asla doğrudan erişemez ve Controller sınıfları içerisinde SQL sorgusu veya karmaşık iş kuralı bulunmaz. React istemcisi (`localhost:5173` vb.) için CORS aktiftir.

### Frontend (`AfetLojistik.Client`)
- React + Vite + Tailwind CSS tabanlı SPA.
- Koyu lacivert/slate kriz kontrol merkezi teması (`#0F172A`, `#1E293B`), durum vurguları (`#EF4444` Kritik, `#F97316` Yüksek Öncelik, `#10B981` Onaylı/Teslim Edildi).
- Tüm API istekleri servis katmanı üzerinden `AfetLojistik.API` endpoint'lerine yönlendirilir.

## 4. Kesinleşen 8 Tasarım Deseni (GoF Design Patterns)

1. **Strategy (`IStokCikisStrategy`):** `FefoStrategy`, `AcilOncelikStrategy`, `FifoStrategy`.
2. **Chain of Responsibility (`ITalepOnayHandler`):** `SahaSorumlusuHandler` (0-50) → `DepoMuduruHandler` (51-250) → `AfetKoordinatoruHandler` (251+ veya kritik tıbbi).
3. **State (`ISevkiyatDurumState`):** Sevkiyat durum geçişleri (*Hazırlanıyor → Yolda → Teslim Edildi*).
4. **Observer (`IStokGozlemci` / `IStokSubject`, `StokIzleyici`):** Kritik eşik ve SKT < 7 gün uyarı yayını.
5. **Adapter (`IVeriAktarimAdapter`):** Dış kurum CSV/JSON verilerinin `StokPartisi` / `YardimTalebi` listelerine dönüştürülmesi (her kurum biçimi için ayrı okuyucu/Adaptee ve adaptör).
6. **Builder (`ISevkiyatPaketiBuilder`):** Sevkiyat paketi ve manifestosunun adım adım inşası.
7. **Facade (`ISevkiyatOperasyonFacade`):** Controller katmanının alt sistemleri tek giriş kapısı üzerinden koordine etmesi.
8. **Singleton (`DepoKonfigurasyon`):** `Lazy<T>` tabanlı thread-safe merkezi depo konfigürasyonu (veritabanı bağlantısı EF Core ile yönetildiği için `DbBaglantiYoneticisi` kullanılmaz).

## 5. Kodlama İlkeleri

* **SOLID Prensipleri:** SRP, OCP ve DIP kurallarına tam uyum.
* **Temiz Kod:** Türkçe domain terminolojisine uygun, okunaklı ve tutarlı isimlendirme.
