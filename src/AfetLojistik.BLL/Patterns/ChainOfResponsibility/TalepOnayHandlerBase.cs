using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (Temel Halka): Onay halkaları arasındaki zincir bağlantısını ve
/// yetki aşımı durumunda bir üst makama devir mekanizmasını yönetir (SOLID: OCP &amp; SRP).
/// </summary>
public abstract class TalepOnayHandlerBase : ITalepOnayHandler
{
    protected ITalepOnayHandler? _nextHandler;

    public ITalepOnayHandler SetNext(ITalepOnayHandler next)
    {
        _nextHandler = next;
        return next;
    }

    public abstract OnayDurumu Onayla(YardimTalebi talep);

    protected OnayDurumu SonrakiHalkayaDevret(YardimTalebi talep)
    {
        // Mevcut halkanın yetkisi yetersizse talep bir sonraki onay halkasına iletilir.
        if (_nextHandler is null)
        {
            talep.OnayDurumu = OnayDurumu.Bekliyor;
            return OnayDurumu.Bekliyor;
        }

        talep.OnayDurumu = OnayDurumu.UstMakamaAktarildi;
        return _nextHandler.Onayla(talep);
    }
}
