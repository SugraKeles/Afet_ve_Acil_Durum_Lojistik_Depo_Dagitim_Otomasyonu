using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (3. Halka): 251+ koli veya kritik tıbbi talepler için
/// nihai yetkili makamdır (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (ConcreteHandler - Nihai Halka)
/// NEDEN: Yüksek hacimli veya kritik tıbbi taleplerde nihai yetkili makam olarak Afet Bölge Koordinatörünü belirler.
/// KULLANIM YERİ: TalepOnayZinciriFabrikasi.Olustur; TalepOnayZinciriTests; TasarimDesenleriTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class AfetKoordinatoruHandler : TalepOnayHandlerBase
{
    protected override KullaniciRolu Rol => KullaniciRolu.AfetKoordinatoru;

    protected override bool YetkiliMi(YardimTalebi talep, out string gerekce)
    {
        bool kritikTibbiMi = talep.MalzemeKategorisi == MalzemeKategorisi.Tibbi
                             && talep.AciliyetSeviyesi == AciliyetSeviyesi.Kritik;

        gerekce = kritikTibbiMi
            ? "251+ koli veya kritik tıbbi: nihai makam"
            : talep.IstenenMiktar > 250
                ? $"{talep.IstenenMiktar} koli (251+): nihai makam"
                : "Nihai makam";
        return true;
    }
}
