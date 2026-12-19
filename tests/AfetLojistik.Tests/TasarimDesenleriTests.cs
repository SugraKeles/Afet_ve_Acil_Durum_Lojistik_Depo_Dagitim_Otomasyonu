using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.BLL.Patterns.State;
using AfetLojistik.BLL.Patterns.Strategy;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.Tests;

public class TasarimDesenleriTests
{
    [Fact]
    public void Singleton_DepoKonfigurasyon_AyniOrnegiVeVarsayilanSktEsiginiDondurmeli()
    {
        var ilkOrnek = DepoKonfigurasyon.Instance;
        var ikinciOrnek = DepoKonfigurasyon.Instance;

        Assert.Same(ilkOrnek, ikinciOrnek);
        Assert.Equal(7, ilkOrnek.SktUyariGunEsigi);
    }

    [Fact]
    public void Strategy_FefoStrategy_EnYakinSktPartisiniIlkSiradaSecmeli()
    {
        var strateji = new FefoStrategy();
        var bugun = DateTime.Today;
        var partiler = new List<StokPartisi>
        {
            new() { Id = 1, MalzemeId = 1, Miktar = 50, GirisTarihi = bugun.AddDays(-20), SonKullanmaTarihi = bugun.AddDays(30), RafKodu = "A-01" },
            new() { Id = 2, MalzemeId = 1, Miktar = 40, GirisTarihi = bugun.AddDays(-5), SonKullanmaTarihi = bugun.AddDays(3), RafKodu = "A-02" },
            new() { Id = 3, MalzemeId = 1, Miktar = 60, GirisTarihi = bugun.AddDays(-10), SonKullanmaTarihi = bugun.AddDays(12), RafKodu = "A-03" }
        };

        var secilenler = strateji.CikisPartileriniSec(partiler, 60, AciliyetSeviyesi.Normal);

        Assert.Equal(2, secilenler.Count);
        Assert.Equal(2, secilenler[0].Id);
        Assert.Equal(3, secilenler[1].Id);
    }

    [Fact]
    public void ChainOfResponsibility_TalepOnayZinciri_MiktaraGoreDogruMakamaAtamali()
    {
        var saha = new SahaSorumlusuHandler();
        var mudur = new DepoMuduruHandler();
        var koordinator = new AfetKoordinatoruHandler();
        saha.SetNext(mudur).SetNext(koordinator);

        var kucukTalep = new YardimTalebi
        {
            Id = 1,
            IstenenMiktar = 40,
            AciliyetSeviyesi = AciliyetSeviyesi.Normal,
            MalzemeKategorisi = MalzemeKategorisi.Giyim
        };
        var ortaTalep = new YardimTalebi
        {
            Id = 2,
            IstenenMiktar = 140,
            AciliyetSeviyesi = AciliyetSeviyesi.Yuksek,
            MalzemeKategorisi = MalzemeKategorisi.Barinma
        };
        var buyukTalep = new YardimTalebi
        {
            Id = 3,
            IstenenMiktar = 300,
            AciliyetSeviyesi = AciliyetSeviyesi.Kritik,
            MalzemeKategorisi = MalzemeKategorisi.Tibbi
        };

        Assert.Equal(OnayDurumu.Onaylandi, saha.Onayla(kucukTalep));
        Assert.Equal(KullaniciRolu.SahaSorumlusu, kucukTalep.OnaylayanRol);

        Assert.Equal(OnayDurumu.Onaylandi, saha.Onayla(ortaTalep));
        Assert.Equal(KullaniciRolu.DepoMuduru, ortaTalep.OnaylayanRol);

        Assert.Equal(OnayDurumu.Onaylandi, saha.Onayla(buyukTalep));
        Assert.Equal(KullaniciRolu.AfetKoordinatoru, buyukTalep.OnaylayanRol);
    }

    [Fact]
    public void State_TeslimEdildiState_TekrarYoldaDurumunaGecisiEngellemeli()
    {
        var sevkiyat = new Sevkiyat
        {
            Id = 2039,
            Durum = SevkiyatDurumu.TeslimEdildi
        };
        var durum = new TeslimEdildiState();

        Assert.Throws<InvalidOperationException>(() => durum.YolaCikar(sevkiyat));
        Assert.Equal(SevkiyatDurumu.TeslimEdildi, sevkiyat.Durum);
    }

    [Fact]
    public void Adapter_JsonVeriAktarimAdapter_AfadJsonVerisiniStokPartisineDonusturmeli()
    {
        var adapter = new JsonVeriAktarimAdapter();
        const string afadJson = """
            [
              { "depoId": 2, "malzemeId": 3, "miktar": 180, "rafKodu": "AFD-07", "sonKullanmaTarihi": "2027-10-01" }
            ]
            """;

        var partiler = adapter.VeriIceAktar(afadJson);

        var parti = Assert.Single(partiler);
        Assert.Equal(2, parti.DepoId);
        Assert.Equal(3, parti.MalzemeId);
        Assert.Equal(180, parti.Miktar);
        Assert.Equal("AFD-07", parti.RafKodu);
    }
}
