using AfetLojistik.BLL.Interfaces;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Kaynak format bilgisine göre uygun dış veri aktarım adaptörünü seçer.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Simple Factory / Seçici)
/// NEDEN: Kaynak kurum/format metnine göre doğru adaptör örneğini tek merkezde seçer.
/// KULLANIM YERİ: VeriAktarimServisi.HariciVeriIceAktar; VeriAktarimAdapterTests.
/// İLKE: DIP (çağıran kod IVeriAktarimAdapter arayüzüne bağımlıdır).
/// </remarks>
public static class VeriAktarimAdapterSecici
{
    public static IVeriAktarimAdapter AdapterGetir(string kaynakFormat)
    {
        if (kaynakFormat.Contains("JSON", StringComparison.OrdinalIgnoreCase) ||
            kaynakFormat.Contains("AFAD", StringComparison.OrdinalIgnoreCase))
        {
            return new JsonVeriAktarimAdapter();
        }

        if (kaynakFormat.Contains("Kızılay", StringComparison.OrdinalIgnoreCase) ||
            kaynakFormat.Contains("Kizilay", StringComparison.OrdinalIgnoreCase))
        {
            return new KizilayCsvVeriAktarimAdapter();
        }

        if (kaynakFormat.Contains("CSV", StringComparison.OrdinalIgnoreCase) ||
            kaynakFormat.Contains("Belediye", StringComparison.OrdinalIgnoreCase))
        {
            return new CsvVeriAktarimAdapter();
        }

        throw new InvalidOperationException($"Desteklenmeyen kaynak biçimi: '{kaynakFormat}'.");
    }
}
