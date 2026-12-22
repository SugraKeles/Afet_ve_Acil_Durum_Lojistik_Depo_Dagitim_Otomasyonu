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
public class FifoStrategy : StokCikisStratejisiTabani
{
    // Depoya giriş tarihi en eski olan partiden başlayarak sıralama yapar.
    protected override IEnumerable<StokPartisi> Sirala(
        IEnumerable<StokPartisi> partiler,
        AciliyetSeviyesi aciliyet) =>
        partiler.OrderBy(p => p.GirisTarihi);
}
