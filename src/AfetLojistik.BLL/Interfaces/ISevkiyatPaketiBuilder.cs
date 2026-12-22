using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;


/// Builder Deseni: Karmaşık sevkiyat paketi ve manifestosunu adım adım inşa eden sözleşme.

/// <remarks>
/// DESEN: Builder (Builder Arayüzü)
/// NEDEN: SevkiyatPaketi üretim adımlarını Facade'den soyutlayarak fluent arayüz sağlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI); SevkiyatPaketiBuilder; SevkiyatOperasyonFacade.
/// İLKE: DIP, SRP.
/// </remarks>
public interface ISevkiyatPaketiBuilder
{
    ISevkiyatPaketiBuilder SetDepo(int depoId);
    ISevkiyatPaketiBuilder SetHedefBolge(string hedefBolge);
    ISevkiyatPaketiBuilder SetArac(string aracPlaka, string aracTipi, double kapasiteM3);
    ISevkiyatPaketiBuilder SetSogukZincir(bool gerekli);
    ISevkiyatPaketiBuilder AddMalzeme(StokPartisi parti, int miktar);
    ISevkiyatPaketiBuilder AddMalzeme(StokPartisi parti, int miktar, double birimHacim);
    SevkiyatPaketi Build();
}
