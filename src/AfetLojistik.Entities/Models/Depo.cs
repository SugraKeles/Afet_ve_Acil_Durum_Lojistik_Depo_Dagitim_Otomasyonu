namespace AfetLojistik.Entities.Models;

/// <summary>
/// Yardım malzemelerinin depolandığı lojistik merkezini temsil eder.
/// </summary>
public class Depo
{
    public int Id { get; set; }
    public string DepoAdi { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public double ToplamKapasiteM3 { get; set; }
    public double MevcutDolulukM3 { get; set; }
}
