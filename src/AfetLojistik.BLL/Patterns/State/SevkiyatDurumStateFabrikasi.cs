using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Patterns.State;

/// <summary>
/// State Deseni (Durum Çözümleyici): SevkiyatDurumu enum değerini ilgili somut
/// ISevkiyatDurumState nesnesine eşler (SOLID: DIP).
/// </summary>
/// <remarks>
/// DESEN: State (Simple Factory / Çözümleyici)
/// NEDEN: SevkiyatDurumu enum değerinden uygun somut durum nesnesini tek merkezde üretir.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.SevkiyatDurumIlerlet.
/// İLKE: DIP (çağıran kod ISevkiyatDurumState arayüzüne bağımlıdır).
/// </remarks>
public static class SevkiyatDurumStateFabrikasi
{
    public static ISevkiyatDurumState DurumGetir(SevkiyatDurumu durum) => durum switch
    {
        // [State] Mevcut durum enum değerine karşılık gelen somut durum nesnesi üretilir.
        SevkiyatDurumu.Hazirlaniyor => new HazirlaniyorState(),
        SevkiyatDurumu.Yolda => new YoldaState(),
        SevkiyatDurumu.TeslimEdildi => new TeslimEdildiState(),
        _ => throw new ArgumentOutOfRangeException(nameof(durum), "Geçersiz sevkiyat durumu.")
    };
}
