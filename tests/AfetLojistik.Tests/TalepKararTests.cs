using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Exceptions;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class TalepKararTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly SevkiyatOperasyonFacade _facade;

    public TalepKararTests()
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
    public void TalepOlustur_KucukTalep_BekliyorVeSahaYetkiliOlmali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691001", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        var sonuc = _facade.TalepOlustur(new TalepOlusturIstekDto("Osmaniye", 1, 35, AciliyetSeviyesi.Normal));

        Assert.Equal("Bekliyor", sonuc.OnayDurumu);
        Assert.Equal("SahaSorumlusu", sonuc.GerekenOnayRolu);
        Assert.Equal("-", sonuc.OnaylayanRol);
    }

    [Fact]
    public void TalepOlustur_OrtaTalep_UstMakamaAktarildiVeMudurYetkiliOlmali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691002", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 });
        _db.SaveChanges();

        var sonuc = _facade.TalepOlustur(new TalepOlusturIstekDto("Gaziantep", 1, 140, AciliyetSeviyesi.Yuksek));

        Assert.Equal("UstMakamaAktarildi", sonuc.OnayDurumu);
        Assert.Equal("DepoMuduru", sonuc.GerekenOnayRolu);
        Assert.Equal("-", sonuc.OnaylayanRol);
    }

    [Fact]
    public void TalepOlustur_KritikTibbiTalep_KoordinatorYetkiliOlmali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691003", MalzemeAdi = "İnsülin", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.1, KritikEsik = 10 });
        _db.SaveChanges();

        var sonuc = _facade.TalepOlustur(new TalepOlusturIstekDto("Hatay", 1, 20, AciliyetSeviyesi.Kritik));

        Assert.Equal("UstMakamaAktarildi", sonuc.OnayDurumu);
        Assert.Equal("AfetKoordinatoru", sonuc.GerekenOnayRolu);
        Assert.Equal("-", sonuc.OnaylayanRol);
    }

    [Fact]
    public void TalepDurumGuncelle_YetkiliRolOnaylayabilmeli()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691004", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Adıyaman", 1, 120, AciliyetSeviyesi.Yuksek));

        var guncel = _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.DepoMuduru, "mudur.elif");

        Assert.Equal("Onaylandi", guncel.OnayDurumu);
        Assert.Equal("DepoMuduru", guncel.OnaylayanRol);
        Assert.Equal("mudur.elif", guncel.OnaylayanKullanici);
        Assert.NotNull(guncel.KararTarihi);
    }

    [Fact]
    public void TalepDurumGuncelle_UstRolAltTalebiOnaylayabilmeli()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691005", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Malatya", 1, 30, AciliyetSeviyesi.Normal));

        var guncel = _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.AfetKoordinatoru, "koordinator.ahmet");

        Assert.Equal("Onaylandi", guncel.OnayDurumu);
        Assert.Equal("AfetKoordinatoru", guncel.OnaylayanRol);
        Assert.Equal("koordinator.ahmet", guncel.OnaylayanKullanici);
    }

    [Fact]
    public void TalepDurumGuncelle_YetersizRolYetkiYetersizExceptionFirlatmali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691006", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 0.5, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Gaziantep", 1, 150, AciliyetSeviyesi.Yuksek));

        Assert.Throws<YetkiYetersizException>(() =>
            _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.SahaSorumlusu, "saha.mehmet"));

        var kayit = _db.YardimTalepleri.Single(t => t.Id == olusan.Id);
        Assert.Equal(OnayDurumu.UstMakamaAktarildi, kayit.OnayDurumu);
        Assert.Null(kayit.OnaylayanRol);
    }

    [Fact]
    public void TalepDurumGuncelle_OperatorKararVeremez()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691007", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Osmaniye", 1, 20, AciliyetSeviyesi.Normal));

        Assert.Throws<YetkiYetersizException>(() =>
            _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.Operator, "operator.zeynep"));
    }

    [Fact]
    public void TalepDurumGuncelle_OnayliTalepTekrarOnaylanamamali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691008", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Malatya", 1, 25, AciliyetSeviyesi.Normal));
        _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.SahaSorumlusu, "saha.mehmet");

        Assert.Throws<InvalidOperationException>(() =>
            _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.AfetKoordinatoru, "koordinator.ahmet"));
    }

    [Fact]
    public void TalepDurumGuncelle_GecersizKararInvalidOperationExceptionFirlatmali()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691009", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Malatya", 1, 25, AciliyetSeviyesi.Normal));

        Assert.Throws<InvalidOperationException>(() =>
            _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Bekliyor, KullaniciRolu.SahaSorumlusu, "saha.mehmet"));
    }

    [Fact]
    public void TalepAkisi_OnayliTalepIcinSevkiyatOlusturulabilmeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8691010", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.1, KritikEsik = 10 });
        _db.StokPartileri.Add(new StokPartisi { Id = 1, DepoId = 1, MalzemeId = 1, Miktar = 200, GirisTarihi = DateTime.Today, SonKullanmaTarihi = DateTime.Today.AddMonths(6), RafKodu = "A-01" });
        _db.SaveChanges();

        var olusan = _facade.TalepOlustur(new TalepOlusturIstekDto("Hatay", 1, 40, AciliyetSeviyesi.Normal));
        _facade.TalepDurumGuncelle(olusan.Id, OnayDurumu.Onaylandi, KullaniciRolu.SahaSorumlusu, "saha.mehmet");

        var paket = _facade.SevkiyatOlustur(olusan.Id, 1, "06 AFD 301", "Tır", 85, false);

        Assert.NotNull(paket);
        Assert.Equal(SevkiyatDurumu.Hazirlaniyor, paket.Sevkiyat.Durum);
        Assert.Equal(160, _db.StokPartileri.Single(p => p.Id == 1).Miktar);
    }

    [Fact]
    public void HariciVeriIceAktar_TalepVerisi_BekleyenOlarakKaydedilmeli()
    {
        _db.Malzemeler.Add(new Malzeme { Id = 2, Barkod = "8691011", MalzemeAdi = "İnsülin", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.1, KritikEsik = 10 });
        _db.SaveChanges();

        var sonuc = _facade.HariciVeriIceAktar(new VeriAktarimIstekDto("CSV", "YardimTalepleri", "Hatay,2,60,Kritik"));

        Assert.Equal(1, sonuc.AktarilanKayitSayisi);
        var talep = Assert.Single(_db.YardimTalepleri.ToList());
        Assert.NotEqual(OnayDurumu.Onaylandi, talep.OnayDurumu);
        Assert.Equal(OnayDurumu.UstMakamaAktarildi, talep.OnayDurumu);
        Assert.Equal(KullaniciRolu.AfetKoordinatoru, talep.GerekenOnayRolu);
        Assert.Null(talep.OnaylayanRol);
    }
}
