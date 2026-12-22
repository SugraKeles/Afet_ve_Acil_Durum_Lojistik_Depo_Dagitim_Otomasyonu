using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Stok partileriyle ilgili ortak iş kuralları. Kural tek yerde durur; strateji ve sevkiyat aynı tanımı kullanır.
/// </summary>
public static class StokKurallari
{
    /// <summary>
    /// Partide stok varsa ve son kullanma tarihi geçmemişse sevk edilebilir
    /// (son kullanma tarihi bugün olan parti geçmiş sayılır).
    /// </summary>
    public static bool SevkEdilebilir(StokPartisi parti) =>
        parti.Miktar > 0 &&
        (parti.SonKullanmaTarihi is null || parti.SonKullanmaTarihi.Value.Date > DateTime.Today);
}
