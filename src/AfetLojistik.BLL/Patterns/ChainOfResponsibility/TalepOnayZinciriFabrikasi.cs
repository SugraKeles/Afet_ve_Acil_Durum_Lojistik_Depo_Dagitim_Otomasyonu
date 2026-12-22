using AfetLojistik.BLL.Interfaces;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Talep onay sorumluluk zincirini tek merkezde kurar:
/// Saha Sorumlusu -> Depo Müdürü -> Afet Bölge Koordinatörü.
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (Simple Factory / Zincir Kurucu)
/// NEDEN: Onay halkalarının bağlantı sırasının Facade ve sorgu servisinde tekrarlanmasını önler.
/// KULLANIM YERİ: SevkiyatOperasyonFacade (constructor); OperasyonSorguServisi (constructor).
/// İLKE: DRY, SRP.
/// </remarks>
public static class TalepOnayZinciriFabrikasi
{
    public static ITalepOnayHandler Olustur()
    {
        var saha = new SahaSorumlusuHandler();
        var mudur = new DepoMuduruHandler();
        var koordinator = new AfetKoordinatoruHandler();
        saha.SetNext(mudur).SetNext(koordinator);
        return saha;
    }
}
