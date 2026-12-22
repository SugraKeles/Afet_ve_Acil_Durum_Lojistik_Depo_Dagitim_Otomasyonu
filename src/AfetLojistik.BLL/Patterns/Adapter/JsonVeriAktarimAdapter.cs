using System.Text.Json;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (AFAD JSON Adaptörü): AFAD JSON dizi şemasındaki stok ve talep verilerini
/// sistemin standart StokPartisi ve YardimTalebi modellerine dönüştürür (SOLID: SRP &amp; OCP).
/// </summary>
/// <remarks>
/// DESEN: Adapter (ConcreteAdapter - AFAD JSON) + Template Method (ConcreteClass)
/// NEDEN: AFAD JSON dizi şemasını sistemin StokPartisi ve YardimTalebi modellerine uyarlar.
/// KULLANIM YERİ: VeriAktarimAdapterSecici.AdapterGetir; TasarimDesenleriTests; VeriAktarimAdapterTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class JsonVeriAktarimAdapter : VeriAktarimAdapterTabani
{
    protected override IEnumerable<HamKayit> StokKayitlariniAyristir(string icerik) =>
        JsonDizisiniAyristir(icerik);

    protected override IEnumerable<HamKayit> TalepKayitlariniAyristir(string icerik) =>
        JsonDizisiniAyristir(icerik);

    protected override StokPartisi StokPartisiEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        if (kayit.Alanlar.Count == 0)
            throw new VeriSatiriGecersizException("JSON kaydı bir nesne olmalıdır.");

        int depoId = PozitifIdOku(AlanAl(kayit, "depoId"), "depoId");
        int malzemeId = PozitifIdOku(AlanAl(kayit, "malzemeId"), "malzemeId");
        int miktar = PozitifMiktarOku(AlanAl(kayit, "miktar"), "miktar");
        DateTime? skt = TarihOpsiyonelOku(AlanAl(kayit, "sonKullanmaTarihi"));
        string? rafKodu = AlanAl(kayit, "rafKodu");

        DepoDogrula(depoId, cozumleyici);
        MalzemeDogrula(malzemeId, cozumleyici);

        return new StokPartisi
        {
            DepoId = depoId,
            MalzemeId = malzemeId,
            Miktar = miktar,
            RafKodu = string.IsNullOrWhiteSpace(rafKodu) ? "EXT-01" : rafKodu.Trim(),
            GirisTarihi = DateTime.Today,
            SonKullanmaTarihi = skt
        };
    }

    protected override YardimTalebi TalepEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        if (kayit.Alanlar.Count == 0)
            throw new VeriSatiriGecersizException("JSON kaydı bir nesne olmalıdır.");

        string? bolge = AlanAl(kayit, "bolge");
        if (string.IsNullOrWhiteSpace(bolge))
            throw new VeriSatiriGecersizException("Bölge boş olamaz.");

        int malzemeId = PozitifIdOku(AlanAl(kayit, "malzemeId"), "malzemeId");
        int miktar = PozitifMiktarOku(AlanAl(kayit, "miktar"), "miktar");
        AciliyetSeviyesi aciliyet = AciliyetOku(AlanAl(kayit, "aciliyet"), AciliyetSeviyesi.Yuksek);

        MalzemeDogrula(malzemeId, cozumleyici);

        return new YardimTalebi
        {
            TalepEdenBolge = bolge.Trim(),
            MalzemeId = malzemeId,
            IstenenMiktar = miktar,
            AciliyetSeviyesi = aciliyet,
            OnayDurumu = OnayDurumu.Bekliyor,
            TalepTarihi = DateTime.Today
        };
    }

    private static List<HamKayit> JsonDizisiniAyristir(string icerik)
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
