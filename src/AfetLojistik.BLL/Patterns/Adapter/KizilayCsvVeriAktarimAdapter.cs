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
/// NEDEN: Başlık sırası serbest, barkod ve depo adı/şehir tabanlı Kızılay CSV şemasını sistem modellerine uyarlar.
/// KULLANIM YERİ: VeriAktarimAdapterSecici.AdapterGetir; VeriAktarimAdapterTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class KizilayCsvVeriAktarimAdapter : VeriAktarimAdapterTabani
{
    private static readonly (string NormalAd, string GosterimAd)[] ZorunluStokKolonlari =
        [("depo", "Depo"), ("barkod", "Barkod"), ("adet", "Adet")];

    private static readonly (string NormalAd, string GosterimAd)[] ZorunluTalepKolonlari =
        [("bolge", "Bolge"), ("barkod", "Barkod"), ("adet", "Adet")];

    protected override IEnumerable<HamKayit> StokKayitlariniAyristir(string icerik) =>
        BaslikliSatirlariAyristir(icerik, ZorunluStokKolonlari);

    protected override IEnumerable<HamKayit> TalepKayitlariniAyristir(string icerik) =>
        BaslikliSatirlariAyristir(icerik, ZorunluTalepKolonlari);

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

        return TurkceSadelestir(deger) switch
        {
            "acil" or "kritik" => AciliyetSeviyesi.Kritik,
            "yuksek" => AciliyetSeviyesi.Yuksek,
            "rutin" or "normal" => AciliyetSeviyesi.Normal,
            _ => throw new VeriSatiriGecersizException($"Öncelik değeri geçersiz: '{deger}'")
        };
    }

    private static List<HamKayit> BaslikliSatirlariAyristir(
        string icerik,
        (string NormalAd, string GosterimAd)[] zorunluKolonlar)
    {
        var satirlar = NumaraliSatirlariGetir(icerik).ToList();
        if (satirlar.Count == 0)
            throw new InvalidOperationException("Kızılay CSV dosyası başlık satırı içermiyor.");

        var (_, baslikSatiri) = satirlar[0];
        char ayrac = baslikSatiri.Contains(';') ? ';' : ',';
        string[] normalBasliklar = baslikSatiri
            .Split(ayrac, StringSplitOptions.TrimEntries)
            .Select(TurkceSadelestir)
            .ToArray();

        foreach (var (normalAd, gosterimAd) in zorunluKolonlar)
        {
            if (!normalBasliklar.Contains(normalAd, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Kızılay CSV başlığında zorunlu kolon eksik: {gosterimAd}");
        }

        var kayitlar = new List<HamKayit>();
        for (int i = 1; i < satirlar.Count; i++)
        {
            var (satirNo, hamSatir) = satirlar[i];
            string[] degerler = hamSatir.Split(ayrac, StringSplitOptions.TrimEntries);

            var alanlar = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            for (int c = 0; c < normalBasliklar.Length; c++)
            {
                if (!string.IsNullOrEmpty(normalBasliklar[c]))
                    alanlar[normalBasliklar[c]] = c < degerler.Length ? degerler[c] : null;
            }

            kayitlar.Add(new HamKayit(satirNo, hamSatir.Trim(), alanlar));
        }

        return kayitlar;
    }
}
