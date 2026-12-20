using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.Tests;

public class TalepOnayZinciriTests
{
    private static SahaSorumlusuHandler ZincirKur()
    {
        var saha = new SahaSorumlusuHandler();
        var mudur = new DepoMuduruHandler();
        var koordinator = new AfetKoordinatoruHandler();
        saha.SetNext(mudur).SetNext(koordinator);
        return saha;
    }

    [Theory]
    [InlineData(MalzemeKategorisi.Giyim, AciliyetSeviyesi.Normal, 50, KullaniciRolu.SahaSorumlusu)]
    [InlineData(MalzemeKategorisi.Giyim, AciliyetSeviyesi.Normal, 51, KullaniciRolu.DepoMuduru)]
    [InlineData(MalzemeKategorisi.Barinma, AciliyetSeviyesi.Yuksek, 250, KullaniciRolu.DepoMuduru)]
    [InlineData(MalzemeKategorisi.Barinma, AciliyetSeviyesi.Yuksek, 251, KullaniciRolu.AfetKoordinatoru)]
    [InlineData(MalzemeKategorisi.Tibbi, AciliyetSeviyesi.Kritik, 10, KullaniciRolu.AfetKoordinatoru)]
    [InlineData(MalzemeKategorisi.Tibbi, AciliyetSeviyesi.Yuksek, 100, KullaniciRolu.DepoMuduru)]
    [InlineData(MalzemeKategorisi.Gida, AciliyetSeviyesi.Kritik, 40, KullaniciRolu.SahaSorumlusu)]
    public void YetkiliMakamiBelirle_SinirVeKritikTibbiKurallariniUygulanmali(
        MalzemeKategorisi kategori,
        AciliyetSeviyesi aciliyet,
        int miktar,
        KullaniciRolu beklenenRol)
    {
        var zincir = ZincirKur();
        var talep = new YardimTalebi
        {
            MalzemeKategorisi = kategori,
            AciliyetSeviyesi = aciliyet,
            IstenenMiktar = miktar
        };

        var sonuc = zincir.YetkiliMakamiBelirle(talep);

        Assert.Equal(beklenenRol, sonuc);
    }

    [Fact]
    public void YetkiliMakamiBelirle_KritikTibbi120Koli_UcAdimliIzUretmeli()
    {
        var zincir = ZincirKur();
        var iz = new List<ZincirAdimi>();
        var talep = new YardimTalebi
        {
            MalzemeKategorisi = MalzemeKategorisi.Tibbi,
            AciliyetSeviyesi = AciliyetSeviyesi.Kritik,
            IstenenMiktar = 120
        };

        var sonuc = zincir.YetkiliMakamiBelirle(talep, iz);

        Assert.Equal(KullaniciRolu.AfetKoordinatoru, sonuc);
        Assert.Equal(3, iz.Count);
        Assert.Equal(new[] { KullaniciRolu.SahaSorumlusu, KullaniciRolu.DepoMuduru, KullaniciRolu.AfetKoordinatoru }, iz.Select(a => a.Rol).ToArray());
        Assert.Equal(new[] { "Devretti", "Devretti", "Yetkili" }, iz.Select(a => a.Karar).ToArray());
    }

    [Fact]
    public void YetkiliMakamiBelirle_Normal40Koli_TekAdimliIzUretmeli()
    {
        var zincir = ZincirKur();
        var iz = new List<ZincirAdimi>();
        var talep = new YardimTalebi
        {
            MalzemeKategorisi = MalzemeKategorisi.Giyim,
            AciliyetSeviyesi = AciliyetSeviyesi.Normal,
            IstenenMiktar = 40
        };

        var sonuc = zincir.YetkiliMakamiBelirle(talep, iz);

        Assert.Equal(KullaniciRolu.SahaSorumlusu, sonuc);
        var adim = Assert.Single(iz);
        Assert.Equal(KullaniciRolu.SahaSorumlusu, adim.Rol);
        Assert.Equal("Yetkili", adim.Karar);
    }
}
