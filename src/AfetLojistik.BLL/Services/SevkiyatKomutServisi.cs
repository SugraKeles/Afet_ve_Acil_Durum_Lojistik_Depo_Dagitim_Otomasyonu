using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Patterns.State;
using AfetLojistik.BLL.Patterns.Strategy;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Sevkiyat işlemleri: stok çıkış stratejisiyle parti seçimi, paketin oluşturulması ve durum geçişleri.
/// </summary>
/// <remarks>
/// DESEN: Facade alt sistemi; Strategy, Builder, State istemcisi ve Observer yayınını tetikleyen sınıf.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.SevkiyatOlustur, SevkiyatDurumGuncelle.
/// İLKE: SRP (yalnızca sevkiyat yaşam döngüsünden sorumludur), DIP (builder arayüzü enjekte edilir).
/// </remarks>
public class SevkiyatKomutServisi
{
    private readonly AfetLojistikDbContext _db;
    private readonly ISevkiyatPaketiBuilder _builder;
    private readonly StokIzleyici _stokIzleyici;

    public SevkiyatKomutServisi(
        AfetLojistikDbContext db,
        ISevkiyatPaketiBuilder builder,
        StokIzleyici stokIzleyici)
    {
        _db = db;
        _builder = builder;
        _stokIzleyici = stokIzleyici;
    }

    public SevkiyatPaketi SevkiyatOlustur(
        int talepId,
        int depoId,
        string aracPlaka,
        string aracTipi,
        double aracKapasiteM3,
        bool sogukZincirGerekli)
    {
        var talep = _db.YardimTalepleri.FirstOrDefault(t => t.Id == talepId)
            ?? throw new KeyNotFoundException($"Talep #{talepId} bulunamadı.");

        if (talep.OnayDurumu != OnayDurumu.Onaylandi)
        {
            throw new InvalidOperationException(
                $"Talep TLP-{talepId} onaylanmadan sevkiyat oluşturulamaz (durum: {talep.OnayDurumu}).");
        }

        if (_db.Sevkiyatlar.Any(s => s.TalepId == talepId))
        {
            throw new InvalidOperationException(
                $"Talep TLP-{talepId} için zaten sevkiyat oluşturulmuş.");
        }

        var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == talep.MalzemeId)
            ?? throw new KeyNotFoundException($"Malzeme #{talep.MalzemeId} bulunamadı.");

        var depo = _db.Depolar.FirstOrDefault(d => d.Id == depoId)
            ?? throw new KeyNotFoundException($"Depo #{depoId} bulunamadı.");

        // Yalnızca seçilen depodaki, sevk edilebilir (süresi geçmemiş) partiler adaydır.
        var adayPartiler = _db.StokPartileri
            .Where(p => p.MalzemeId == malzeme.Id && p.DepoId == depoId)
            .ToList()
            .Where(StokKurallari.SevkEdilebilir)
            .ToList();

        int toplamMevcut = adayPartiler.Sum(p => p.Miktar);
        if (toplamMevcut < talep.IstenenMiktar)
        {
            throw new InvalidOperationException(
                $"Yetersiz stok: '{malzeme.MalzemeAdi}' için {depo.DepoAdi} deposunda gereken {talep.IstenenMiktar} koli yok, mevcut {toplamMevcut} koli.");
        }

        // 1. [Strategy] Kategoriye göre FEFO/FIFO/AcilOncelik seçilir.
        var strateji = StokCikisStrategySecici.StratejiGetir(malzeme.Kategori);
        var secilenPartiler = strateji.CikisPartileriniSec(adayPartiler, talep.IstenenMiktar, talep.AciliyetSeviyesi);

        // 2. [Builder] Sevkiyat manifestosu adım adım kurulur.
        _builder
            .SetDepo(depoId)
            .SetHedefBolge(talep.TalepEdenBolge)
            .SetArac(aracPlaka, aracTipi, aracKapasiteM3)
            .SetSogukZincir(sogukZincirGerekli);

        int kalan = talep.IstenenMiktar;
        var cikislar = new List<(StokPartisi Parti, int Miktar)>();
        foreach (var parti in secilenPartiler)
        {
            if (kalan <= 0) break;
            int dusulecek = Math.Min(parti.Miktar, kalan);
            _builder.AddMalzeme(parti, dusulecek, malzeme.BirimHacim);
            cikislar.Add((parti, dusulecek));
            kalan -= dusulecek;
        }

        // Paket doğrulanmadan (plaka, araç kapasitesi) stok ve depo doluluğu değiştirilmez.
        var paket = _builder.Build();
        paket.Sevkiyat.TalepId = talep.Id;

        foreach (var (parti, miktar) in cikislar)
        {
            parti.Miktar -= miktar;
            depo.MevcutDolulukM3 = Math.Max(0, Math.Round(depo.MevcutDolulukM3 - miktar * malzeme.BirimHacim, 2));
        }

        _db.Sevkiyatlar.Add(paket.Sevkiyat);
        _db.SaveChanges();

        // 3. [Observer] Stok düşümü sonrası parti bazlı SKT ve depo bazlı kritik stok kontrolü.
        foreach (var (parti, _) in cikislar)
            _stokIzleyici.SktKontrolEt(parti, malzeme);

        if (cikislar.Count > 0)
            _stokIzleyici.KritikStokDenetle(_db, malzeme, depo, cikislar[0].Parti);

        return paket;
    }

    private void SevkiyatDurumIlerlet(Sevkiyat sevkiyat, SevkiyatDurumu hedefDurum)
    {
        // [State] Geçişin geçerli olup olmadığına mevcut durum nesnesi karar verir.
        var durumNesnesi = SevkiyatDurumStateFabrikasi.DurumGetir(sevkiyat.Durum);

        switch (hedefDurum)
        {
            case SevkiyatDurumu.Yolda:
                durumNesnesi.YolaCikar(sevkiyat);
                break;
            case SevkiyatDurumu.TeslimEdildi:
                durumNesnesi.TeslimEt(sevkiyat);
                break;
            default:
                throw new InvalidOperationException($"'{hedefDurum}' durumuna geçiş desteklenmiyor.");
        }
    }

    public SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum)
    {
        var sevkiyat = _db.Sevkiyatlar.FirstOrDefault(s => s.Id == sevkiyatId)
            ?? throw new KeyNotFoundException($"Sevkiyat #{sevkiyatId} bulunamadı.");

        SevkiyatDurumIlerlet(sevkiyat, hedefDurum);
        _db.SaveChanges();

        var talep = _db.YardimTalepleri.FirstOrDefault(t => t.Id == sevkiyat.TalepId);
        return OperasyonDtoHaritalayici.SevkiyatDetayOlustur(sevkiyat, talep);
    }
}
