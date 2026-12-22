using System.Globalization;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter + Template Method Tabanı: Ortak ayrıştırma, dönüştürme, satır bazlı hata yakalama ve doğrulama
/// adımlarını tek merkezde toplar; ham kayıtları okuma ve şema eşleme adımlarını alt sınıflara bırakır.
/// </summary>
/// <remarks>
/// DESEN: Adapter + Template Method (AbstractClass)
/// NEDEN: Tüm dış kurum adaptörlerinde ortak olan ayrıştır-eşle-doğrula-topla akışını ve satır hata yönetimini tek tabanda tanımlar.
/// KULLANIM YERİ: JsonVeriAktarimAdapter, CsvVeriAktarimAdapter, KizilayCsvVeriAktarimAdapter (kalıtım).
/// İLKE: OCP, DRY (ortak doğrulamalar ve akış tekrarlanmaz).
/// </remarks>
public abstract class VeriAktarimAdapterTabani : IVeriAktarimAdapter
{
    private static readonly string[] TarihBicimleri = ["yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy"];

    public AktarimSonucu<StokPartisi> StokPartileriniDonustur(
        string icerik,
        IVeriReferansCozumleyici? cozumleyici = null)
    {
        // [Template Method] Ortak akış: ayrıştır -> her satırı eşle/doğrula -> hataları topla.
        var kayitlar = new List<AktarimKaydi<StokPartisi>>();
        var hatalar = new List<AktarimSatirHatasi>();

        foreach (var ham in StokKayitlariniAyristir(icerik))
        {
            try
            {
                var parti = StokPartisiEsle(ham, cozumleyici);
                kayitlar.Add(new AktarimKaydi<StokPartisi>(ham.SatirNo, ham.HamMetin, parti));
            }
            catch (VeriSatiriGecersizException ex)
            {
                hatalar.Add(new AktarimSatirHatasi(ham.SatirNo, ham.HamMetin, ex.Message));
            }
        }

        return new AktarimSonucu<StokPartisi>(kayitlar, hatalar);
    }

    public AktarimSonucu<YardimTalebi> TalepleriDonustur(
        string icerik,
        IVeriReferansCozumleyici? cozumleyici = null)
    {
        var kayitlar = new List<AktarimKaydi<YardimTalebi>>();
        var hatalar = new List<AktarimSatirHatasi>();

        foreach (var ham in TalepKayitlariniAyristir(icerik))
        {
            try
            {
                var talep = TalepEsle(ham, cozumleyici);
                kayitlar.Add(new AktarimKaydi<YardimTalebi>(ham.SatirNo, ham.HamMetin, talep));
            }
            catch (VeriSatiriGecersizException ex)
            {
                hatalar.Add(new AktarimSatirHatasi(ham.SatirNo, ham.HamMetin, ex.Message));
            }
        }

        return new AktarimSonucu<YardimTalebi>(kayitlar, hatalar);
    }

    protected abstract IEnumerable<HamKayit> StokKayitlariniAyristir(string icerik);
    protected abstract IEnumerable<HamKayit> TalepKayitlariniAyristir(string icerik);
    protected abstract StokPartisi StokPartisiEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici);
    protected abstract YardimTalebi TalepEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici);

    protected static string? AlanAl(HamKayit kayit, string anahtar) =>
        kayit.Alanlar.TryGetValue(anahtar, out var deger) ? deger : null;

    protected static int PozitifMiktarOku(string? deger, string alanAdi)
    {
        string temiz = deger?.Trim() ?? string.Empty;
        if (!int.TryParse(temiz, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sayi) || sayi <= 0)
            throw new VeriSatiriGecersizException($"{alanAdi} geçersiz: '{deger}' (pozitif tam sayı olmalı)");

        return sayi;
    }

    protected static int PozitifIdOku(string? deger, string alanAdi) =>
        PozitifMiktarOku(deger, alanAdi);

    protected static DateTime? TarihOpsiyonelOku(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return null;

        string temiz = deger.Trim();
        if (DateTime.TryParseExact(
                temiz,
                TarihBicimleri,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var tarih))
        {
            return tarih.Date;
        }

        throw new VeriSatiriGecersizException($"SKT biçimi geçersiz: '{deger}'");
    }

    protected static void MalzemeDogrula(int id, IVeriReferansCozumleyici? cozumleyici)
    {
        if (cozumleyici is not null && !cozumleyici.MalzemeVarMi(id))
            throw new VeriSatiriGecersizException($"Malzeme #{id} sistemde tanımlı değil");
    }

    protected static void DepoDogrula(int id, IVeriReferansCozumleyici? cozumleyici)
    {
        if (cozumleyici is not null && !cozumleyici.DepoVarMi(id))
            throw new VeriSatiriGecersizException($"Depo #{id} sistemde tanımlı değil");
    }

    protected static AciliyetSeviyesi AciliyetOku(string? deger, AciliyetSeviyesi varsayilan)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return varsayilan;

        string temiz = MetinAraclari.TurkceSadelestir(deger);
        return temiz switch
        {
            "kritik" => AciliyetSeviyesi.Kritik,
            "yuksek" => AciliyetSeviyesi.Yuksek,
            "normal" => AciliyetSeviyesi.Normal,
            _ => throw new VeriSatiriGecersizException($"Aciliyet değeri geçersiz: '{deger}'")
        };
    }
}
