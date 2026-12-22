using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Services;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Strategy;

/// <summary>
/// Stok çıkış stratejilerinin ortak iskeleti: uygun partileri süzer, alt sınıfın sıralama kuralını uygular
/// ve istenen miktar karşılanana kadar parti toplar.
/// </summary>
/// <remarks>
/// DESEN: Strategy (ortak taban) + Template Method
/// NEDEN: Süzme ve toplama adımları üç stratejide aynıdır; her strateji yalnızca sıralama kuralını yazar.
/// KULLANIM YERİ: FefoStrategy, FifoStrategy, AcilOncelikStrategy (kalıtım).
/// İLKE: DRY, OCP; stratejiler seçiciye bağımlı değildir (döngüsel bağımlılık yoktur).
/// </remarks>
public abstract class StokCikisStratejisiTabani : IStokCikisStrategy
{
    public List<StokPartisi> CikisPartileriniSec(
        IEnumerable<StokPartisi> mevcutPartiler,
        int talepEdilenMiktar,
        AciliyetSeviyesi aciliyet)
    {
        // [Template Method] Süz -> sırala (alt sınıf) -> miktar dolana kadar topla.
        // Süresi geçmiş partiler hiçbir stratejide seçilmez.
        var uygunPartiler = mevcutPartiler.Where(StokKurallari.SevkEdilebilir);

        var secilenler = new List<StokPartisi>();
        int kalan = talepEdilenMiktar;

        foreach (var parti in Sirala(uygunPartiler, aciliyet))
        {
            if (kalan <= 0) break;
            secilenler.Add(parti);
            kalan -= parti.Miktar;
        }

        return secilenler;
    }

    /// <summary>Stratejiye özgü çıkış sırası.</summary>
    protected abstract IEnumerable<StokPartisi> Sirala(
        IEnumerable<StokPartisi> partiler,
        AciliyetSeviyesi aciliyet);
}
