using AfetLojistik.BLL.Interfaces;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Talep onay sorumluluk zincirini tek merkezde kurar:
/// Saha Sorumlusu -> Depo Müdürü -> Afet Bölge Koordinatörü.
/// </summary>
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
