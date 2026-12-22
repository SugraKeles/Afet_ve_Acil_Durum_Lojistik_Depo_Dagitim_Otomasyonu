namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Adaptee - Türk Kızılay): Başlık satırlı CSV'yi (kolon sırası serbest) ham kayıtlar
/// olarak okur. Sistem modellerini tanımaz.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Adaptee)
/// NEDEN: Kurumun veri biçimi sistemin beklediği arayüzle uyumlu değildir; dönüşümü KizilayCsvVeriAktarimAdapter yapar.
/// KULLANIM YERİ: KizilayCsvVeriAktarimAdapter.
/// İLKE: SRP (yalnızca kaynak biçimini okur).
/// </remarks>
public class KizilayCsvOkuyucu
{
    private static readonly (string NormalAd, string GosterimAd)[] ZorunluStokKolonlari =
        [("depo", "Depo"), ("barkod", "Barkod"), ("adet", "Adet")];

    private static readonly (string NormalAd, string GosterimAd)[] ZorunluTalepKolonlari =
        [("bolge", "Bolge"), ("barkod", "Barkod"), ("adet", "Adet")];

    public IEnumerable<HamKayit> StokSatirlariniOku(string icerik) =>
        BaslikliSatirlariOku(icerik, ZorunluStokKolonlari);

    public IEnumerable<HamKayit> TalepSatirlariniOku(string icerik) =>
        BaslikliSatirlariOku(icerik, ZorunluTalepKolonlari);

    private static List<HamKayit> BaslikliSatirlariOku(
        string icerik,
        (string NormalAd, string GosterimAd)[] zorunluKolonlar)
    {
        var satirlar = MetinAraclari.NumaraliSatirlariGetir(icerik).ToList();
        if (satirlar.Count == 0)
            throw new InvalidOperationException("Kızılay CSV dosyası başlık satırı içermiyor.");

        var (_, baslikSatiri) = satirlar[0];
        char ayrac = baslikSatiri.Contains(';') ? ';' : ',';
        string[] normalBasliklar = baslikSatiri
            .Split(ayrac, StringSplitOptions.TrimEntries)
            .Select(MetinAraclari.TurkceSadelestir)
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
