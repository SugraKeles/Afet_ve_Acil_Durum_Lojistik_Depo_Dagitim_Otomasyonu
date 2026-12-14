namespace AfetLojistik.Entities.Models;

/// <summary>
/// Aynı malzemeye ait belirli giriş tarihi, raf konumu ve SKT bilgisine sahip stok partisini temsil eder.
/// </summary>
public class StokPartisi
{
    public int Id { get; set; }
    public int DepoId { get; set; }
    public int MalzemeId { get; set; }
    public int Miktar { get; set; }
    public DateTime GirisTarihi { get; set; }
    public DateTime? SonKullanmaTarihi { get; set; }
    public string RafKodu { get; set; } = string.Empty;
}
