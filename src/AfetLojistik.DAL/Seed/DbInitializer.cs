using AfetLojistik.DAL.Context;
using AfetLojistik.DAL.Security;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.DAL.Seed;

/// <summary>
/// Uygulama ilk açıldığında SQLite veritabanını oluşturan ve başlangıç senaryo verilerini yükleyen başlatıcı.
/// </summary>
public static class DbInitializer
{
    public static void Baslat(AfetLojistikDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Depolar.Any())
            return;

        var depolar = new List<Depo>
        {
            new() { Id = 1, DepoAdi = "Ankara Ana Lojistik Merkezi", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 3420 },
            new() { Id = 2, DepoAdi = "Adana Bölge Aktarma Deposu", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 2689.6 },
            new() { Id = 3, DepoAdi = "İstanbul Avrupa Hub", Sehir = "İstanbul", ToplamKapasiteM3 = 6000, MevcutDolulukM3 = 3910 }
        };
        context.Depolar.AddRange(depolar);

        var kullanicilar = new List<Kullanici>
        {
            new() { Id = 1, AdSoyad = "Ahmet Yılmaz", KullaniciAdi = "koordinator.ahmet", Sifre = SifreHasher.Hashle("123456"), Rol = KullaniciRolu.AfetKoordinatoru, DepoId = null },
            new() { Id = 2, AdSoyad = "Elif Demir", KullaniciAdi = "mudur.elif", Sifre = SifreHasher.Hashle("123456"), Rol = KullaniciRolu.DepoMuduru, DepoId = 1 },
            new() { Id = 3, AdSoyad = "Mehmet Kaya", KullaniciAdi = "saha.mehmet", Sifre = SifreHasher.Hashle("123456"), Rol = KullaniciRolu.SahaSorumlusu, DepoId = 2 },
            new() { Id = 4, AdSoyad = "Zeynep Aksoy", KullaniciAdi = "operator.zeynep", Sifre = SifreHasher.Hashle("123456"), Rol = KullaniciRolu.Operator, DepoId = 1 }
        };
        context.Kullanicilar.AddRange(kullanicilar);

        var malzemeler = new List<Malzeme>
        {
            new() { Id = 1, Barkod = "8690001122001", MalzemeAdi = "Bebek Maması (0-6 Ay)", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.18, KritikEsik = 60 },
            new() { Id = 2, Barkod = "8690003344002", MalzemeAdi = "İnsülin Soğuk Zincir Kiti", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.12, KritikEsik = 50 },
            new() { Id = 3, Barkod = "8690005566003", MalzemeAdi = "İçme Suyu (5L x 4)", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.08, KritikEsik = 300 },
            new() { Id = 4, Barkod = "8690007788004", MalzemeAdi = "Kışlık Aile Çadırı (16 m²)", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.85, KritikEsik = 50 },
            new() { Id = 5, Barkod = "8690009900005", MalzemeAdi = "Termal Battaniye (10lu Paket)", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.22, KritikEsik = 120 },
            new() { Id = 6, Barkod = "8690004455006", MalzemeAdi = "Acil Tıbbi Müdahale Seti", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.15, KritikEsik = 80 }
        };
        context.Malzemeler.AddRange(malzemeler);

        var bugun = DateTime.Today;
        var partiler = new List<StokPartisi>
        {
            // SKT'si 3 gün sonra dolacak parti (Observer & FEFO senaryosu)
            new() { Id = 1088, DepoId = 2, MalzemeId = 1, Miktar = 45, GirisTarihi = bugun.AddDays(-40), SonKullanmaTarihi = bugun.AddDays(3), RafKodu = "A-14" },
            // Kritik stok eşiğinin altında İnsülin (18 < 50)
            new() { Id = 1091, DepoId = 1, MalzemeId = 2, Miktar = 18, GirisTarihi = bugun.AddDays(-25), SonKullanmaTarihi = bugun.AddDays(21), RafKodu = "S-01" },
            // Yüksek stoklu gıda partisi
            new() { Id = 1095, DepoId = 1, MalzemeId = 3, Miktar = 1450, GirisTarihi = bugun.AddDays(-12), SonKullanmaTarihi = bugun.AddMonths(11), RafKodu = "B-02" },
            // Barınma
            new() { Id = 1102, DepoId = 2, MalzemeId = 4, Miktar = 210, GirisTarihi = bugun.AddDays(-20), SonKullanmaTarihi = null, RafKodu = "D-04" },
            // Giyim (FIFO testine uygun eski/yeni partiler)
            new() { Id = 1108, DepoId = 3, MalzemeId = 5, Miktar = 640, GirisTarihi = bugun.AddDays(-10), SonKullanmaTarihi = null, RafKodu = "E-09" },
            // Acil tıbbi müdahale seti (sevkiyat testleri için yeterli stok)
            new() { Id = 1112, DepoId = 1, MalzemeId = 6, Miktar = 500, GirisTarihi = bugun.AddDays(-5), SonKullanmaTarihi = bugun.AddMonths(6), RafKodu = "S-03" },
            // Bebek maması ek parti (FEFO karşılaştırması için uzak SKT'li parti)
            new() { Id = 1115, DepoId = 2, MalzemeId = 1, Miktar = 120, GirisTarihi = bugun.AddDays(-3), SonKullanmaTarihi = bugun.AddDays(45), RafKodu = "A-16" },
            // Adana deposunda eşik altı İçme Suyu partisi (120 < 300; depo bazlı kritik stok senaryosu)
            new() { Id = 1118, DepoId = 2, MalzemeId = 3, Miktar = 120, GirisTarihi = bugun.AddDays(-2), SonKullanmaTarihi = bugun.AddMonths(10), RafKodu = "B-05" }
        };
        context.StokPartileri.AddRange(partiler);

