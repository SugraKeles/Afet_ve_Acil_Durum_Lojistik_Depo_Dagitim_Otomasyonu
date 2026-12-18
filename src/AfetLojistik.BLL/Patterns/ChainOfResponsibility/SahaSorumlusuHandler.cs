using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (1. Halka): 0–50 koli arası standart talepleri onaylar;
/// miktar eşiği aşılırsa veya kritik tıbbi talep ise Depo Müdürü halkasına devreder (SOLID: SRP).
/// </summary>
public class SahaSorumlusuHandler : TalepOnayHandlerBase
{
    public override OnayDurumu Onayla(YardimTalebi talep)
    {
        bool kritikTibbiMi = talep.MalzemeKategorisi == MalzemeKategorisi.Tibbi
                             && talep.AciliyetSeviyesi == AciliyetSeviyesi.Kritik;

        // 50 koliye kadar ve kritik tıbbi olmayan talepler saha sorumlusunca sonuçlandırılır.
        if (!kritikTibbiMi && talep.IstenenMiktar <= 50)
        {
            talep.OnaylayanRol = KullaniciRolu.SahaSorumlusu;
            talep.OnayDurumu = OnayDurumu.Onaylandi;
            return OnayDurumu.Onaylandi;
        }

        return SonrakiHalkayaDevret(talep);
    }
}
