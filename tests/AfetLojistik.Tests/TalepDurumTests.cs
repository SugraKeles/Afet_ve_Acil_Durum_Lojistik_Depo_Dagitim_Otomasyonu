using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class TalepDurumTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly SevkiyatOperasyonFacade _facade;

    public TalepDurumTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AfetLojistikDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AfetLojistikDbContext(options);
        _db.Database.EnsureCreated();

        _facade = new SevkiyatOperasyonFacade(
            _db,
            new SevkiyatPaketiBuilder(),
            new StokIzleyici(),
            new KritikUyariGozlemcisi());
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Fact]
    public void TalepDurumGuncelle_SevkiyatiOlanTalep_InvalidOperationExceptionFirlatmali()
    {
        var malzeme = new Malzeme { Id = 1, Barkod = "8690010", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 10 };
        var talep = new YardimTalebi
        {
            Id = 20,
            TalepEdenBolge = "Hatay",
            MalzemeId = 1,
            IstenenMiktar = 50,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            OnayDurumu = OnayDurumu.Onaylandi,
            OnaylayanRol = KullaniciRolu.SahaSorumlusu,
            TalepTarihi = DateTime.Today
        };
        var sevkiyat = new Sevkiyat
        {
            Id = 3001,
            TalepId = 20,
            AracPlaka = "06 AFD 200",
            AracTipi = "Tır",
            Durum = SevkiyatDurumu.Hazirlaniyor,
            OlusturmaTarihi = DateTime.Today
        };

        _db.Malzemeler.Add(malzeme);
        _db.YardimTalepleri.Add(talep);
        _db.Sevkiyatlar.Add(sevkiyat);
        _db.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _facade.TalepDurumGuncelle(20, OnayDurumu.Reddedildi, KullaniciRolu.AfetKoordinatoru, "test.koordinator"));

        Assert.Contains("TLP-20", ex.Message);
        Assert.Equal(OnayDurumu.Onaylandi, _db.YardimTalepleri.Single(t => t.Id == 20).OnayDurumu);
    }

    [Fact]
    public void TalepDurumGuncelle_ReddedilmisTalepTekrarOnaylanamamali()
    {
        var malzeme = new Malzeme { Id = 1, Barkod = "8690011", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 };
        var talep = new YardimTalebi
        {
            Id = 21,
            TalepEdenBolge = "Adıyaman",
            MalzemeId = 1,
            IstenenMiktar = 30,
            AciliyetSeviyesi = AciliyetSeviyesi.Normal,
            OnayDurumu = OnayDurumu.Reddedildi,
            TalepTarihi = DateTime.Today
        };

        _db.Malzemeler.Add(malzeme);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _facade.TalepDurumGuncelle(21, OnayDurumu.Onaylandi, KullaniciRolu.AfetKoordinatoru, "test.koordinator"));

        Assert.Contains("Reddedilmiş", ex.Message);
        Assert.Equal(OnayDurumu.Reddedildi, _db.YardimTalepleri.Single(t => t.Id == 21).OnayDurumu);
    }

    [Fact]
    public void TalepDurumGuncelle_BekleyenTalepReddedilebilmeli()
    {
        var malzeme = new Malzeme { Id = 1, Barkod = "8690012", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 };
        var talep = new YardimTalebi
        {
            Id = 22,
            TalepEdenBolge = "Malatya",
            MalzemeId = 1,
            IstenenMiktar = 25,
            AciliyetSeviyesi = AciliyetSeviyesi.Normal,
            OnayDurumu = OnayDurumu.Bekliyor,
            TalepTarihi = DateTime.Today
        };

        _db.Malzemeler.Add(malzeme);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var sonuc = _facade.TalepDurumGuncelle(22, OnayDurumu.Reddedildi, KullaniciRolu.AfetKoordinatoru, "test.koordinator");

        Assert.Equal("Reddedildi", sonuc.OnayDurumu);
        Assert.Equal(OnayDurumu.Reddedildi, _db.YardimTalepleri.Single(t => t.Id == 22).OnayDurumu);
    }
}
