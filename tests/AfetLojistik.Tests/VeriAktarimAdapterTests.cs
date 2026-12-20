using System.Text.Json;
using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class VeriAktarimAdapterTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AfetLojistikDbContext _db;
    private readonly SevkiyatOperasyonFacade _facade;

    public VeriAktarimAdapterTests()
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

    private sealed class SahteReferansCozumleyici : IVeriReferansCozumleyici
    {
        private readonly Dictionary<string, int> _barkodlar = new()
        {
            ["8690005566003"] = 3,
            ["8690004455006"] = 6
        };

        private readonly Dictionary<string, int> _depolar = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Adana"] = 2,
            ["Ankara"] = 1
        };

        public int? MalzemeIdBulBarkod(string barkod) =>
            _barkodlar.TryGetValue(barkod.Trim(), out int id) ? id : null;

        public int? DepoIdBul(string depoAdiVeyaSehir) =>
            _depolar.TryGetValue(depoAdiVeyaSehir.Trim(), out int id) ? id : null;

        public bool MalzemeVarMi(int id) => id is >= 1 and <= 6;

        public bool DepoVarMi(int id) => id is >= 1 and <= 3;
    }

    [Fact]
    public void Kizilay_Stok_BaslikSiradanBagimsizVeBarkodlaEslesmeli()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Barkod;Adet;Depo;SKT;Raf
            8690005566003;75;Adana;2027-05-10;KZL-21
            """;

        var sonuc = adapter.StokPartileriniDonustur(csv, cozumleyici);

        Assert.Empty(sonuc.Hatalar);
        var kayit = Assert.Single(sonuc.Kayitlar);
        Assert.Equal(2, kayit.Veri.DepoId);
        Assert.Equal(3, kayit.Veri.MalzemeId);
        Assert.Equal(75, kayit.Veri.Miktar);
        Assert.Equal("KZL-21", kayit.Veri.RafKodu);
        Assert.Equal(new DateTime(2027, 5, 10), kayit.Veri.SonKullanmaTarihi);
    }

    [Fact]
    public void Kizilay_Stok_TurkceTarihBicimiOkunmali()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Depo;Barkod;Adet;Raf;SKT
            Adana;8690005566003;60;KZL-03;22.12.2026
            """;

        var sonuc = adapter.StokPartileriniDonustur(csv, cozumleyici);

        Assert.Empty(sonuc.Hatalar);
        var parti = Assert.Single(sonuc.Kayitlar).Veri;
        Assert.Equal(new DateTime(2026, 12, 22), parti.SonKullanmaTarihi);
    }

    [Fact]
    public void Kizilay_Stok_BilinmeyenBarkodSatiriRaporlanmali_DigerleriAktarilmali()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Depo;Barkod;Adet;Raf;SKT
            Adana;8690005566003;60;KZL-03;22.12.2026
            Ankara;0000000000000;25;KZL-09;01.03.2027
            Ankara;8690004455006;100;KZL-07;
            """;

        var sonuc = adapter.StokPartileriniDonustur(csv, cozumleyici);

        Assert.Equal(2, sonuc.Kayitlar.Count);
        var hata = Assert.Single(sonuc.Hatalar);
        Assert.Equal(3, hata.SatirNo);
        Assert.Contains("Barkod bulunamadı", hata.Neden);
    }

    [Fact]
    public void Kizilay_Stok_GecersizAdetVeTarihSatirlariRaporlanmali()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Depo;Barkod;Adet;Raf;SKT
            Adana;8690005566003;abc;KZL-01;
            Adana;8690005566003;-5;KZL-02;
            Adana;8690005566003;0;KZL-03;
            Adana;8690005566003;20;KZL-04;31.31.2026
            """;

        var sonuc = adapter.StokPartileriniDonustur(csv, cozumleyici);

        Assert.Empty(sonuc.Kayitlar);
        Assert.Equal(4, sonuc.Hatalar.Count);
        Assert.Equal(new[] { 2, 3, 4, 5 }, sonuc.Hatalar.Select(h => h.SatirNo).ToArray());
        Assert.Contains("SKT biçimi geçersiz", sonuc.Hatalar[3].Neden);
    }

    [Fact]
    public void Kizilay_Stok_ZorunluKolonEksikseTumDosyaHataVermeli()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Depo;Adet;Raf
            Adana;60;KZL-03
            """;

        var ex = Assert.Throws<InvalidOperationException>(() =>
            adapter.StokPartileriniDonustur(csv, cozumleyici));

        Assert.Contains("Barkod", ex.Message);
    }

    [Fact]
    public void Kizilay_Talep_OncelikEslemesi()
    {
        var adapter = new KizilayCsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            Bolge;Barkod;Adet;Oncelik
            Hatay;8690005566003;10;Acil
            Adana;8690005566003;15;Rutin
            Malatya;8690004455006;20;Yüksek
            Osmaniye;8690004455006;25;Bilinmez
            """;

        var sonuc = adapter.TalepleriDonustur(csv, cozumleyici);

        Assert.Equal(3, sonuc.Kayitlar.Count);
        Assert.Equal(AciliyetSeviyesi.Kritik, sonuc.Kayitlar[0].Veri.AciliyetSeviyesi);
        Assert.Equal(AciliyetSeviyesi.Normal, sonuc.Kayitlar[1].Veri.AciliyetSeviyesi);
        Assert.Equal(AciliyetSeviyesi.Yuksek, sonuc.Kayitlar[2].Veri.AciliyetSeviyesi);
        var hata = Assert.Single(sonuc.Hatalar);
        Assert.Equal(5, hata.SatirNo);
    }

    [Fact]
    public void Afad_Json_BilinmeyenMalzemeReddedilmeli()
    {
        var adapter = new JsonVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string json = """
            [
              { "depoId": 1, "malzemeId": 99, "miktar": 40, "rafKodu": "AFD-01" }
            ]
            """;

        var sonuc = adapter.StokPartileriniDonustur(json, cozumleyici);

        Assert.Empty(sonuc.Kayitlar);
        var hata = Assert.Single(sonuc.Hatalar);
        Assert.Equal(1, hata.SatirNo);
        Assert.Contains("Malzeme #99", hata.Neden);
    }

    [Fact]
    public void Afad_Json_BozukJsonJsonExceptionFirlatmali()
    {
        var adapter = new JsonVeriAktarimAdapter();

        Assert.ThrowsAny<JsonException>(() => adapter.StokPartileriniDonustur("[{bozuk", null));
    }

    [Fact]
    public void Belediye_Csv_EksikMiktarVeGecersizDepoSessizAtlanmamali()
    {
        var adapter = new CsvVeriAktarimAdapter();
        var cozumleyici = new SahteReferansCozumleyici();
        const string csv = """
            DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
            1,5
            0,5,30,CSV-02,
            """;

        var sonuc = adapter.StokPartileriniDonustur(csv, cozumleyici);

        Assert.Empty(sonuc.Kayitlar);
        Assert.Equal(2, sonuc.Hatalar.Count);
        Assert.Equal(2, sonuc.Hatalar[0].SatirNo);
        Assert.Contains("Miktar", sonuc.Hatalar[0].Neden);
        Assert.Equal(3, sonuc.Hatalar[1].SatirNo);
        Assert.Contains("DepoId", sonuc.Hatalar[1].Neden);
    }

    [Fact]
    public void Secici_KaynakFormataGoreDogruAdapterDonmeli()
    {
        Assert.IsType<JsonVeriAktarimAdapter>(VeriAktarimAdapterSecici.AdapterGetir("AFAD (JSON)"));
        Assert.IsType<KizilayCsvVeriAktarimAdapter>(VeriAktarimAdapterSecici.AdapterGetir("Türk Kızılay (CSV)"));
        Assert.IsType<CsvVeriAktarimAdapter>(VeriAktarimAdapterSecici.AdapterGetir("Belediye Lojistik (CSV)"));
        Assert.IsType<CsvVeriAktarimAdapter>(VeriAktarimAdapterSecici.AdapterGetir("CSV"));
    }

    [Fact]
    public void EskiImzalar_YalnizGecerliKayitlariDonmeli()
    {
        var adapter = new CsvVeriAktarimAdapter();
        const string csv = """
            DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
            1,5
            1,5,45,CSV-05,
            0,5,10,CSV-06,
            """;

        var partiler = adapter.VeriIceAktar(csv);

        var parti = Assert.Single(partiler);
        Assert.Equal(45, parti.Miktar);
        Assert.Equal("CSV-05", parti.RafKodu);
    }

    [Fact]
    public void Facade_KizilayStok_KismiAktarim_SayilarVeVeritabaniDogruOlmali()
    {
        _db.Depolar.AddRange(
            new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 },
            new Depo { Id = 2, DepoAdi = "Adana Depo", Sehir = "Adana", ToplamKapasiteM3 = 3500, MevcutDolulukM3 = 200 });
        _db.Malzemeler.AddRange(
            new Malzeme { Id = 3, Barkod = "8690005566003", MalzemeAdi = "Su", Kategori = MalzemeKategorisi.Gida, BirimHacim = 0.08, KritikEsik = 50 },
            new Malzeme { Id = 6, Barkod = "8690004455006", MalzemeAdi = "Tıbbi Set", Kategori = MalzemeKategorisi.Tibbi, BirimHacim = 0.15, KritikEsik = 20 });
        _db.SaveChanges();

        const string csv = """
            Depo;Barkod;Adet;Raf;SKT
            Adana;8690005566003;60;KZL-03;22.12.2026
            Ankara;8690004455006;100;KZL-07;
            Ankara;0000000000000;25;KZL-09;01.03.2027
            """;

        var sonuc = _facade.HariciVeriIceAktar(new VeriAktarimIstekDto("Türk Kızılay (CSV)", "StokPartileri", csv));

        Assert.Equal(2, sonuc.AktarilanKayitSayisi);
        Assert.Equal(1, sonuc.ReddedilenSatirSayisi);
        var hata = Assert.Single(sonuc.Hatalar);
        Assert.Equal(4, hata.SatirNo);
        Assert.Equal(2, _db.StokPartileri.Count());
        Assert.Equal(204.8, _db.Depolar.Single(d => d.Id == 2).MevcutDolulukM3);
        Assert.Equal(115, _db.Depolar.Single(d => d.Id == 1).MevcutDolulukM3);
    }

    [Fact]
    public void Facade_KapasiteAsanSatirRaporlanmali_DigerleriAktarilmali()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Küçük Depo", Sehir = "Ankara", ToplamKapasiteM3 = 10, MevcutDolulukM3 = 0 });
        _db.Malzemeler.Add(new Malzeme { Id = 1, Barkod = "8690001", MalzemeAdi = "Çadır", Kategori = MalzemeKategorisi.Barinma, BirimHacim = 1.0, KritikEsik = 5 });
        _db.SaveChanges();

        const string csv = """
            DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
            1,1,6,C-01,
            1,1,8,C-02,
            1,1,3,C-03,
            """;

        var sonuc = _facade.HariciVeriIceAktar(new VeriAktarimIstekDto("Belediye Lojistik (CSV)", "StokPartileri", csv));

        Assert.Equal(2, sonuc.AktarilanKayitSayisi);
        Assert.Equal(1, sonuc.ReddedilenSatirSayisi);
        var hata = Assert.Single(sonuc.Hatalar);
        Assert.Equal(3, hata.SatirNo);
        Assert.Contains("kapasite", hata.Neden, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(9, _db.Depolar.Single(d => d.Id == 1).MevcutDolulukM3);
    }

    [Fact]
    public void Facade_KizilayTalep_HataliSatirRaporlanmali_GecerliTalepBekleyenKaydedilmeli()
    {
        _db.Depolar.Add(new Depo { Id = 1, DepoAdi = "Ankara Depo", Sehir = "Ankara", ToplamKapasiteM3 = 5000, MevcutDolulukM3 = 100 });
        _db.Malzemeler.Add(new Malzeme { Id = 5, Barkod = "8690009900005", MalzemeAdi = "Battaniye", Kategori = MalzemeKategorisi.Giyim, BirimHacim = 0.2, KritikEsik = 10 });
        _db.SaveChanges();

        const string csv = """
            Bolge;Barkod;Adet;Oncelik
            Osmaniye;8690009900005;35;Rutin
            Hatay;9999999999999;20;Acil
            """;

        var sonuc = _facade.HariciVeriIceAktar(new VeriAktarimIstekDto("Türk Kızılay (CSV)", "YardimTalepleri", csv));

        Assert.Equal(1, sonuc.AktarilanKayitSayisi);
        Assert.Equal(1, sonuc.ReddedilenSatirSayisi);
        Assert.Equal(3, sonuc.Hatalar[0].SatirNo);
        var talep = Assert.Single(_db.YardimTalepleri.ToList());
        Assert.NotEqual(OnayDurumu.Onaylandi, talep.OnayDurumu);
        Assert.Equal(OnayDurumu.Bekliyor, talep.OnayDurumu);
    }
}
