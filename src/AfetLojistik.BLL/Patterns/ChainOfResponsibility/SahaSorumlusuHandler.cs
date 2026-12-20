using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (1. Halka): 0–50 koli arası kritik tıbbi olmayan taleplerde yetkilidir;
/// eşik aşılırsa veya kritik tıbbi talep ise Depo Müdürü halkasına devreder (SOLID: SRP).
/// </summary>
public class SahaSorumlusuHandler : TalepOnayHandlerBase
{
    protected override KullaniciRolu Rol => KullaniciRolu.SahaSorumlusu;

    protected override bool YetkiliMi(YardimTalebi talep, out string gerekce)
    {
        bool kritikTibbiMi = talep.MalzemeKategorisi == MalzemeKategorisi.Tibbi
                             && talep.AciliyetSeviyesi == AciliyetSeviyesi.Kritik;

        if (!kritikTibbiMi && talep.IstenenMiktar <= 50)
        {
            gerekce = $"{talep.IstenenMiktar} koli ≤ 50 koli: yetki dahilinde";
            return true;
        }

        gerekce = kritikTibbiMi
            ? "Kritik tıbbi talep Saha Sorumlusu yetkisinde değil"
            : $"{talep.IstenenMiktar} koli > 50 koli sınırı";
        return false;
    }
}
