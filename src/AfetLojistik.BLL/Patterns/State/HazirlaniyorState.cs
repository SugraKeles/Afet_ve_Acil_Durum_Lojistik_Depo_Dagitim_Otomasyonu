using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.State;

/// <summary>
/// State Deseni (Hazırlanıyor Durumu): Yalnızca yola çıkış geçişine izin verir;
/// araç yola çıkmadan doğrudan teslim edilmesini engeller (SOLID: SRP &amp; OCP).
/// </summary>
public class HazirlaniyorState : ISevkiyatDurumState
{
    public string DurumAdi => "Hazırlanıyor";

    public void YolaCikar(Sevkiyat sevkiyat)
    {
        // Hazırlanıyor durumundan geçerli geçiş olan Yolda durumuna geçirir.
        sevkiyat.Durum = SevkiyatDurumu.Yolda;
    }

    public void TeslimEt(Sevkiyat sevkiyat)
    {
        throw new InvalidOperationException("Hazırlanıyor durumundaki sevkiyat yola çıkarılmadan teslim edilemez.");
    }
}
