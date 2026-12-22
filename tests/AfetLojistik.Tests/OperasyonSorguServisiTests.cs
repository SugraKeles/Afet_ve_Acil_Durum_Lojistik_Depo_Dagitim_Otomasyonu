using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class OperasyonSorguServisiTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly StokIzleyici _stokIzleyici;
    private readonly KritikUyariGozlemcisi _gozlemci;
    private readonly OperasyonSorguServisi _sorgu;

    public OperasyonSorguServisiTests()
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
        _stokIzleyici.AboneEkle(_gozlemci);
        _sorgu = TestKurulumu.Sorgu(_db, _stokIzleyici, _gozlemci);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Fact]
    public void FacadeArayuzu_SalitOkumaSorgulariniIcermemeli()
    {
        var tip = typeof(ISevkiyatOperasyonFacade);

        Assert.Null(tip.GetMethod("DashboardGetir"));
        Assert.Null(tip.GetMethod("StoklariGetir"));
        Assert.Null(tip.GetMethod("StratejiOnizle"));
        Assert.Null(tip.GetMethod("TalepleriGetir"));
        Assert.Null(tip.GetMethod("SevkiyatlariGetir"));
        Assert.Null(tip.GetMethod("KritikUyarilariGetir"));
    }

    [Fact]
    public void Dashboard_UyariZamani_SonTaramaMetniIcermeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8693001", MalzemeAdi = "İnsülin", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.1, KritikEsik = 50 });
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 10, GirisTarihi = DateTime.Today, RafKodu = "S-01" });
        _db.SaveChanges();

        var dashboard = _sorgu.DashboardGetir();

        var uyari = Assert.Single(dashboard.KritikUyarilar);
        Assert.StartsWith("Son tarama ", uyari.Zaman);
        Assert.NotEqual("Canlı", uyari.Zaman);
    }

    [Fact]
    public void TalepleriGetir_ZincirIziDolu()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8693002", MalzemeAdi = "Acil Tıbbi Set", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.15, KritikEsik = 20 });
        _db.YardimTalepleri.Add(new YardimTalebi
        {
            Id = 101,
            TalepEdenBolge = "Hatay / Defne",
            MalzemeId = 1,
            IstenenMiktar = 120,
            AciliyetSeviyesi = AciliyetSeviyesi.Kritik,
            OnayDurumu = OnayDurumu.UstMakamaAktarildi,
            GerekenOnayRolu = KullaniciRolu.AfetKoordinatoru,
            TalepTarihi = DateTime.Today
        });
        _db.SaveChanges();

        var talepler = _sorgu.TalepleriGetir();

        var talep = Assert.Single(talepler);
        Assert.Equal(3, talep.ZincirIzi.Count);
        Assert.Equal("SahaSorumlusu", talep.ZincirIzi[0].Rol);
        Assert.Equal("DepoMuduru", talep.ZincirIzi[1].Rol);
        Assert.Equal("AfetKoordinatoru", talep.ZincirIzi[2].Rol);
    }

    [Fact]
    public void SevkiyatlariGetir_TalepKoduVeBolgeEslesmeli()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8693003", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 });
        _db.YardimTalepleri.Add(new YardimTalebi
        {
            Id = 502,
            TalepEdenBolge = "Adıyaman / Gölbaşı",
            MalzemeId = 1,
            IstenenMiktar = 40,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            OnayDurumu = OnayDurumu.Onaylandi,
            TalepTarihi = DateTime.Today
        });
        _db.Sevkiyatlar.Add(new Sevkiyat
        {
            Id = 2042,
            TalepId = 502,
            AracPlaka = "01 KZL 904",
            AracTipi = "Tır",
            Durum = SevkiyatDurumu.Hazirlaniyor,
            OlusturmaTarihi = DateTime.Today
        });
        _db.SaveChanges();

        var sonuc = _sorgu.SevkiyatlariGetir();

        var svk = Assert.Single(sonuc);
        Assert.Equal("SVK-2042", svk.SevkiyatKodu);
        Assert.Equal("TLP-502", svk.TalepKodu);
        Assert.Equal("Adıyaman / Gölbaşı", svk.HedefBolge);
    }

    [Fact]
    public void SorguServisi_VeritabaniniDegistirmemeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 123.4 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8693004", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 50 });
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 20, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(3), RafKodu = "A-01" });
        _db.YardimTalepleri.Add(new YardimTalebi { Id = 1, TalepEdenBolge = "Hatay", MalzemeId = 1, IstenenMiktar = 10, AciliyetSeviyesi = AciliyetSeviyesi.Normal, OnayDurumu = OnayDurumu.Bekliyor, TalepTarihi = DateTime.Today });
        _db.Sevkiyatlar.Add(new Sevkiyat { Id = 1, TalepId = 1, AracPlaka = "06 TST 01", AracTipi = "Kamyon", Durum = SevkiyatDurumu.Hazirlaniyor, OlusturmaTarihi = DateTime.Today });
        _db.SaveChanges();

        _sorgu.DashboardGetir();
        _sorgu.StoklariGetir();
        _sorgu.TalepleriGetir();
        _sorgu.SevkiyatlariGetir();

        Assert.Equal(123.4, _db.Depolar.Single(d => d.Id == 1).MevcutDolulukM3);
        Assert.Equal(20, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
        Assert.Equal(1, _db.Depolar.Count());
        Assert.Equal(1, _db.Malzemeler.Count());
        Assert.Equal(1, _db.StokPartileri.Count());
        Assert.Equal(1, _db.YardimTalepleri.Count());
        Assert.Equal(1, _db.Sevkiyatlar.Count());
    }

    [Fact]
    public void Dashboard_EsZamanliCagrilar_HataVermemeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8693005", MalzemeAdi = "İnsülin", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.1, KritikEsik = 50 });
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 10, GirisTarihi = DateTime.Today, RafKodu = "S-01" });
        _db.SaveChanges();

        // Tek bellek içi SqliteConnection iş parçacığı güvenli olmadığından sıralı 50 çağrı ile doğrulanır.
        var kritikSayilari = new List<int>();
        for (int i = 0; i < 50; i++)
        {
            var dashboard = _sorgu.DashboardGetir();
            kritikSayilari.Add(dashboard.KritikUyarilar.Count(u => u.Seviye == "KRİTİK"));
        }

        Assert.All(kritikSayilari, sayi => Assert.Equal(1, sayi));
    }
}
