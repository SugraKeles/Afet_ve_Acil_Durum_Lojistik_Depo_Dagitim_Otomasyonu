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
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: ISevkiyatPaketiBuilder); SevkiyatKomutServisi.SevkiyatOlustur; Facade test sınıfları.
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
        // [Builder] İç durum doğrulamadan önce sıfırlanır: reddedilen paketten sonraki inşaya kalem sızmaz.
        var tamamlanan = _paket;
        _paket = new SevkiyatPaketi();

        // Araç hacim kapasitesi ve zorunlu alanlar manifesto tamamlanmadan önce doğrulanır.
        if (string.IsNullOrWhiteSpace(tamamlanan.Sevkiyat.AracPlaka))
            throw new InvalidOperationException("Sevkiyat paketi için araç plakası belirtilmelidir.");

        if (tamamlanan.AracKapasiteM3 <= 0)
            throw new InvalidOperationException("Araç kapasitesi 0'dan büyük olmalıdır.");

        double toplamHacim = tamamlanan.Kalemler.Sum(k => k.ToplamHacimM3);
        if (toplamHacim > tamamlanan.AracKapasiteM3)
            throw new InvalidOperationException(
                $"Yük hacmi ({toplamHacim:F2} m³) araç kapasitesini ({tamamlanan.AracKapasiteM3:F2} m³) aşıyor.");

        tamamlanan.Sevkiyat.Durum = SevkiyatDurumu.Hazirlaniyor;
        tamamlanan.Sevkiyat.OlusturmaTarihi = DateTime.Now;
        return tamamlanan;
    }
}
