using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// State Deseni: Sevkiyat yaşam döngüsü durum geçişlerini yöneten sözleşme.
/// </summary>
public interface ISevkiyatDurumState
{
    string DurumAdi { get; }
    void YolaCikar(Sevkiyat sevkiyat);
    void TeslimEt(Sevkiyat sevkiyat);
}
