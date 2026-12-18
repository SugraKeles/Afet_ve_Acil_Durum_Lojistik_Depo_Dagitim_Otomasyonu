using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (2. Halka): 51–250 koli arası talepleri onaylar;
/// 251+ koli veya kritik tıbbi talepleri Afet Bölge Koordinatörüne devreder (SOLID: SRP).
/// </summary>
public class DepoMuduruHandler : TalepOnayHandlerBase
{
    public override OnayDurumu Onayla(YardimTalebi talep)
    {
        bool kritikTibbiMi = talep.MalzemeKategorisi == MalzemeKategorisi.Tibbi
                             && talep.AciliyetSeviyesi == AciliyetSeviyesi.Kritik;

        // 51-250 koli aralığındaki kritik tıbbi olmayan talepler depo müdürü tarafından onaylanır.
        if (!kritikTibbiMi && talep.IstenenMiktar <= 250)
        {
            talep.OnaylayanRol = KullaniciRolu.DepoMuduru;
            talep.OnayDurumu = OnayDurumu.Onaylandi;
            return OnayDurumu.Onaylandi;
        }

        return SonrakiHalkayaDevret(talep);
    }
}
