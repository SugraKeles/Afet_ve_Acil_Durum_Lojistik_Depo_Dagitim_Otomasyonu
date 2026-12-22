using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Strategy;

/// <summary>
/// Strategy Deseni (Acil Öncelik): Barınma malzemelerinde talebin aciliyet puanına göre en hızlı
/// karşılanabilecek büyük veya en güncel partileri önceliklendirir (SOLID: OCP &amp; SRP).
/// </summary>
/// <remarks>
/// DESEN: Strategy (ConcreteStrategy - Acil Öncelik)
/// NEDEN: Barınma taleplerinde aciliyet kritikken yüksek miktarlı partileri önceleyerek hızlı sevkiyat sağlar.
/// KULLANIM YERİ: StokCikisStrategySecici.StratejiGetir.
/// İLKE: OCP, SRP (her çıkış algoritması ayrı sınıftadır).
/// </remarks>
public class AcilOncelikStrategy : IStokCikisStrategy
{
    public List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet)
    {
        // Kritik aciliyette talebi tek seferde karşılayabilen yüksek miktarlı partileri önce seçer.
        var aktifPartiler = mevcutPartiler.Where(p => p.Miktar > 0);
        var sirali = aciliyet == AciliyetSeviyesi.Kritik
            ? aktifPartiler.OrderByDescending(p => p.Miktar).ThenBy(p => p.GirisTarihi)
            : aktifPartiler.OrderBy(p => p.GirisTarihi).ThenByDescending(p => p.Miktar);

        return StokCikisStrategySecici.MiktarKadarPartiTopla(sirali, talepEdilenMiktar);
    }
}
