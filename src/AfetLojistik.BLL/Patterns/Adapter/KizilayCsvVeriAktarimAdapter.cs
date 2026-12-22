using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Türk Kızılay CSV Adaptörü): Başlık adlı ve barkod tabanlı CSV şemasını
/// (depo adı/şehir ve barkod çözümlemesi ile) sistem modellerine dönüştürür.
/// </summary>
/// <remarks>
/// DESEN: Adapter (ConcreteAdapter - Türk Kızılay CSV) + Template Method (ConcreteClass)
/// ADAPTEE: KizilayCsvOkuyucu (bileşimle tutulur).
/// NEDEN: Başlık sırası serbest, barkod ve depo adı/şehir tabanlı Kızılay CSV şemasını sistem modellerine uyarlar.
/// KULLANIM YERİ: VeriAktarimAdapterSecici.AdapterGetir; VeriAktarimAdapterTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class KizilayCsvVeriAktarimAdapter : VeriAktarimAdapterTabani
{
    // [Adapter] Adaptee: Kızılay'ın başlıklı CSV biçimini okuyan sınıf (bileşim / object adapter).
    private readonly KizilayCsvOkuyucu _okuyucu = new();

    protected override IEnumerable<HamKayit> StokKayitlariniAyristir(string icerik) =>
        _okuyucu.StokSatirlariniOku(icerik);

    protected override IEnumerable<HamKayit> TalepKayitlariniAyristir(string icerik) =>
        _okuyucu.TalepSatirlariniOku(icerik);

    protected override StokPartisi StokPartisiEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        if (cozumleyici is null)
            throw new InvalidOperationException("Kızılay şeması barkod/depo çözümlemesi için referans çözümleyici gerektirir.");

        string depoMetin = AlanAl(kayit, "depo")?.Trim() ?? string.Empty;
        int? depoId = cozumleyici.DepoIdBul(depoMetin);
        if (!depoId.HasValue)
            throw new VeriSatiriGecersizException($"Depo bulunamadı: '{depoMetin}'");

        string barkod = AlanAl(kayit, "barkod")?.Trim() ?? string.Empty;
        int? malzemeId = cozumleyici.MalzemeIdBulBarkod(barkod);
        if (!malzemeId.HasValue)
            throw new VeriSatiriGecersizException($"Barkod bulunamadı: '{barkod}'");

        int adet = PozitifMiktarOku(AlanAl(kayit, "adet"), "Adet");
        DateTime? skt = TarihOpsiyonelOku(AlanAl(kayit, "skt"));
        string? raf = AlanAl(kayit, "raf");

        return new StokPartisi
        {
            DepoId = depoId.Value,
            MalzemeId = malzemeId.Value,
            Miktar = adet,
            RafKodu = string.IsNullOrWhiteSpace(raf) ? "KZL-01" : raf.Trim(),
            GirisTarihi = DateTime.Today,
            SonKullanmaTarihi = skt
        };
    }

    protected override YardimTalebi TalepEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        if (cozumleyici is null)
            throw new InvalidOperationException("Kızılay şeması barkod/depo çözümlemesi için referans çözümleyici gerektirir.");

        string bolge = AlanAl(kayit, "bolge")?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(bolge))
            throw new VeriSatiriGecersizException("Bölge boş olamaz.");

        string barkod = AlanAl(kayit, "barkod")?.Trim() ?? string.Empty;
        int? malzemeId = cozumleyici.MalzemeIdBulBarkod(barkod);
        if (!malzemeId.HasValue)
            throw new VeriSatiriGecersizException($"Barkod bulunamadı: '{barkod}'");

        int adet = PozitifMiktarOku(AlanAl(kayit, "adet"), "Adet");
        AciliyetSeviyesi aciliyet = OncelikOku(AlanAl(kayit, "oncelik"));

        return new YardimTalebi
        {
            TalepEdenBolge = bolge,
            MalzemeId = malzemeId.Value,
            IstenenMiktar = adet,
            AciliyetSeviyesi = aciliyet,
            OnayDurumu = OnayDurumu.Bekliyor,
            TalepTarihi = DateTime.Today
        };
    }

    private static AciliyetSeviyesi OncelikOku(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return AciliyetSeviyesi.Normal;

        return MetinAraclari.TurkceSadelestir(deger) switch
        {
            "acil" or "kritik" => AciliyetSeviyesi.Kritik,
            "yuksek" => AciliyetSeviyesi.Yuksek,
            "rutin" or "normal" => AciliyetSeviyesi.Normal,
            _ => throw new VeriSatiriGecersizException($"Öncelik değeri geçersiz: '{deger}'")
        };
    }
}
