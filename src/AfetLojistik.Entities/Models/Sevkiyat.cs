using AfetLojistik.Entities.Enums;

namespace AfetLojistik.Entities.Models;

/// <summary>
/// Onaylanan talepler doğrultusunda oluşturulan araç sevkiyatını temsil eder.
/// </summary>
public class Sevkiyat
{
    public int Id { get; set; }
    public int TalepId { get; set; }
    public string AracPlaka { get; set; } = string.Empty;
    public string AracTipi { get; set; } = string.Empty;
    public SevkiyatDurumu Durum { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}
