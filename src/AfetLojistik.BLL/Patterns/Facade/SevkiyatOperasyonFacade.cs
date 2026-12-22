using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Exceptions;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Patterns.State;
using AfetLojistik.BLL.Patterns.Strategy;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Facade;

/// <summary>
/// Facade Deseni: Stok stratejisi, onay zinciri, durum makinesi, gözlemci, adaptör ve paket oluşturucu
/// alt sistemlerini komut tarafında (yazma işlemleri) tek giriş kapısı arkasında koordine eder.
/// Salt okuma sorguları OperasyonSorguServisi'ndedir (SRP).
/// </summary>
/// <remarks>
/// DESEN: Facade (Komut Tarafı)
/// NEDEN: Controller katmanını alt sistem desenlerinin (Strategy, Builder, State, Chain, Observer, Adapter) karmaşıklığından izole eder.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: ISevkiyatOperasyonFacade); StokController.Post; TaleplerController.Post, DurumGuncelle; SevkiyatlarController.Post, DurumGuncelle; VeriAktarimController.Post; Facade test sınıfları.
/// İLKE: SRP, DIP (komut ve sorgu ayrılmıştır).
/// </remarks>
public class SevkiyatOperasyonFacade : ISevkiyatOperasyonFacade
{
    private readonly AfetLojistikDbContext _db;
    private readonly ISevkiyatPaketiBuilder _builder;
    private readonly StokIzleyici _stokIzleyici;
    private readonly KritikUyariGozlemcisi _uyariGozlemcisi;
    private readonly ITalepOnayHandler _onayZinciri;

    public SevkiyatOperasyonFacade(
        AfetLojistikDbContext db,
        ISevkiyatPaketiBuilder builder,
        StokIzleyici stokIzleyici,
        KritikUyariGozlemcisi uyariGozlemcisi)
    {
        _db = db;
        _builder = builder;
        _stokIzleyici = stokIzleyici;
        _uyariGozlemcisi = uyariGozlemcisi;
        // [Observer] Komutlar sırasında oluşan stok uyarıları için gözlemci abone edilir.
        _stokIzleyici.AboneEkle(_uyariGozlemcisi);
        // [Chain of Responsibility] Talep onay zinciri tek merkezden kurulur.
        _onayZinciri = TalepOnayZinciriFabrikasi.Olustur();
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

        // 1. Strategy: Yalnızca seçilen depodaki uygun partilerden kategori stratejisine göre seçim yapar.
        var adayPartiler = _db.StokPartileri
            .Where(p => p.MalzemeId == malzeme.Id && p.Miktar > 0 && p.DepoId == depoId)
            .ToList();

        int toplamMevcut = adayPartiler.Sum(p => p.Miktar);
        if (toplamMevcut < talep.IstenenMiktar)
        {
            throw new InvalidOperationException(
                $"Yetersiz stok: '{malzeme.MalzemeAdi}' için {depo.DepoAdi} deposunda gereken {talep.IstenenMiktar} koli yok, mevcut {toplamMevcut} koli.");
        }

        // [Strategy] Kategoriye göre FEFO/FIFO/AcilOncelik seçilir.
        var strateji = StokCikisStrategySecici.StratejiGetir(malzeme.Kategori);
        var secilenPartiler = strateji.CikisPartileriniSec(adayPartiler, talep.IstenenMiktar, talep.AciliyetSeviyesi);

        // 2. Builder: Araç kapasite kontrolü ile sevkiyat manifestosunu adım adım oluşturur.
        _builder
            .SetDepo(depoId)
            .SetHedefBolge(talep.TalepEdenBolge)
            .SetArac(aracPlaka, aracTipi, aracKapasiteM3)
            .SetSogukZincir(sogukZincirGerekli);

        int kalan = talep.IstenenMiktar;
        var guncellenenPartiler = new List<StokPartisi>();
        foreach (var parti in secilenPartiler)
        {
            if (kalan <= 0) break;
            int dusulecek = Math.Min(parti.Miktar, kalan);
            if (_builder is SevkiyatPaketiBuilder somutBuilder)
                somutBuilder.AddMalzeme(parti, dusulecek, malzeme.BirimHacim);
            else
                _builder.AddMalzeme(parti, dusulecek);

            parti.Miktar -= dusulecek;
            depo.MevcutDolulukM3 = Math.Max(0, Math.Round(depo.MevcutDolulukM3 - dusulecek * malzeme.BirimHacim, 2));
            kalan -= dusulecek;
            guncellenenPartiler.Add(parti);
        }

        var paket = _builder.Build();
        paket.Sevkiyat.TalepId = talep.Id;

        _db.Sevkiyatlar.Add(paket.Sevkiyat);
        _db.SaveChanges();

        // 3. Observer: Stok düşümü sonrası parti bazlı SKT ve depo bazlı toplam kritik stok kontrollerini tetikler.
        foreach (var parti in guncellenenPartiler)
            _stokIzleyici.SktKontrolEt(parti, malzeme);

        foreach (var grup in guncellenenPartiler.GroupBy(p => (p.DepoId, p.MalzemeId)))
        {
            var temsilParti = _db.StokPartileri
                .Where(p => p.DepoId == grup.Key.DepoId && p.MalzemeId == grup.Key.MalzemeId)
                .OrderBy(p => p.Id)
                .FirstOrDefault() ?? grup.OrderBy(p => p.Id).First();
            int grupToplam = DepoMalzemeToplamiGetir(grup.Key.DepoId, grup.Key.MalzemeId);
            _stokIzleyici.KritikStokKontrolEt(temsilParti, malzeme, grupToplam, depo.DepoAdi);
        }

        return paket;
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

        // Observer: Yeni eklenen parti için SKT ve (depo, malzeme) grubu için toplam kritik stok kontrolü.
        _stokIzleyici.SktKontrolEt(parti, malzeme);
        var temsilParti = _db.StokPartileri
            .Where(p => p.DepoId == parti.DepoId && p.MalzemeId == parti.MalzemeId)
            .OrderBy(p => p.Id)
            .FirstOrDefault() ?? parti;
        int grupToplam = DepoMalzemeToplamiGetir(parti.DepoId, parti.MalzemeId);
        _stokIzleyici.KritikStokKontrolEt(temsilParti, malzeme, grupToplam, depo.DepoAdi);
    }

