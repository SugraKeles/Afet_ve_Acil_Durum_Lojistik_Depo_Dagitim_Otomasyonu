using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Patterns.ChainOfResponsibility;

/// <summary>
/// Onay zincirinde bir halkanın verdiği devir veya yetkili karar adımını temsil eder.
/// </summary>
public sealed record ZincirAdimi(KullaniciRolu Rol, string Karar, string Gerekce);
