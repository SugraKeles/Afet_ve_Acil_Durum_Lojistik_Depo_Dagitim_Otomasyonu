using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Strategy;

/// <summary>
/// Strategy Deseni (FIFO - First In, First Out): Giyim ve raf ömrü uzun ürünlerde depoya ilk giren
/// partiyi önce çıkararak stok devrini dengeler (SOLID: OCP &amp; SRP).
/// </summary>
/// <remarks>
/// DESEN: Strategy (ConcreteStrategy - FIFO)
/// NEDEN: Raf ömrü uzun ürünlerde depoya ilk giren partilerin önce çıkışını sağlayarak stok devrini dengeler.
/// KULLANIM YERİ: StokCikisStrategySecici.StratejiGetir.
/// İLKE: OCP, SRP (her çıkış algoritması ayrı sınıftadır).
/// </remarks>
public class FifoStrategy : IStokCikisStrategy
{
    public List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet)
    {
        // Depoya giriş tarihi en eski olan partiden başlayarak sıralama yapar.
        var sirali = mevcutPartiler
            .Where(p => p.Miktar > 0)
            .OrderBy(p => p.GirisTarihi);

        return StokCikisStrategySecici.MiktarKadarPartiTopla(sirali, talepEdilenMiktar);
    }
}