    public OnayDurumu TalepDegerlendir(YardimTalebi talep)
    {
        var malzeme = _db.Malzemeler.FirstOrDefault(m => m.Id == talep.MalzemeId);
        if (malzeme is not null)
            talep.MalzemeKategorisi = malzeme.Kategori;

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

    public void SevkiyatDurumIlerlet(Sevkiyat sevkiyat, SevkiyatDurumu hedefDurum)
    {
        // State: Geçerli durum nesnesi üzerinden yaşam döngüsü geçişini kontrol eder.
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

    public StokPartisiDetayDto YeniStokPartisiEkle(StokGirisIstekDto istek)
    {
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

        var depolar = _db.Depolar.ToDictionary(d => d.Id);
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        var grupToplamlari = new Dictionary<(int DepoId, int MalzemeId), int>
        {
            [(parti.DepoId, parti.MalzemeId)] = DepoMalzemeToplamiGetir(parti.DepoId, parti.MalzemeId)
        };
        return OperasyonDtoHaritalayici.PartiDetayOlustur(parti, depolar, malzemeler, grupToplamlari);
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

        // Chain of Responsibility ile talep yetki seviyesine göre otomatik değerlendirilir.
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

    public SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum)
    {
        var sevkiyat = _db.Sevkiyatlar.FirstOrDefault(s => s.Id == sevkiyatId)
            ?? throw new KeyNotFoundException($"Sevkiyat #{sevkiyatId} bulunamadı.");

        SevkiyatDurumIlerlet(sevkiyat, hedefDurum);
        _db.SaveChanges();

        var talep = _db.YardimTalepleri.FirstOrDefault(t => t.Id == sevkiyat.TalepId);
        return OperasyonDtoHaritalayici.SevkiyatDetayOlustur(sevkiyat, talep);
    }

    public VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek)
    {
        // [Adapter] Kaynak kurum formatına göre AFAD/Kızılay/Belediye adaptörü seçilir.
        var adapter = VeriAktarimAdapterSecici.AdapterGetir(istek.KaynakFormat);
        var cozumleyici = new VeriReferansCozumleyici(_db);

        if (istek.VeriTuru.Equals("YardimTalepleri", StringComparison.OrdinalIgnoreCase))
        {
            var donusum = adapter.TalepleriDonustur(istek.Icerik, cozumleyici);
            foreach (var kayit in donusum.Kayitlar)
            {
                TalepDegerlendir(kayit.Veri);
                _db.YardimTalepleri.Add(kayit.Veri);
            }
            if (donusum.Kayitlar.Count > 0)
                _db.SaveChanges();

            var hatalar = donusum.Hatalar
                .OrderBy(h => h.SatirNo)
                .Select(h => new VeriAktarimSatirHatasiDto(h.SatirNo, h.HamVeri, h.Neden))
                .ToList();

            string mesaj = hatalar.Count == 0
                ? $"{donusum.Kayitlar.Count} adet saha talebi Adapter ile dönüştürülüp onay zincirine alındı (yetkili makama yönlendirildi)."
                : $"{donusum.Kayitlar.Count} kayıt aktarıldı, {hatalar.Count} satır reddedildi (ayrıntılar hata listesinde).";

            return new VeriAktarimSonucDto(
                istek.KaynakFormat,
                istek.VeriTuru,
                donusum.Kayitlar.Count,
                mesaj,
                hatalar.Count,
                hatalar);
        }

        var stokDonusum = adapter.StokPartileriniDonustur(istek.Icerik, cozumleyici);
        var birlesikHatalar = new List<AktarimSatirHatasi>(stokDonusum.Hatalar);
        int eklenenSayisi = 0;

        foreach (var kayit in stokDonusum.Kayitlar)
        {
            try
            {
                StokGirisYap(kayit.Veri);
                eklenenSayisi++;
            }
            catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
            {
                birlesikHatalar.Add(new AktarimSatirHatasi(kayit.SatirNo, kayit.HamVeri, ex.Message));
            }
        }

        var siraliHatalar = birlesikHatalar
            .OrderBy(h => h.SatirNo)
            .Select(h => new VeriAktarimSatirHatasiDto(h.SatirNo, h.HamVeri, h.Neden))
            .ToList();

        string stokMesaj = siraliHatalar.Count == 0
            ? $"{eklenenSayisi} adet stok partisi Adapter ile dönüştürülüp depoya eklendi."
            : $"{eklenenSayisi} kayıt aktarıldı, {siraliHatalar.Count} satır reddedildi (ayrıntılar hata listesinde).";

        return new VeriAktarimSonucDto(
            istek.KaynakFormat,
            istek.VeriTuru,
            eklenenSayisi,
            stokMesaj,
            siraliHatalar.Count,
            siraliHatalar);
    }

    private int DepoMalzemeToplamiGetir(int depoId, int malzemeId) =>
        _db.StokPartileri
            .Where(p => p.DepoId == depoId && p.MalzemeId == malzemeId)
            .Sum(p => p.Miktar);
}
