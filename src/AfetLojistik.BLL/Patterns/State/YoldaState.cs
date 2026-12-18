using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.State;

/// <summary>
/// State Deseni (Yolda Durumu): Sevkiyatın teslim edilmesine izin verir;
/// halihazırda yolda olan sevkiyatın tekrar yola çıkarılmasını engeller (SOLID: SRP &amp; OCP).
/// </summary>
public class YoldaState : ISevkiyatDurumState
{
    public string DurumAdi => "Yolda";

    public void YolaCikar(Sevkiyat sevkiyat)
    {
        throw new InvalidOperationException("Sevkiyat zaten yolda durumundadır.");
    }

    public void TeslimEt(Sevkiyat sevkiyat)
    {
        // Yolda olan sevkiyatın yaşam döngüsünü TeslimEdildi durumuna tamamlar.
        sevkiyat.Durum = SevkiyatDurumu.TeslimEdildi;
    }
}
