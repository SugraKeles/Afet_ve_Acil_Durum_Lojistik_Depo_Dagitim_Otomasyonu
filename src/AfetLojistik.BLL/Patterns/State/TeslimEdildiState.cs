using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.State;

/// <summary>
/// State Deseni (Teslim Edildi Durumu): Nihai durumu temsil eder ve teslim edilmiş bir
/// sevkiyatın tekrar yola çıkmasını veya yeniden teslim edilmesini engeller (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: State (ConcreteState - Nihai Durum)
/// NEDEN: Teslim edilmiş sevkiyatın geriye dönük değiştirilmesini durum nesnesi içinde engeller.
/// KULLANIM YERİ: SevkiyatDurumStateFabrikasi.DurumGetir; TasarimDesenleriTests.
/// İLKE: SRP, OCP.
/// </remarks>
public class TeslimEdildiState : ISevkiyatDurumState
{
    public string DurumAdi => "Teslim Edildi";

    public void YolaCikar(Sevkiyat sevkiyat)
    {
        throw new InvalidOperationException("Teslim edilmiş sevkiyat tekrar yola çıkarılamaz.");
    }

    public void TeslimEt(Sevkiyat sevkiyat)
    {
        throw new InvalidOperationException("Sevkiyat zaten teslim edilmiştir.");
    }
}
