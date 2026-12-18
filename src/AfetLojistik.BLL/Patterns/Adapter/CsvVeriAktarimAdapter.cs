using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Kızılay / Belediye CSV Adaptörü): Farklı kurumların virgül veya noktalı virgül
/// ayraçlı CSV verilerini standart StokPartisi ve YardimTalebi listelerine uyarlar (SOLID: SRP &amp; OCP).
/// </summary>
public class CsvVeriAktarimAdapter : IVeriAktarimAdapter
{
    public List<StokPartisi> VeriIceAktar(string dosyaYolu)
    {
        var satirlar = SatirlariGetir(dosyaYolu);
        var partiler = new List<StokPartisi>();

        // CSV formatı: DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
        foreach (var kolonlar in satirlar)
        {
            if (kolonlar.Length < 3 || !int.TryParse(kolonlar[2], out int miktar))
                continue;

            int.TryParse(kolonlar[0], out int depoId);
            int.TryParse(kolonlar[1], out int malzemeId);

            DateTime? skt = kolonlar.Length > 4 && DateTime.TryParse(kolonlar[4], out var tarih)
                ? tarih
                : null;

            partiler.Add(new StokPartisi
            {
                DepoId = depoId > 0 ? depoId : 1,
                MalzemeId = malzemeId > 0 ? malzemeId : 1,
                Miktar = Math.Max(1, miktar),
                RafKodu = kolonlar.Length > 3 && !string.IsNullOrWhiteSpace(kolonlar[3]) ? kolonlar[3].Trim() : "CSV-01",
                GirisTarihi = DateTime.Today,
                SonKullanmaTarihi = skt
            });
        }

        return partiler;
    }

    public List<YardimTalebi> TalepVerisiIceAktar(string dosyaYolu)
    {
        var satirlar = SatirlariGetir(dosyaYolu);
        var talepler = new List<YardimTalebi>();

        // CSV formatı: Bolge,MalzemeId,IstenenMiktar,AciliyetSeviyesi
        foreach (var kolonlar in satirlar)
        {
            if (kolonlar.Length < 3 || !int.TryParse(kolonlar[2], out int miktar))
                continue;

            int.TryParse(kolonlar[1], out int malzemeId);
            var aciliyet = kolonlar.Length > 3 && Enum.TryParse<AciliyetSeviyesi>(kolonlar[3], true, out var parsed)
                ? parsed
                : AciliyetSeviyesi.Normal;

            talepler.Add(new YardimTalebi
            {
                TalepEdenBolge = string.IsNullOrWhiteSpace(kolonlar[0]) ? "Harici Bölge" : kolonlar[0].Trim(),
                MalzemeId = malzemeId > 0 ? malzemeId : 1,
                IstenenMiktar = Math.Max(1, miktar),
                AciliyetSeviyesi = aciliyet,
                OnayDurumu = OnayDurumu.Bekliyor,
                TalepTarihi = DateTime.Today
            });
        }

        return talepler;
    }

    private static IEnumerable<string[]> SatirlariGetir(string dosyaYoluVeyaIcerik)
    {
        string icerik = File.Exists(dosyaYoluVeyaIcerik)
            ? File.ReadAllText(dosyaYoluVeyaIcerik)
            : dosyaYoluVeyaIcerik;

        return icerik
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Split([';', ','], StringSplitOptions.TrimEntries))
            .Where(cols => cols.Length > 0 && !cols[0].StartsWith("Depo", StringComparison.OrdinalIgnoreCase)
                                           && !cols[0].StartsWith("Bolge", StringComparison.OrdinalIgnoreCase));
    }
}
