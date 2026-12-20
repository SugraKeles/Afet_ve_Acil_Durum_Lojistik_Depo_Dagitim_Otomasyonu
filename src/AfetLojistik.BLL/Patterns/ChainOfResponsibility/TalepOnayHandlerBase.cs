using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (Temel Halka): Halkalar arasındaki zincir bağlantısını,
/// yetkili makam belirleme şablonunu ve opsiyonel iz kaydını yönetir (SOLID: OCP &amp; SRP).
/// </summary>
public abstract class TalepOnayHandlerBase : ITalepOnayHandler
{
    protected ITalepOnayHandler? _nextHandler;

    protected abstract KullaniciRolu Rol { get; }
    protected abstract bool YetkiliMi(YardimTalebi talep, out string gerekce);

    public ITalepOnayHandler SetNext(ITalepOnayHandler next)
    {
        _nextHandler = next;
        return next;
    }

    public KullaniciRolu YetkiliMakamiBelirle(YardimTalebi talep, IList<ZincirAdimi>? iz = null)
    {
        if (YetkiliMi(talep, out string gerekce))
        {
            iz?.Add(new ZincirAdimi(Rol, "Yetkili", gerekce));
            return Rol;
        }

        if (_nextHandler is null)
        {
            iz?.Add(new ZincirAdimi(Rol, "Yetkili", gerekce));
            return Rol;
        }

        iz?.Add(new ZincirAdimi(Rol, "Devretti", gerekce));
        return _nextHandler.YetkiliMakamiBelirle(talep, iz);
    }
}
