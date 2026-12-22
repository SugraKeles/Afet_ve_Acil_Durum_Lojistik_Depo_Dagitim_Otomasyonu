using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Strategy;

/// <summary>
/// Strategy Seçici: Malzeme kategorisine göre çalışma zamanında uygun stok çıkış stratejisini
/// döndürerek istemci kodunu somut strateji bağımlılığından arındırır (SOLID: DIP).
/// </summary>
/// <remarks>
/// DESEN: Strategy (Simple Factory / Seçici)
/// NEDEN: Çağıran sınıfları somut FEFO, FIFO ve Acil Öncelik stratejilerine doğrudan bağımlı olmaktan kurtarır.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.SevkiyatOlustur; OperasyonSorguServisi.StratejiOnizle; FefoStrategy, FifoStrategy, AcilOncelikStrategy (MiktarKadarPartiTopla).
/// İLKE: DIP, DRY (parti toplama döngüsü tek yardımcıdadır).
/// </remarks>
public static class StokCikisStrategySecici
{
    public static IStokCikisStrategy StratejiGetir(MalzemeKategorisi kategori) => kategori switch
    {
        // [Strategy] Kategoriye göre uygun çıkış algoritması çalışma zamanında seçilir.
        MalzemeKategorisi.Gida or MalzemeKategorisi.Tibbi => new FefoStrategy(),
        MalzemeKategorisi.Barinma => new AcilOncelikStrategy(),
        MalzemeKategorisi.Giyim => new FifoStrategy(),
        _ => new FifoStrategy()
    };

    internal static List<StokPartisi> MiktarKadarPartiTopla(
        IEnumerable<StokPartisi> siraliPartiler,
        int talepEdilenMiktar)
    {
        var secilenler = new List<StokPartisi>();
        int kalan = talepEdilenMiktar;

        foreach (var parti in siraliPartiler)
        {
            if (kalan <= 0) break;
            secilenler.Add(parti);
            kalan -= parti.Miktar;
        }

        return secilenler;
    }
}
