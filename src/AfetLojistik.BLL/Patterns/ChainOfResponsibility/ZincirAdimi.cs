using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Onay zincirinde bir halkanın verdiği devir veya yetkili karar adımını temsil eder.
/// </summary>
/// <remarks>
/// DESEN: Chain of Responsibility (Destekleyici İz Modeli)
/// NEDEN: Talebin zincirdeki hangi halkalardan neden devredildiğini veya kimde durduğunu taşır.
/// KULLANIM YERİ: ITalepOnayHandler.YetkiliMakamiBelirle; TalepOnayHandlerBase; OperasyonDtoHaritalayici.TalepDetayOlustur; TalepOnayZinciriTests.
/// İLKE: SRP.
/// </remarks>
public sealed record ZincirAdimi(KullaniciRolu Rol, string Karar, string Gerekce);
