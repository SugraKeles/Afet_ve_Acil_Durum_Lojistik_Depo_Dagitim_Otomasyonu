namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Adaptee - Belediye): Kolon sırasına dayalı CSV satırlarını ham kayıtlar olarak okur.
/// Sistem modellerini tanımaz.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Adaptee)
/// NEDEN: Kurumun veri biçimi sistemin beklediği arayüzle uyumlu değildir; dönüşümü CsvVeriAktarimAdapter yapar.
/// KULLANIM YERİ: CsvVeriAktarimAdapter.
/// İLKE: SRP (yalnızca kaynak biçimini okur).
/// </remarks>
public class BelediyeCsvOkuyucu
{
    private static readonly string[] StokKolonlari =
        ["depoId", "malzemeId", "miktar", "rafKodu", "sonKullanmaTarihi"];

    private static readonly string[] TalepKolonlari =
        ["bolge", "malzemeId", "istenenMiktar", "aciliyetSeviyesi"];

    public IEnumerable<HamKayit> StokSatirlariniOku(string icerik) =>
        KonumsalSatirlariOku(icerik, StokKolonlari);

    public IEnumerable<HamKayit> TalepSatirlariniOku(string icerik) =>
        KonumsalSatirlariOku(icerik, TalepKolonlari);

    private static IEnumerable<HamKayit> KonumsalSatirlariOku(string icerik, string[] kolonAdlari)
    {
        foreach (var (satirNo, hamSatir) in MetinAraclari.NumaraliSatirlariGetir(icerik))
        {
            char ayrac = hamSatir.Contains(';') ? ';' : ',';
            string[] parcalar = hamSatir.Split(ayrac, StringSplitOptions.TrimEntries);

            if (parcalar.Length > 0 &&
                (parcalar[0].StartsWith("Depo", StringComparison.OrdinalIgnoreCase) ||
                 parcalar[0].StartsWith("Bolge", StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var alanlar = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < kolonAdlari.Length; i++)
            {
                alanlar[kolonAdlari[i]] = i < parcalar.Length ? parcalar[i] : null;
            }

            yield return new HamKayit(satirNo, hamSatir.Trim(), alanlar);
        }
    }
}
