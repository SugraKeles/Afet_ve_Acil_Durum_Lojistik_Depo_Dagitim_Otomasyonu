using AfetLojistik.BLL.Interfaces;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Kaynak format bilgisine göre uygun dış veri aktarım adaptörünü seçer.
/// </summary>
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

        return new CsvVeriAktarimAdapter();
    }
}
