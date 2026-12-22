using AfetLojistik.BLL;
using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AfetLojistik.Tests;

/// <summary>
/// Mimari kuralları ve desen bağlantılarını doğrulayan testler.
/// </summary>
public class MimariTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;

    public MimariTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AfetLojistikDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AfetLojistikDbContext(options);
        _db.Database.EnsureCreated();
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 100, MevcutDolulukM3 = 10 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8690001", MalzemeAdi = "Konserve", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 20 });
        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Fact]
    public void DiKayitlari_FacadeSorguVeGozlemciAboneligi_Cozulebilmeli()
    {
        var servisler = new ServiceCollection();
        servisler.AddAfetLojistikServices("DataSource=:memory:");
        using var saglayici = servisler.BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var kapsam = saglayici.CreateScope();

        Assert.NotNull(kapsam.ServiceProvider.GetRequiredService<ISevkiyatOperasyonFacade>());
        Assert.NotNull(kapsam.ServiceProvider.GetRequiredService<IOperasyonSorguServisi>());
        Assert.Equal(2, saglayici.GetServices<IStokGozlemci>().Count());

        var izleyici = saglayici.GetRequiredService<StokIzleyici>();
        izleyici.Bildir("[KRİTİK] abonelik denemesi", new StokPartisi { Id = 1, MalzemeId = 1, Miktar = 1 });

        Assert.Single(saglayici.GetRequiredService<KritikUyariGozlemcisi>().Uyarilar);
    }

    [Fact]
    public void Observer_TumAbonelerAyniBildirimiAlmali_AboneCikanAlmamali()
    {
        var izleyici = new StokIzleyici();
        var birinci = new SayanGozlemci();
        var ikinci = new SayanGozlemci();
        izleyici.AboneEkle(birinci);
        izleyici.AboneEkle(ikinci);
        var parti = new StokPartisi { Id = 1, MalzemeId = 1, Miktar = 1 };

        izleyici.Bildir("ilk", parti);
        izleyici.AboneCikar(ikinci);
        izleyici.Bildir("ikinci", parti);

        Assert.Equal(2, birinci.Sayi);
        Assert.Equal(1, ikinci.Sayi);
    }

    [Fact]
    public void SevkiyatOlustur_SuresiGecmisPartiyiSevkEtmemeli()
    {
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 50, GirisTarihi = DateTime.Today.AddDays(-60), SonKullanmaTarihi = DateTime.Today.AddDays(-1), RafKodu = "A-01" });
        _db.StokPartileri.Add(new StokPartisi { Id = 2, DepoId = 1, MalzemeId = 1, Miktar = 50, GirisTarihi = DateTime.Today.AddDays(-10), SonKullanmaTarihi = DateTime.Today.AddDays(30), RafKodu = "A-02" });
        _db.YardimTalepleri.Add(new YardimTalebi { Id = 1, TalepEdenBolge = "Hatay", MalzemeId = 1, IstenenMiktar = 20, OnayDurumu = OnayDurumu.Onaylandi, TalepTarihi = DateTime.Today });
        _db.SaveChanges();
        var facade = TestKurulumu.Facade(_db, new StokIzleyici());

        var paket = facade.SevkiyatOlustur(1, 1, "06 AB 123", "Kamyon", 30, false);

        Assert.Equal(2, Assert.Single(paket.Kalemler).StokPartisiId);
        Assert.Equal(50, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
        Assert.Equal(30, _db.StokPartileri.Single(p => p.Id == 2).Miktar);
    }

    [Fact]
    public void SevkiyatOlustur_AracKapasitesiSifirsaReddetmeli_StokDegismemeli()
    {
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 50, GirisTarihi = DateTime.Today, RafKodu = "A-01" });
        _db.YardimTalepleri.Add(new YardimTalebi { Id = 1, TalepEdenBolge = "Hatay", MalzemeId = 1, IstenenMiktar = 20, OnayDurumu = OnayDurumu.Onaylandi, TalepTarihi = DateTime.Today });
        _db.SaveChanges();
        var facade = TestKurulumu.Facade(_db, new StokIzleyici());

        Assert.Throws<InvalidOperationException>(() => facade.SevkiyatOlustur(1, 1, "06 AB 123", "Kamyon", 0, false));

        Assert.Equal(50, _db.StokPartileri.Single().Miktar);
        Assert.Empty(_db.Sevkiyatlar);
    }

    [Fact]
    public void Builder_ReddedilenPakettenSonraTemizBaslamali()
    {
        var builder = new SevkiyatPaketiBuilder();
        var parti = new StokPartisi { Id = 1, MalzemeId = 1, Miktar = 50 };
        builder.SetArac("06 AB 123", "Kamyonet", 1).AddMalzeme(parti, 50, 0.1);
        Assert.Throws<InvalidOperationException>(() => builder.Build());

        var paket = builder.SetArac("06 AB 123", "Kamyon", 30).AddMalzeme(parti, 10, 0.1).Build();

        Assert.Equal(10, Assert.Single(paket.Kalemler).Miktar);
    }

    [Fact]
    public void YeniStokPartisiEkle_KapasiteAsilirsaYeniMalzemeTanimiKalmamali()
    {
        var facade = TestKurulumu.Facade(_db, new StokIzleyici());
        var istek = new StokGirisIstekDto("8699999", "Jeneratör", MalzemeKategorisi.Barinma, 1, 1000, 1.0, 5, "B-01", null);

        Assert.Throws<InvalidOperationException>(() => facade.YeniStokPartisiEkle(istek));

        Assert.False(_db.Malzemeler.AsNoTracking().Any(m => m.Barkod == "8699999"));
    }

    [Theory]
    [InlineData(KullaniciRolu.Operator, SevkiyatDurumu.Yolda, true)]
    [InlineData(KullaniciRolu.SahaSorumlusu, SevkiyatDurumu.Yolda, false)]
    [InlineData(KullaniciRolu.SahaSorumlusu, SevkiyatDurumu.TeslimEdildi, true)]
    [InlineData(KullaniciRolu.DepoMuduru, SevkiyatDurumu.TeslimEdildi, false)]
    public void SevkiyatYetkisi_RolVeHedefDurumaGoreKararVermeli(KullaniciRolu rol, SevkiyatDurumu hedef, bool beklenen)
    {
        Assert.Equal(beklenen, SevkiyatYetkisi.DurumDegistirebilir(rol, hedef));
    }

    [Fact]
    public void AdapterSecici_BilinmeyenBicimiReddetmeli()
    {
        Assert.Throws<InvalidOperationException>(() => VeriAktarimAdapterSecici.AdapterGetir("XML"));
    }

    private sealed class SayanGozlemci : IStokGozlemci
    {
        public int Sayi { get; private set; }

        public void Guncelle(string uyariMesaji, StokPartisi parti) => Sayi++;
    }
}
