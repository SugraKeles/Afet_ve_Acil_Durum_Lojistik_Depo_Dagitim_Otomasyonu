using System.Text.Json;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Adaptee - AFAD): AFAD'ın JSON dizisini alan adı/değer biçiminde ham kayıtlar olarak okur.
/// Sistem modellerini tanımaz.
/// </summary>
/// <remarks>
/// DESEN: Adapter (Adaptee)
/// NEDEN: Kurumun veri biçimi sistemin beklediği arayüzle uyumlu değildir; dönüşümü JsonVeriAktarimAdapter yapar.
/// KULLANIM YERİ: JsonVeriAktarimAdapter.
/// İLKE: SRP (yalnızca kaynak biçimini okur).
/// </remarks>
public class AfadJsonOkuyucu
{
    public List<HamKayit> KayitlariOku(string icerik)
    {
        using var doc = JsonDocument.Parse(icerik);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("AFAD JSON kökü bir dizi olmalıdır.");

        var sonuc = new List<HamKayit>();
        int sira = 0;

        foreach (var eleman in doc.RootElement.EnumerateArray())
        {
            sira++;
            var alanlar = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            if (eleman.ValueKind == JsonValueKind.Object)
            {
                foreach (var ozellik in eleman.EnumerateObject())
                {
                    string? deger = ozellik.Value.ValueKind switch
                    {
                        JsonValueKind.Null or JsonValueKind.Undefined => null,
                        JsonValueKind.String => ozellik.Value.GetString(),
                        _ => ozellik.Value.GetRawText()
                    };
                    alanlar[ozellik.Name] = deger;
                }
            }

            sonuc.Add(new HamKayit(sira, eleman.GetRawText(), alanlar));
        }

        return sonuc;
    }
}
