using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Builder Deseni: Karmaşık sevkiyat paketi ve manifestosunu adım adım inşa eden sözleşme.
/// </summary>
/// <remarks>
/// DESEN: Builder (Builder Arayüzü)
/// NEDEN: SevkiyatPaketi üretim adımlarını sevkiyat akışından soyutlayarak fluent arayüz sağlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI); SevkiyatPaketiBuilder; SevkiyatKomutServisi.
/// İLKE: DIP, SRP.
/// </remarks>
public interface ISevkiyatPaketiBuilder
{
    ISevkiyatPaketiBuilder SetDepo(int depoId);
    ISevkiyatPaketiBuilder SetHedefBolge(string hedefBolge);
    ISevkiyatPaketiBuilder SetArac(string aracPlaka, string aracTipi, double kapasiteM3);
    ISevkiyatPaketiBuilder SetSogukZincir(bool gerekli);
    ISevkiyatPaketiBuilder AddMalzeme(StokPartisi parti, int miktar, double birimHacim);
    SevkiyatPaketi Build();
}
