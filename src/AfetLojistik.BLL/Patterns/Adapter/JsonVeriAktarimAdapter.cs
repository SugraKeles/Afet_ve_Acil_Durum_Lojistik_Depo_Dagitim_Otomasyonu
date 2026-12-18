using System.Text.Json;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (AFAD JSON Adaptörü): Dış kurumların AFAD JSON şemasındaki stok ve talep
/// verilerini sistemin standart StokPartisi ve YardimTalebi modellerine dönüştürür (SOLID: SRP &amp; OCP).
/// </summary>
public class JsonVeriAktarimAdapter : IVeriAktarimAdapter
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public List<StokPartisi> VeriIceAktar(string dosyaYolu)
    {
        string icerik = IcerikOku(dosyaYolu);
        var kayitlar = JsonSerializer.Deserialize<List<AfadJsonStokDto>>(icerik, JsonAyarlari) ?? [];

        // Harici AFAD JSON alanlarını sistemin iç StokPartisi varlığına dönüştürür.
        return kayitlar.Select(k => new StokPartisi
        {
            DepoId = k.DepoId > 0 ? k.DepoId : 1,
            MalzemeId = k.MalzemeId > 0 ? k.MalzemeId : 1,
            Miktar = Math.Max(1, k.Miktar),
            RafKodu = string.IsNullOrWhiteSpace(k.RafKodu) ? "EXT-01" : k.RafKodu.Trim(),
            GirisTarihi = DateTime.Today,
            SonKullanmaTarihi = k.SonKullanmaTarihi
        }).ToList();
    }

    public List<YardimTalebi> TalepVerisiIceAktar(string dosyaYolu)
    {
        string icerik = IcerikOku(dosyaYolu);
        var kayitlar = JsonSerializer.Deserialize<List<AfadJsonTalepDto>>(icerik, JsonAyarlari) ?? [];

        return kayitlar.Select(k => new YardimTalebi
        {
            TalepEdenBolge = string.IsNullOrWhiteSpace(k.Bolge) ? "AFAD Saha Bölgesi" : k.Bolge.Trim(),
            MalzemeId = k.MalzemeId > 0 ? k.MalzemeId : 1,
            IstenenMiktar = Math.Max(1, k.Miktar),
            AciliyetSeviyesi = Enum.TryParse<AciliyetSeviyesi>(k.Aciliyet, true, out var aciliyet)
                ? aciliyet
                : AciliyetSeviyesi.Yuksek,
            OnayDurumu = OnayDurumu.Bekliyor,
            TalepTarihi = DateTime.Today
        }).ToList();
    }

    private static string IcerikOku(string dosyaYoluVeyaIcerik) =>
        File.Exists(dosyaYoluVeyaIcerik) ? File.ReadAllText(dosyaYoluVeyaIcerik) : dosyaYoluVeyaIcerik;

    private sealed class AfadJsonStokDto
    {
        public int DepoId { get; set; }
        public int MalzemeId { get; set; }
        public int Miktar { get; set; }
        public string? RafKodu { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
    }

    private sealed class AfadJsonTalepDto
    {
        public string? Bolge { get; set; }
        public int MalzemeId { get; set; }
        public int Miktar { get; set; }
        public string? Aciliyet { get; set; }
    }
}
