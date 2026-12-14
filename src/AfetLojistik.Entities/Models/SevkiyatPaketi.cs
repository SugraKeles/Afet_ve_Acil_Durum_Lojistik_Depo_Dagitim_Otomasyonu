namespace AfetLojistik.Entities.Models;

/// <summary>
/// Sevkiyat paketi içerisinde taşınacak stok partisi ve miktar bilgisini temsil eder.
/// </summary>
public class SevkiyatKalemi
{
    public int StokPartisiId { get; set; }
    public int MalzemeId { get; set; }
    public int Miktar { get; set; }
    public double ToplamHacimM3 { get; set; }
}

/// <summary>
/// Builder deseni ile adım adım oluşturulan sevkiyat manifestosu paketi.
/// </summary>
public class SevkiyatPaketi
{
    public Sevkiyat Sevkiyat { get; set; } = new();
    public int DepoId { get; set; }
    public string HedefBolge { get; set; } = string.Empty;
    public bool SogukZincirGerekli { get; set; }
    public double AracKapasiteM3 { get; set; }
    public List<SevkiyatKalemi> Kalemler { get; set; } = new();
}