        var talepler = new List<YardimTalebi>
        {
            new() { Id = 501, TalepEdenBolge = "Hatay / Defne Sahra Hastanesi", MalzemeId = 6, IstenenMiktar = 320, AciliyetSeviyesi = AciliyetSeviyesi.Kritik, OnayDurumu = OnayDurumu.Onaylandi, GerekenOnayRolu = KullaniciRolu.AfetKoordinatoru, OnaylayanRol = KullaniciRolu.AfetKoordinatoru, OnaylayanKullaniciAdi = "koordinator.ahmet", KararTarihi = bugun, TalepTarihi = bugun },
            new() { Id = 502, TalepEdenBolge = "Adıyaman / Gölbaşı Çadırkent", MalzemeId = 4, IstenenMiktar = 140, AciliyetSeviyesi = AciliyetSeviyesi.Yuksek, OnayDurumu = OnayDurumu.Onaylandi, GerekenOnayRolu = KullaniciRolu.DepoMuduru, OnaylayanRol = KullaniciRolu.DepoMuduru, OnaylayanKullaniciAdi = "mudur.elif", KararTarihi = bugun, TalepTarihi = bugun },
            new() { Id = 503, TalepEdenBolge = "Kahramanmaraş / Pazarcık", MalzemeId = 5, IstenenMiktar = 40, AciliyetSeviyesi = AciliyetSeviyesi.Normal, OnayDurumu = OnayDurumu.Onaylandi, GerekenOnayRolu = KullaniciRolu.SahaSorumlusu, OnaylayanRol = KullaniciRolu.SahaSorumlusu, OnaylayanKullaniciAdi = "saha.mehmet", KararTarihi = bugun.AddDays(-1), TalepTarihi = bugun.AddDays(-1) },
            new() { Id = 504, TalepEdenBolge = "Malatya / Doğanşehir", MalzemeId = 1, IstenenMiktar = 85, AciliyetSeviyesi = AciliyetSeviyesi.Kritik, OnayDurumu = OnayDurumu.Onaylandi, GerekenOnayRolu = KullaniciRolu.DepoMuduru, OnaylayanRol = KullaniciRolu.DepoMuduru, OnaylayanKullaniciAdi = "mudur.elif", KararTarihi = bugun.AddDays(-1), TalepTarihi = bugun.AddDays(-1) },
            new() { Id = 505, TalepEdenBolge = "Osmaniye / Merkez Konteyner Kent", MalzemeId = 5, IstenenMiktar = 35, AciliyetSeviyesi = AciliyetSeviyesi.Normal, OnayDurumu = OnayDurumu.Bekliyor, GerekenOnayRolu = KullaniciRolu.SahaSorumlusu, OnaylayanRol = null, OnaylayanKullaniciAdi = null, KararTarihi = null, TalepTarihi = bugun },
            new() { Id = 506, TalepEdenBolge = "Gaziantep / İslahiye", MalzemeId = 4, IstenenMiktar = 180, AciliyetSeviyesi = AciliyetSeviyesi.Yuksek, OnayDurumu = OnayDurumu.UstMakamaAktarildi, GerekenOnayRolu = KullaniciRolu.DepoMuduru, OnaylayanRol = null, OnaylayanKullaniciAdi = null, KararTarihi = null, TalepTarihi = bugun },
            new() { Id = 507, TalepEdenBolge = "Hatay / Antakya Devlet Hastanesi", MalzemeId = 2, IstenenMiktar = 40, AciliyetSeviyesi = AciliyetSeviyesi.Kritik, OnayDurumu = OnayDurumu.UstMakamaAktarildi, GerekenOnayRolu = KullaniciRolu.AfetKoordinatoru, OnaylayanRol = null, OnaylayanKullaniciAdi = null, KararTarihi = null, TalepTarihi = bugun }
        };
        context.YardimTalepleri.AddRange(talepler);

        var sevkiyatlar = new List<Sevkiyat>
        {
            new() { Id = 2041, TalepId = 501, AracPlaka = "06 AFD 118", AracTipi = "Soğuk Hava Aracı", Durum = SevkiyatDurumu.Yolda, OlusturmaTarihi = bugun },
            new() { Id = 2042, TalepId = 502, AracPlaka = "01 KZL 904", AracTipi = "Tır", Durum = SevkiyatDurumu.Hazirlaniyor, OlusturmaTarihi = bugun },
            new() { Id = 2039, TalepId = 503, AracPlaka = "34 BLD 312", AracTipi = "Kamyon", Durum = SevkiyatDurumu.TeslimEdildi, OlusturmaTarihi = bugun.AddDays(-1) }
        };
        context.Sevkiyatlar.AddRange(sevkiyatlar);

        context.SaveChanges();
    }
}
