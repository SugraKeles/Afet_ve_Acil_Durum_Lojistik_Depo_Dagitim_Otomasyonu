using System.ComponentModel.DataAnnotations.Schema;
using AfetLojistik.Entities.Enums;

namespace AfetLojistik.Entities.Models;

/// <summary>
/// Afet bölgesinden gelen yardım malzemesi talebini temsil eder.
/// </summary>
public class YardimTalebi
{
    public int Id { get; set; }
    public string TalepEdenBolge { get; set; } = string.Empty;
    public int MalzemeId { get; set; }
    public int IstenenMiktar { get; set; }
    public AciliyetSeviyesi AciliyetSeviyesi { get; set; }
    public OnayDurumu OnayDurumu { get; set; }
    public KullaniciRolu? GerekenOnayRolu { get; set; }
    public KullaniciRolu? OnaylayanRol { get; set; }
    public string? OnaylayanKullaniciAdi { get; set; }
    public DateTime? KararTarihi { get; set; }
    public DateTime TalepTarihi { get; set; }

    [NotMapped]
    public MalzemeKategorisi? MalzemeKategorisi { get; set; }
}
