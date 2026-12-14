using AfetLojistik.Entities.Enums;

namespace AfetLojistik.Entities.Models;

/// <summary>
/// Sistem kullanıcısını ve rol bilgisini temsil eden varlık sınıfı.
/// </summary>
public class Kullanici
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public KullaniciRolu Rol { get; set; }
    public int? DepoId { get; set; }
}
