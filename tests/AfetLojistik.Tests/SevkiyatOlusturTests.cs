using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class SevkiyatOlusturTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly SevkiyatOperasyonFacade _facade;

    public SevkiyatOlusturTests()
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

    [Theory]
    [InlineData(OnayDurumu.Bekliyor)]
    [InlineData(OnayDurumu.Reddedildi)]
    public void SevkiyatOlustur_OnaysizTalep_InvalidOperationExceptionFirlatmali(OnayDurumu onayDurumu)
    {
        var depo = new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 };
        var malzeme = new Malzeme { Id = 1, Barkod = "8690001", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 20 };
        var parti = new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 100, GirisTarihi = DateTime.Today, RafKodu = "A-01" };
        var talep = new YardimTalebi
        {
            Id = 10,
            TalepEdenBolge = "Hatay",
            MalzemeId = 1,
            IstenenMiktar = 20,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            OnayDurumu = onayDurumu,
            TalepTarihi = DateTime.Today
        };

        _db.Depolar.Add(depo);
        _db.Malzemeler.Add(malzeme);
        _db.StokPartileri.Add(parti);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _facade.SevkiyatOlustur(10, 1, "06 AFD 100", "Tır", 85, false));

        Assert.Contains($"TLP-10", ex.Message);
        Assert.Equal(100, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
        Assert.Empty(_db.Sevkiyatlar);
    }

    [Fact]
    public void SevkiyatOlustur_OnayliTalepVeYeterliStok_PaketDonmeliVeStokDusmeli()
    {
        var depo = new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 50 };
        var malzeme = new Malzeme { Id = 1, Barkod = "8690002", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 20 };
        var parti = new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 100, GirisTarihi = DateTime.Today, RafKodu = "B-02" };
        var talep = new YardimTalebi
        {
            Id = 11,
            TalepEdenBolge = "Adıyaman",
            MalzemeId = 1,
            IstenenMiktar = 35,
            AciliyetSeviyesi = AciliyetSeviyesi.Normal,
            OnayDurumu = OnayDurumu.Onaylandi,
            OnaylayanRol = KullaniciRolu.SahaSorumlusu,
            TalepTarihi = DateTime.Today
        };

        _db.Depolar.Add(depo);
        _db.Malzemeler.Add(malzeme);
        _db.StokPartileri.Add(parti);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var paket = _facade.SevkiyatOlustur(11, 1, "06 AFD 101", "Tır", 85, false);

        Assert.NotNull(paket);
        Assert.Equal(SevkiyatDurumu.Hazirlaniyor, paket.Sevkiyat.Durum);
        Assert.Equal(65, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
        Assert.Equal(1, _db.Sevkiyatlar.Count());
    }

    [Fact]
    public void SevkiyatOlustur_AyniTalepIkinciKez_InvalidOperationExceptionFirlatmali()
    {
        var depo = new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 };
        var malzeme = new Malzeme { Id = 1, Barkod = "8690003", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 };
        var parti = new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 100, GirisTarihi = DateTime.Today, RafKodu = "C-01" };
        var talep = new YardimTalebi
        {
            Id = 12,
            TalepEdenBolge = "Kahramanmaraş",
            MalzemeId = 1,
            IstenenMiktar = 20,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            OnayDurumu = OnayDurumu.Onaylandi,
            OnaylayanRol = KullaniciRolu.SahaSorumlusu,
            TalepTarihi = DateTime.Today
        };

        _db.Depolar.Add(depo);
        _db.Malzemeler.Add(malzeme);
        _db.StokPartileri.Add(parti);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        _facade.SevkiyatOlustur(12, 1, "06 AFD 102", "Tır", 85, false);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _facade.SevkiyatOlustur(12, 1, "06 AFD 103", "Tır", 85, false));

        Assert.Contains("TLP-12", ex.Message);
        Assert.Equal(1, _db.Sevkiyatlar.Count());
        Assert.Equal(80, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
    }

    [Fact]
    public void SevkiyatOlustur_CikisDeposundaStokYoksaBaskaDepoyaDokunmamali()
    {
        var depo1 = new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 };
        var depo2 = new Depo { Id = 2, DepoAdi = "Adana Depo", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 200 };
        var malzeme = new Malzeme { Id = 1, Barkod = "8690004", MalzemeAdi = "Gıda Kolisi", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.2, KritikEsik = 10 };
        var depo2Parti = new StokPartisi { Id = 2, DepoId = 2, MalzemeId = 1, Miktar = 80, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(30), RafKodu = "D-02" };
        var talep = new YardimTalebi
        {
            Id = 13,
            TalepEdenBolge = "Malatya",
            MalzemeId = 1,
            IstenenMiktar = 30,
            AciliyetSeviyesi = AciliyetSeviyesi.Kritik,
            OnayDurumu = OnayDurumu.Onaylandi,
            OnaylayanRol = KullaniciRolu.SahaSorumlusu,
            TalepTarihi = DateTime.Today
        };

        _db.Depolar.AddRange(depo1, depo2);
        _db.Malzemeler.Add(malzeme);
        _db.StokPartileri.Add(depo2Parti);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _facade.SevkiyatOlustur(13, 1, "06 AFD 104", "Kamyon", 85, false));

        Assert.Contains("Ankara Depo", ex.Message);
        Assert.Equal(80, _db.StokPartileri.Single(p => p.Id == 2).Miktar);
        Assert.Equal(100, _db.Depolar.Single(d => d.Id == 1).MevcutDolulukM3);
        Assert.Equal(200, _db.Depolar.Single(d => d.Id == 2).MevcutDolulukM3);
        Assert.Empty(_db.Sevkiyatlar);
    }

    [Fact]
    public void SevkiyatOlustur_StokSadeceSecilenDepodanDusmeli()
    {
        var depo1 = new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 };
        var depo2 = new Depo { Id = 2, DepoAdi = "Adana Depo", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 200 };
        var malzeme = new Malzeme { Id = 1, Barkod = "8690005", MalzemeAdi = "Bebek Maması", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.25, KritikEsik = 10 };
        // Depo 2'de SKT daha yakın olsa bile Depo 1 seçildiği için yalnızca Depo 1'den düşülmelidir.
        var depo1Parti = new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 60, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(40), RafKodu = "A-10" };
        var depo2Parti = new StokPartisi { Id = 2, DepoId = 2, MalzemeId = 1, Miktar = 90, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddDays(3), RafKodu = "B-10" };
        var talep = new YardimTalebi
        {
            Id = 14,
            TalepEdenBolge = "Gaziantep",
            MalzemeId = 1,
            IstenenMiktar = 40,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            OnayDurumu = OnayDurumu.Onaylandi,
            OnaylayanRol = KullaniciRolu.SahaSorumlusu,
            TalepTarihi = DateTime.Today
        };

        _db.Depolar.AddRange(depo1, depo2);
        _db.Malzemeler.Add(malzeme);
        _db.StokPartileri.AddRange(depo1Parti, depo2Parti);
        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var paket = _facade.SevkiyatOlustur(14, 1, "06 AFD 105", "Tır", 85, false);

        Assert.NotNull(paket);
        Assert.Equal(20, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
        Assert.Equal(90, _db.StokPartileri.Single(p => p.Id == 2).Miktar);
        Assert.Equal(90, _db.Depolar.Single(d => d.Id == 1).MevcutDolulukM3); // 100 - (40 * 0.25) = 90
        Assert.Equal(200, _db.Depolar.Single(d => d.Id == 2).MevcutDolulukM3);
    }
}
