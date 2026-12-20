using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Chain of Responsibility Deseni: Yardım talepleri için yetkili onay makamını belirleyen zincir sözleşmesi.
/// </summary>
public interface ITalepOnayHandler
{
    ITalepOnayHandler SetNext(ITalepOnayHandler next);
    KullaniciRolu YetkiliMakamiBelirle(YardimTalebi talep, IList<ZincirAdimi>? iz = null);
}
