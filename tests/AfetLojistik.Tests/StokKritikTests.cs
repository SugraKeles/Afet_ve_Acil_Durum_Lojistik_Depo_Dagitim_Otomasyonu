using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class StokKritikTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly StokIzleyici _stokIzleyici;
    private readonly KritikUyariGozlemcisi _gozlemci;
    private readonly SevkiyatOperasyonFacade _facade;
    private readonly OperasyonSorguServisi _sorgu;

    public StokKritikTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AfetLojistikDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AfetLojistikDbContext(options);
        _db.Database.EnsureCreated();

        _stokIzleyici = new StokIzleyici();
        _gozlemci = new KritikUyariGozlemcisi();
        _facade = new SevkiyatOperasyonFacade(
            _db,
            new SevkiyatPaketiBuilder(),
            _stokIzleyici,
            _gozlemci);
        _sorgu = new OperasyonSorguServisi(_db, _stokIzleyici, _gozlemci);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Fact]
    public void KritikStok_AyniDepodaIkiPartiToplamiEsigiGeciyorsa_UyariUretmemeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8692001", MalzemeAdi = "Bebek Maması", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.2, KritikEsik = 60 });
        _db.StokPartileri.AddRange(
            new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 45, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(30), RafKodu = "A-01" },
            new StokPartisi { Id = 2, DepoId = 1, MalzemeId = 1, Miktar = 30, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(40), RafKodu = "A-02" });
        _db.SaveChanges();

        var dashboard = _sorgu.DashboardGetir();

        Assert.DoesNotContain(dashboard.KritikUyarilar, u => u.Seviye == "KRİTİK");
        Assert.Equal("0 Kalem", dashboard.Kpis.Single(k => k.Id == "kritik-urun").Deger);
    }

    [Fact]
    public void KritikStok_DepoToplamiEsigiAltindaysa_TekKritikUyariUretmeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8692002", MalzemeAdi = "Bebek Maması", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.2, KritikEsik = 60 });
        _db.StokPartileri.AddRange(
            new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 20, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(30), RafKodu = "A-01" },
            new StokPartisi { Id = 2, DepoId = 1, MalzemeId = 1, Miktar = 25, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(40), RafKodu = "A-02" });
        _db.SaveChanges();

        var dashboard = _sorgu.DashboardGetir();

        var kritik = Assert.Single(dashboard.KritikUyarilar.Where(u => u.Seviye == "KRİTİK"));
        Assert.Equal(1, kritik.PartiId);
        Assert.Equal("1 Kalem", dashboard.Kpis.Single(k => k.Id == "kritik-urun").Deger);
    }

    [Fact]
    public void KritikStok_FarkliDepolarAyriHesaplanmali()
    {
        _db.Depolar.AddRange(
            new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 },
            new Depo { Id = 2, DepoAdi = "Adana Depo", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8692003", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 50 });
        _db.StokPartileri.AddRange(
            new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 100, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(60), RafKodu = "A-01" },
            new StokPartisi { Id = 2, DepoId = 2, MalzemeId = 1, Miktar = 10, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(60), RafKodu = "B-01" });
        _db.SaveChanges();

        var dashboard = _sorgu.DashboardGetir();

        var kritik = Assert.Single(dashboard.KritikUyarilar.Where(u => u.Seviye == "KRİTİK"));
        Assert.Equal(2, kritik.PartiId);
        Assert.Contains("Adana Depo", kritik.Baslik);
        Assert.Equal("1 Kalem", dashboard.Kpis.Single(k => k.Id == "kritik-urun").Deger);
    }

    [Fact]
    public void StoklariGetir_KritikMi_DepoToplamindanHesaplanmali()
    {
        _db.Depolar.AddRange(
            new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 },
            new Depo { Id = 2, DepoAdi = "Adana Depo", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8692004", MalzemeAdi = "Bebek Maması", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.2, KritikEsik = 60 });
        _db.StokPartileri.AddRange(
            new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 45, GirisTarihi = DateTime.Today, RafKodu = "A-01" },
            new StokPartisi { Id = 2, DepoId = 1, MalzemeId = 1, Miktar = 30, GirisTarihi = DateTime.Today, RafKodu = "A-02" },
            new StokPartisi { Id = 3, DepoId = 2, MalzemeId = 1, Miktar = 20, GirisTarihi = DateTime.Today, RafKodu = "B-01" },
            new StokPartisi { Id = 4, DepoId = 2, MalzemeId = 1, Miktar = 25, GirisTarihi = DateTime.Today, RafKodu = "B-02" });
        _db.SaveChanges();

        var sonuc = _sorgu.StoklariGetir();

        Assert.False(sonuc.Single(p => p.Id == 1).KritikMi);
        Assert.False(sonuc.Single(p => p.Id == 2).KritikMi);
        Assert.True(sonuc.Single(p => p.Id == 3).KritikMi);
        Assert.True(sonuc.Single(p => p.Id == 4).KritikMi);
    }

    [Fact]
    public void SktKontrol_SinirDegerleri()
    {
        var izleyici = new StokIzleyici();
        var gozlemci = new KritikUyariGozlemcisi();
        izleyici.AboneEkle(gozlemci);

        var malzeme = new Malzeme { Id = 1, MalzemeAdi = "Konserve", KritikEsik = 10 };
        var bugun = DateTime.Today;

        izleyici.SktKontrolEt(new StokPartisi { Id = 10, MalzemeId = 1, Miktar = 50, RafKodu = "R-1", SonKullanmaTarihi = bugun.AddDays(7) }, malzeme);
        izleyici.SktKontrolEt(new StokPartisi { Id = 11, MalzemeId = 1, Miktar = 50, RafKodu = "R-2", SonKullanmaTarihi = bugun.AddDays(8) }, malzeme);
        izleyici.SktKontrolEt(new StokPartisi { Id = 12, MalzemeId = 1, Miktar = 50, RafKodu = "R-3", SonKullanmaTarihi = bugun.AddDays(-1) }, malzeme);

        var uyarilar = gozlemci.Uyarilar;
        Assert.Contains(uyarilar, u => u.PartiId == 10);
        Assert.DoesNotContain(uyarilar, u => u.PartiId == 11);
        Assert.Contains(uyarilar, u => u.PartiId == 12 && u.Mesaj.Contains("SKT DOLDU"));
    }

    [Fact]
    public void StokGirisYap_StokYeterliHaleGelince_KritikUyariKalkmali()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8692005", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 100 });
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 40, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddMonths(6), RafKodu = "A-01" });
        _db.SaveChanges();

        var ilkDashboard = _sorgu.DashboardGetir();
        Assert.Contains(ilkDashboard.KritikUyarilar, u => u.Seviye == "KRİTİK");

        _facade.StokGirisYap(new StokPartisi
        {
            DepoId = 1,
            MalzemeId = 1,
            Miktar = 80,
            RafKodu = "A-02",
            SonKullanmaTarihi = DateTime.Today.AddMonths(6)
        });

        var ikinciDashboard = _sorgu.DashboardGetir();
        Assert.DoesNotContain(ikinciDashboard.KritikUyarilar, u => u.Seviye == "KRİTİK");
        Assert.Equal("0 Kalem", ikinciDashboard.Kpis.Single(k => k.Id == "kritik-urun").Deger);
    }

    [Fact]
    public void KritikUyariGozlemcisi_Seviye_MesajdakiSktKelimesindenEtkilenmemeli()
    {
        var malzeme = new Malzeme { Id = 1, MalzemeAdi = "SKT Test Ürünü", KritikEsik = 50 };
        var parti = new StokPartisi { Id = 99, MalzemeId = 1, Miktar = 10, RafKodu = "T-01" };

        _gozlemci.UyarilariTemizle();
        _stokIzleyici.KritikStokKontrolEt(parti, malzeme, 10, "Ankara Depo");

        var uyari = Assert.Single(_gozlemci.Uyarilar);
        Assert.Equal("KRİTİK", uyari.Seviye);
    }

    [Fact]
    public void KritikUyariGozlemcisi_EsZamanliGuncelleme_HataVermemeli()
    {
        var gozlemci = new KritikUyariGozlemcisi();
        var parti = new StokPartisi { Id = 50, MalzemeId = 1, Miktar = 5, RafKodu = "P-01" };

        Parallel.For(0, 1200, i =>
        {
            gozlemci.Guncelle("[KRİTİK] Eşzamanlı test mesajı", parti);
            _ = gozlemci.Uyarilar.Count;
            if (i % 50 == 0)
                gozlemci.Guncelle($"[SKT < 2 GÜN] Farklı mesaj {i % 5}", parti);
        });

        var sonUyarilar = gozlemci.Uyarilar;
        Assert.Equal(
            sonUyarilar.Count,
            sonUyarilar.Select(u => (u.PartiId, u.Mesaj)).Distinct().Count());
    }
}
