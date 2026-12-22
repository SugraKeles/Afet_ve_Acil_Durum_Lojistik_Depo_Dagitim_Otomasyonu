using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Builder;

/// <summary>
/// Builder Deseni: Gönderici depo, hedef bölge, araç bilgileri, soğuk zincir ve malzeme kalemlerinden
/// oluşan SevkiyatPaketi nesnesini adım adım inşa eder (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: Builder (ConcreteBuilder)
/// NEDEN: Çok alanlı ve kapasite doğrulamalı SevkiyatPaketi nesnesinin kurucu parametre yığını olmadan adım adım oluşturulmasını sağlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: ISevkiyatPaketiBuilder); SevkiyatOperasyonFacade.SevkiyatOlustur; tüm Facade test sınıfları.
/// İLKE: SRP (paket inşası ve araç hacim doğrulaması iş akışından ayrılır).
/// </remarks>
public class SevkiyatPaketiBuilder : ISevkiyatPaketiBuilder
{
    private SevkiyatPaketi _paket = new();

    public ISevkiyatPaketiBuilder SetDepo(int depoId)
    {
        _paket.DepoId = depoId;
        return this;
    }

    public ISevkiyatPaketiBuilder SetHedefBolge(string hedefBolge)
    {
        _paket.HedefBolge = hedefBolge;
        return this;
    }

    public ISevkiyatPaketiBuilder SetArac(string aracPlaka, string aracTipi, double kapasiteM3)
    {
        _paket.Sevkiyat.AracPlaka = aracPlaka;
        _paket.Sevkiyat.AracTipi = aracTipi;
        _paket.AracKapasiteM3 = kapasiteM3;
        return this;
    }

    public ISevkiyatPaketiBuilder SetSogukZincir(bool gerekli)
    {
        _paket.SogukZincirGerekli = gerekli;
        return this;
    }

    public ISevkiyatPaketiBuilder AddMalzeme(StokPartisi parti, int miktar)
        => AddMalzeme(parti, miktar, 0.15);

    public ISevkiyatPaketiBuilder AddMalzeme(StokPartisi parti, int miktar, double birimHacim)
    {
        _paket.Kalemler.Add(new SevkiyatKalemi
        {
            StokPartisiId = parti.Id,
            MalzemeId = parti.MalzemeId,
            Miktar = miktar,
            ToplamHacimM3 = Math.Round(miktar * birimHacim, 2)
        });
        return this;
    }

    public SevkiyatPaketi Build()
    {
        // Araç hacim kapasitesi ve zorunlu alanlar manifesto tamamlanmadan önce doğrulanır.
        if (string.IsNullOrWhiteSpace(_paket.Sevkiyat.AracPlaka))
            throw new InvalidOperationException("Sevkiyat paketi için araç plakası belirtilmelidir.");

        double toplamHacim = _paket.Kalemler.Sum(k => k.ToplamHacimM3);
        if (_paket.AracKapasiteM3 > 0 && toplamHacim > _paket.AracKapasiteM3)
            throw new InvalidOperationException(
                $"Yük hacmi ({toplamHacim:F2} m³) araç kapasitesini ({_paket.AracKapasiteM3:F2} m³) aşıyor.");

        _paket.Sevkiyat.Durum = SevkiyatDurumu.Hazirlaniyor;
        _paket.Sevkiyat.OlusturmaTarihi = DateTime.Now;

        // [Builder] Araç hacim kapasitesi doğrulanıp paket tamamlandıktan sonra iç durum sıfırlanır.
        var tamamlanan = _paket;
        _paket = new SevkiyatPaketi();
        return tamamlanan;
    }
}
