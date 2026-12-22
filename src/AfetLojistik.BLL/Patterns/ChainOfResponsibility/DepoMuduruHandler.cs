using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (2. Halka): 51–250 koli arası kritik tıbbi olmayan taleplerde yetkilidir;
/// 251+ koli veya kritik tıbbi talepleri Afet Bölge Koordinatörüne devreder (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (ConcreteHandler - 2. Halka)
/// NEDEN: Orta ölçekli ve kritik tıbbi olmayan talepler için yetkili makamın Depo Müdürü olduğunu belirler.
/// KULLANIM YERİ: TalepOnayZinciriFabrikasi.Olustur; TalepOnayZinciriTests; TasarimDesenleriTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class DepoMuduruHandler : TalepOnayHandlerBase
{
    protected override KullaniciRolu Rol => KullaniciRolu.DepoMuduru;

    protected override bool YetkiliMi(YardimTalebi talep, out string gerekce)
    {
        bool kritikTibbiMi = KritikTibbiMi(talep);

        if (!kritikTibbiMi && talep.IstenenMiktar <= DepoMuduruKoliSiniri)
        {
            gerekce = $"{talep.IstenenMiktar} koli ≤ {DepoMuduruKoliSiniri} koli: yetki dahilinde";
            return true;
        }

        gerekce = kritikTibbiMi
            ? "Kritik tıbbi talep Depo Müdürü yetkisinde değil"
            : $"{talep.IstenenMiktar} koli > {DepoMuduruKoliSiniri} koli sınırı";
        return false;
    }
}
