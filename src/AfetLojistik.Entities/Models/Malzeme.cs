using AfetLojistik.Entities.Enums;

namespace AfetLojistik.Entities.Models;

/// <summary>
/// Depoda takip edilen yardım malzemesi tanımını temsil eder.
/// </summary>
public class Malzeme
{
    public int Id { get; set; }
    public string Barkod { get; set; } = string.Empty;
    public string MalzemeAdi { get; set; } = string.Empty;
    public MalzemeKategorisi Kategori { get; set; }
    public double BirimHacim { get; set; }
    public int KritikEsik { get; set; }
}
