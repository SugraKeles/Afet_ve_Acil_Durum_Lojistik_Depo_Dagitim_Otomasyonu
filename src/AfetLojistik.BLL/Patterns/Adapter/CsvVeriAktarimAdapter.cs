using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Adapter;

/// <summary>
/// Adapter Deseni (Belediye / Konumsal CSV Adaptörü): Virgül veya noktalı virgül ayraçlı,
/// konumsal kolon düzenindeki CSV verilerini StokPartisi ve YardimTalebi modellerine uyarlar.
/// </summary>
/// <remarks>
/// DESEN: Adapter (ConcreteAdapter - Belediye CSV) + Template Method (ConcreteClass)
/// ADAPTEE: BelediyeCsvOkuyucu (bileşimle tutulur).
/// NEDEN: Konumsal kolon sırasındaki Belediye CSV şemasını sistem modellerine uyarlar.
/// KULLANIM YERİ: VeriAktarimAdapterSecici.AdapterGetir; VeriAktarimAdapterTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class CsvVeriAktarimAdapter : VeriAktarimAdapterTabani
{
    // [Adapter] Adaptee: Belediyenin konumsal CSV biçimini okuyan sınıf (bileşim / object adapter).
    private readonly BelediyeCsvOkuyucu _okuyucu = new();

    protected override IEnumerable<HamKayit> StokKayitlariniAyristir(string icerik) =>
        _okuyucu.StokSatirlariniOku(icerik);

    protected override IEnumerable<HamKayit> TalepKayitlariniAyristir(string icerik) =>
        _okuyucu.TalepSatirlariniOku(icerik);

    protected override StokPartisi StokPartisiEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        int depoId = PozitifIdOku(AlanAl(kayit, "depoId"), "DepoId");
        int malzemeId = PozitifIdOku(AlanAl(kayit, "malzemeId"), "MalzemeId");
        int miktar = PozitifMiktarOku(AlanAl(kayit, "miktar"), "Miktar");
        DateTime? skt = TarihOpsiyonelOku(AlanAl(kayit, "sonKullanmaTarihi"));
        string? rafKodu = AlanAl(kayit, "rafKodu");

        DepoDogrula(depoId, cozumleyici);
        MalzemeDogrula(malzemeId, cozumleyici);

        return new StokPartisi
        {
            DepoId = depoId,
            MalzemeId = malzemeId,
            Miktar = miktar,
            RafKodu = string.IsNullOrWhiteSpace(rafKodu) ? "CSV-01" : rafKodu.Trim(),
            GirisTarihi = DateTime.Today,
            SonKullanmaTarihi = skt
        };
    }

    protected override YardimTalebi TalepEsle(HamKayit kayit, IVeriReferansCozumleyici? cozumleyici)
    {
        string? bolge = AlanAl(kayit, "bolge");
        if (string.IsNullOrWhiteSpace(bolge))
            throw new VeriSatiriGecersizException("Bölge boş olamaz.");

        int malzemeId = PozitifIdOku(AlanAl(kayit, "malzemeId"), "MalzemeId");
        int miktar = PozitifMiktarOku(AlanAl(kayit, "istenenMiktar"), "IstenenMiktar");
        AciliyetSeviyesi aciliyet = AciliyetOku(AlanAl(kayit, "aciliyetSeviyesi"), AciliyetSeviyesi.Normal);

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
}
