using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (3. Halka): 251+ koli veya kritik tıbbi talepleri
/// nihai yetkili makam olarak değerlendirip onaylar (SOLID: SRP).
/// </summary>
public class AfetKoordinatoruHandler : TalepOnayHandlerBase
{
    public override OnayDurumu Onayla(YardimTalebi talep)
    {
        // En üst makam olarak yüksek hacimli veya kritik tıbbi talepleri onaylar.
        talep.OnaylayanRol = KullaniciRolu.AfetKoordinatoru;
        talep.OnayDurumu = OnayDurumu.Onaylandi;
        return OnayDurumu.Onaylandi;
    }
}
