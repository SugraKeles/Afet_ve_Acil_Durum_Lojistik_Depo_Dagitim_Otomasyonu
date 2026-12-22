using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Stok giriş işlemleri: kapasite kontrolü, parti kaydı ve stok uyarılarının tetiklenmesi.
/// </summary>
/// <remarks>
/// DESEN: Facade alt sistemi; Observer yayınını tetikleyen istemci.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.YeniStokPartisiEkle; VeriAktarimServisi.
/// İLKE: SRP (yalnızca stok girişinden sorumludur).
/// </remarks>
public class StokKomutServisi
{
    private readonly AfetLojistikDbContext _db;
    private readonly StokIzleyici _stokIzleyici;

    public StokKomutServisi(AfetLojistikDbContext db, StokIzleyici stokIzleyici)
    {
        _db = db;
        _stokIzleyici = stokIzleyici;
    }

    public void StokGirisYap(StokPartisi parti)
    {
        var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == parti.MalzemeId)
            ?? throw new KeyNotFoundException($"Malzeme #{parti.MalzemeId} bulunamadı.");

        var depo = _db.Depolar.FirstOrDefault(d => d.Id == parti.DepoId)
            ?? throw new KeyNotFoundException($"Depo #{parti.DepoId} bulunamadı.");

        double eklenecekHacim = Math.Round(parti.Miktar * malzeme.BirimHacim, 2);
        if (depo.MevcutDolulukM3 + eklenecekHacim > depo.ToplamKapasiteM3)
            throw new InvalidOperationException($"Depo '{depo.DepoAdi}' hacim kapasitesi ({depo.ToplamKapasiteM3} m³) aşılıyor.");

        if (parti.GirisTarihi == default)
            parti.GirisTarihi = DateTime.Today;

        depo.MevcutDolulukM3 = Math.Round(depo.MevcutDolulukM3 + eklenecekHacim, 2);
        _db.StokPartileri.Add(parti);
        _db.SaveChanges();

        // [Observer] Yeni parti için SKT, (depo, malzeme) grubu için toplam kritik stok kontrolü.
        _stokIzleyici.SktKontrolEt(parti, malzeme);
        _stokIzleyici.KritikStokDenetle(_db, malzeme, depo, parti);
    }

    public StokPartisiDetayDto YeniStokPartisiEkle(StokGirisIstekDto istek)
    {
        // Yeni malzeme tanımı ile parti tek işlemde kaydedilir; parti reddedilirse tanım da geri alınır.
        using var islem = _db.Database.BeginTransaction();

        var malzeme = _db.Malzemeler.FirstOrDefault(m =>
            m.Barkod == istek.Barkod || m.MalzemeAdi == istek.MalzemeAdi);

        if (malzeme is null)
        {
            malzeme = new Malzeme
            {
                Barkod = istek.Barkod.Trim(),
                MalzemeAdi = istek.MalzemeAdi.Trim(),
                Kategori = istek.Kategori,
                BirimHacim = Math.Max(0.01, istek.BirimHacim),
                KritikEsik = Math.Max(1, istek.KritikEsik)
            };
            _db.Malzemeler.Add(malzeme);
            _db.SaveChanges();
        }

        var parti = new StokPartisi
        {
            DepoId = istek.DepoId,
            MalzemeId = malzeme.Id,
            Miktar = Math.Max(1, istek.Miktar),
            RafKodu = string.IsNullOrWhiteSpace(istek.RafKodu) ? "A-01" : istek.RafKodu.Trim(),
            GirisTarihi = DateTime.Today,
            SonKullanmaTarihi = istek.SonKullanmaTarihi
        };

        StokGirisYap(parti);
        islem.Commit();

        var depolar = _db.Depolar.ToDictionary(d => d.Id);
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        var grupToplamlari = new Dictionary<(int DepoId, int MalzemeId), int>
        {
            [(parti.DepoId, parti.MalzemeId)] = _db.DepoMalzemeToplami(parti.DepoId, parti.MalzemeId)
        };

        return OperasyonDtoHaritalayici.PartiDetayOlustur(parti, depolar, malzemeler, grupToplamlari);
    }
}
