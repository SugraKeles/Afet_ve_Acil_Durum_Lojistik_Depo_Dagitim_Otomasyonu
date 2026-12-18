using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Patterns.State;

/// <summary>
/// State Deseni (Durum Çözümleyici): SevkiyatDurumu enum değerini ilgili somut
/// ISevkiyatDurumState nesnesine eşler (SOLID: DIP).
/// </summary>
public static class SevkiyatDurumStateFabrikasi
{
    public static ISevkiyatDurumState DurumGetir(SevkiyatDurumu durum) => durum switch
    {
        SevkiyatDurumu.Hazirlaniyor => new HazirlaniyorState(),
        SevkiyatDurumu.Yolda => new YoldaState(),
        SevkiyatDurumu.TeslimEdildi => new TeslimEdildiState(),
        _ => throw new ArgumentOutOfRangeException(nameof(durum), "Geçersiz sevkiyat durumu.")
    };
}
