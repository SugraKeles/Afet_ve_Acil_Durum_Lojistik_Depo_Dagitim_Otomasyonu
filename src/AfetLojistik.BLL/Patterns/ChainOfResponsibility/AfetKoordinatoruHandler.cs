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
        bool kritikTibbiMi = KritikTibbiMi(talep);

        gerekce = kritikTibbiMi
            ? $"{DepoMuduruKoliSiniri + 1}+ koli veya kritik tıbbi: nihai makam"
            : talep.IstenenMiktar > DepoMuduruKoliSiniri
                ? $"{talep.IstenenMiktar} koli ({DepoMuduruKoliSiniri + 1}+): nihai makam"
                : "Nihai makam";
        return true;
    }
}
