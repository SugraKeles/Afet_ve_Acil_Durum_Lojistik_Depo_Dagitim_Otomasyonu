using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Strategy;

/// <summary>
/// Strategy Deseni (FEFO - First Expired, First Out): Gıda ve tıbbi ürünlerde son kullanma tarihi (SKT)
/// en yakın partiyi önce seçerek bozulma/israf riskini azaltır (SOLID: OCP &amp; SRP).
/// </summary>
/// <remarks>
/// DESEN: Strategy (ConcreteStrategy - FEFO)
/// NEDEN: Gıda ve tıbbi malzemelerde son kullanma tarihi yaklaşan partilerin önce tüketilmesini sağlar.
/// KULLANIM YERİ: StokCikisStrategySecici.StratejiGetir; TasarimDesenleriTests.
/// İLKE: OCP, SRP (her çıkış algoritması ayrı sınıftadır).
/// </remarks>
public class FefoStrategy : IStokCikisStrategy
{
    public List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet)
    {
        // SKT'si en yakın olan partileri öne alır; SKT bilgisi olmayanları sona bırakır.
        var sirali = mevcutPartiler
            .Where(p => p.Miktar > 0)
            .OrderBy(p => p.SonKullanmaTarihi ?? DateTime.MaxValue)
            .ThenBy(p => p.GirisTarihi);

        return StokCikisStrategySecici.MiktarKadarPartiTopla(sirali, talepEdilenMiktar);
    }
}
