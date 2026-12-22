using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Chain of Responsibility Deseni: Yardım talepleri için yetkili onay makamını belirleyen zincir sözleşmesi.
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (Handler Arayüzü)
/// NEDEN: Onay halkalarının birbirine bağlanmasını ve talebin yetkili makama kadar ilerletilmesini soyutlar.
/// KULLANIM YERİ: TalepOnayHandlerBase; TalepOnayZinciriFabrikasi; SevkiyatOperasyonFacade; OperasyonSorguServisi; OperasyonDtoHaritalayici.
/// İLKE: OCP, DIP.
/// </remarks>
public interface ITalepOnayHandler
{
    ITalepOnayHandler SetNext(ITalepOnayHandler next);
    KullaniciRolu YetkiliMakamiBelirle(YardimTalebi talep, IList<ZincirAdimi>? iz = null);
}
