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
/// KULLANIM YERİ: SevkiyatKomutServisi.SevkiyatOlustur; OperasyonSorguServisi.StratejiOnizle.
/// İLKE: DIP, OCP (yeni strateji: yeni sınıf ve burada bir satır).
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
}
