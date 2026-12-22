using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Chain of Responsibility Deseni (Temel Halka): Halkalar arasındaki zincir bağlantısını,
/// yetkili makam belirleme şablonunu ve opsiyonel iz kaydını yönetir (SOLID: OCP &amp; SRP).
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (Abstract Handler) + Template Method (küçük şablon akışı)
/// NEDEN: Tüm onay halkalarının devir, iz kaydı ve sonraki halkaya yönlendirme akışını tek tabanda toplar.
/// KULLANIM YERİ: SahaSorumlusuHandler, DepoMuduruHandler, AfetKoordinatoruHandler (kalıtım).
/// İLKE: OCP, SRP, DRY.
/// </remarks>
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

        // [Chain of Responsibility] Bu halka yetkili değilse talep bir sonraki halkaya devredilir.
        iz?.Add(new ZincirAdimi(Rol, "Devretti", gerekce));
        return _nextHandler.YetkiliMakamiBelirle(talep, iz);
    }
}
