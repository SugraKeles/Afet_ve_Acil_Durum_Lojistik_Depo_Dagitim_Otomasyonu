using System.Text;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>Okuyucuların (Adaptee) ve adaptörlerin ortak kullandığı metin yardımcıları.</summary>
/// <remarks>
/// NEDEN: Okuyucular adaptör tabanına bağımlı olmasın; satır bölme ve Türkçe harf sadeleştirme tek yerde dursun (DRY).
/// KULLANIM YERİ: BelediyeCsvOkuyucu; KizilayCsvOkuyucu; VeriAktarimAdapterTabani; KizilayCsvVeriAktarimAdapter.
/// </remarks>
internal static class MetinAraclari
{
    internal static IEnumerable<(int SatirNo, string Satir)> NumaraliSatirlariGetir(string icerik)
    {
        var satirlar = icerik.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        for (int i = 0; i < satirlar.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(satirlar[i]))
                yield return (i + 1, satirlar[i]);
        }
    }

    internal static string TurkceSadelestir(string deger)
    {
        var sb = new StringBuilder(deger.Trim().Length);
        foreach (char c in deger.Trim())
        {
            sb.Append(c switch
            {
                'İ' or 'I' or 'ı' => 'i',
                'Ş' or 'ş' => 's',
                'Ğ' or 'ğ' => 'g',
                'Ü' or 'ü' => 'u',
                'Ö' or 'ö' => 'o',
                'Ç' or 'ç' => 'c',
                _ => char.ToLowerInvariant(c)
            });
        }
        return sb.ToString();
    }
}
