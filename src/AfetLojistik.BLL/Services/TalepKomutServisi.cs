using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Exceptions;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Yardım talebi işlemleri: talep oluşturma, onay zinciriyle yetkili makamın belirlenmesi ve onay/ret kararı.
/// </summary>
/// <remarks>
/// DESEN: Facade alt sistemi; Chain of Responsibility istemcisi.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.TalepOlustur, TalepDurumGuncelle; VeriAktarimServisi.
/// İLKE: SRP, DIP (zincir ITalepOnayHandler olarak enjekte edilir).
/// </remarks>
public class TalepKomutServisi
{
    private readonly AfetLojistikDbContext _db;
    private readonly ITalepOnayHandler _onayZinciri;

    public TalepKomutServisi(AfetLojistikDbContext db, ITalepOnayHandler onayZinciri)
    {
        _db = db;
        _onayZinciri = onayZinciri;
    }

    public OnayDurumu TalepDegerlendir(YardimTalebi talep)
    {
        var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == talep.MalzemeId);
        if (malzeme is not null)
            talep.MalzemeKategorisi = malzeme.Kategori;

        // [Chain of Responsibility] Gereken onay makamını zincir belirler.
        var gerekenRol = _onayZinciri.YetkiliMakamiBelirle(talep);
        talep.GerekenOnayRolu = gerekenRol;
        talep.OnayDurumu = gerekenRol == KullaniciRolu.SahaSorumlusu
            ? OnayDurumu.Bekliyor
            : OnayDurumu.UstMakamaAktarildi;
        talep.OnaylayanRol = null;
        talep.OnaylayanKullaniciAdi = null;
        talep.KararTarihi = null;

        return talep.OnayDurumu;
    }

    public TalepDetayDto TalepOlustur(TalepOlusturIstekDto istek)
    {
        var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == istek.MalzemeId)
            ?? throw new KeyNotFoundException($"Malzeme #{istek.MalzemeId} bulunamadı.");

        var talep = new YardimTalebi
        {
            TalepEdenBolge = istek.TalepEdenBolge.Trim(),
            MalzemeId = malzeme.Id,
            IstenenMiktar = Math.Max(1, istek.IstenenMiktar),
            AciliyetSeviyesi = istek.AciliyetSeviyesi,
            OnayDurumu = OnayDurumu.Bekliyor,
            TalepTarihi = DateTime.Today,
            MalzemeKategorisi = malzeme.Kategori
        };

        TalepDegerlendir(talep);

        _db.YardimTalepleri.Add(talep);
        _db.SaveChanges();

        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        return OperasyonDtoHaritalayici.TalepDetayOlustur(talep, malzemeler, _onayZinciri);
    }

    public TalepDetayDto TalepDurumGuncelle(
        int talepId,
        OnayDurumu yeniDurum,
        KullaniciRolu kararVerenRol,
        string kararVerenKullanici)
    {
        var talep = _db.YardimTalepleri.FirstOrDefault(t => t.Id == talepId)
            ?? throw new KeyNotFoundException($"Talep #{talepId} bulunamadı.");

        if (_db.Sevkiyatlar.Any(s => s.TalepId == talepId))
        {
            throw new InvalidOperationException(
                $"Talep TLP-{talepId} için sevkiyat oluşturulduğundan durumu değiştirilemez.");
        }

        if (talep.OnayDurumu == OnayDurumu.Reddedildi)
        {
            throw new InvalidOperationException("Reddedilmiş talep yeniden değerlendirilemez.");
        }

        if (yeniDurum != OnayDurumu.Onaylandi && yeniDurum != OnayDurumu.Reddedildi)
        {
            throw new InvalidOperationException("Yalnızca Onaylandı veya Reddedildi kararı verilebilir.");
        }

        if (talep.OnayDurumu == OnayDurumu.Onaylandi)
        {
            throw new InvalidOperationException("Talep zaten onaylanmış.");
        }

        if (!talep.GerekenOnayRolu.HasValue)
        {
            var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == talep.MalzemeId);
            if (malzeme is not null)
                talep.MalzemeKategorisi = malzeme.Kategori;

            talep.GerekenOnayRolu = _onayZinciri.YetkiliMakamiBelirle(talep);
        }

        if (!OnayYetkisi.KararVerebilir(kararVerenRol, talep.GerekenOnayRolu.Value))
        {
            throw new YetkiYetersizException(
                $"Bu talep {OnayYetkisi.RolEtiketi(talep.GerekenOnayRolu.Value)} yetkisi gerektirir; {OnayYetkisi.RolEtiketi(kararVerenRol)} bu kararı veremez.");
        }

        talep.OnayDurumu = yeniDurum;
        talep.OnaylayanRol = kararVerenRol;
        talep.OnaylayanKullaniciAdi = kararVerenKullanici;
        talep.KararTarihi = DateTime.Now;

        _db.SaveChanges();

        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        return OperasyonDtoHaritalayici.TalepDetayOlustur(talep, malzemeler, _onayZinciri);
    }
}
