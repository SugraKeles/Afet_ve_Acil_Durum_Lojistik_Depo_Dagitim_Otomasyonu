using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// State Deseni: Sevkiyat yaşam döngüsü durum geçişlerini yöneten sözleşme.
/// </summary>
/// <remarks>
/// DESEN: State (State Arayüzü)
/// NEDEN: Sevkiyat durum geçiş işlemlerini (YolaCikar, TeslimEt) durum nesnelerine delege etmek için ortak sözleşme sağlar.
/// KULLANIM YERİ: HazirlaniyorState; YoldaState; TeslimEdildiState; SevkiyatDurumStateFabrikasi.
/// İLKE: OCP, DIP.
/// </remarks>
public interface ISevkiyatDurumState
{
    string DurumAdi { get; }
    void YolaCikar(Sevkiyat sevkiyat);
    void TeslimEt(Sevkiyat sevkiyat);
}
