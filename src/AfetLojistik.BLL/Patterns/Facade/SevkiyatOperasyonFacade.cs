using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Exceptions;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.BLL.Patterns.State;
using AfetLojistik.BLL.Patterns.Strategy;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Facade;

/// <summary>
/// Facade Deseni: Stok stratejisi, onay zinciri, durum makinesi, gözlemci, adaptör ve paket oluşturucu
/// alt sistemlerini tek giriş kapısı arkasında koordine ederek API katmanını sadeleştirir (SOLID: SRP &amp; DIP).
/// </summary>
public class SevkiyatOperasyonFacade : ISevkiyatOperasyonFacade
{
    private static readonly object _uyariTaramaKilidi = new();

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
        _stokIzleyici.AboneEkle(_uyariGozlemcisi);

        // Chain of Responsibility zinciri oluşturulur: Saha Sorumlusu -> Depo Müdürü -> Afet Koordinatörü.
        var saha = new SahaSorumlusuHandler();
        var mudur = new DepoMuduruHandler();
        var koordinator = new AfetKoordinatoruHandler();
        saha.SetNext(mudur).SetNext(koordinator);
        _onayZinciri = saha;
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

    public List<StokPartisi> KritikUyarilariGetir()
    {
        var anlikUyarilar = TumStoklariTarayarakUyarilariGuncelle();
        var uyariliPartiIdleri = anlikUyarilar.Select(u => u.PartiId).ToHashSet();
        return _db.StokPartileri.Where(p => uyariliPartiIdleri.Contains(p.Id)).ToList();
    }

    public DashboardVeriDto DashboardGetir()
    {
        var anlikUyarilar = TumStoklariTarayarakUyarilariGuncelle();

        var depolar = _db.Depolar.ToList();
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        var partiler = _db.StokPartileri.ToList();
        var grupToplamlari = GrupToplamlariOlustur(partiler);
        var sevkiyatlar = _db.Sevkiyatlar.OrderByDescending(s => s.Id).ToList();
        var talepler = _db.YardimTalepleri.ToDictionary(t => t.Id);

        int toplamStok = partiler.Sum(p => p.Miktar);
        double toplamKapasite = depolar.Sum(d => d.ToplamKapasiteM3);
        double mevcutDoluluk = depolar.Sum(d => d.MevcutDolulukM3);
        double dolulukYuzdesi = toplamKapasite > 0 ? Math.Round(mevcutDoluluk / toplamKapasite * 100, 1) : 0;

        int kritikKalemSayisi = grupToplamlari.Count(kv =>
            malzemeler.TryGetValue(kv.Key.MalzemeId, out var m) && kv.Value < m.KritikEsik);

        int sktEsik = DepoKonfigurasyon.Instance.SktUyariGunEsigi;
        int sktYakinSayisi = partiler.Count(p =>
            p.SonKullanmaTarihi.HasValue && (p.SonKullanmaTarihi.Value.Date - DateTime.Today).Days <= sktEsik);

        int yoldaSayisi = sevkiyatlar.Count(s => s.Durum == SevkiyatDurumu.Yolda);
        int hazirlaniyorSayisi = sevkiyatlar.Count(s => s.Durum == SevkiyatDurumu.Hazirlaniyor);

        var kpis = new List<KpiOzetDto>
        {
            new("toplam-stok", "Toplam Stok", $"{toplamStok:N0} Koli", $"Depo Doluluğu: %{dolulukYuzdesi} (m³)", "blue"),
            new("kritik-urun", "Kritik Seviyedeki Ürünler", $"{kritikKalemSayisi} Kalem", "Kritik eşik altında acil ikmal", "red"),
            new("skt-yakin", $"SKT < {sktEsik} Gün Ürünler", $"{sktYakinSayisi} Parti", "FEFO öncelikli çıkış önerilir", "orange"),
            new("aktif-sevkiyat", "Aktif Sevkiyatlar", $"{yoldaSayisi + hazirlaniyorSayisi} Araç", $"{yoldaSayisi} Yolda • {hazirlaniyorSayisi} Hazırlanıyor", "emerald")
        };

        var ozetKayitlar = new List<DashboardHareketDto>();
        foreach (var svk in sevkiyatlar.Take(3))
        {
            talepler.TryGetValue(svk.TalepId, out var tlp);
            Malzeme? malzeme = tlp is not null && malzemeler.TryGetValue(tlp.MalzemeId, out var m) ? m : null;
            ozetKayitlar.Add(new DashboardHareketDto(
                $"SVK-{svk.Id}",
                malzeme?.MalzemeAdi ?? $"Talep #{svk.TalepId}",
                tlp?.TalepEdenBolge ?? svk.AracPlaka,
                tlp is not null ? $"{tlp.IstenenMiktar} Koli" : "-",
                malzeme?.Kategori.ToString() ?? "Lojistik",
                svk.Durum.ToString()));
        }

        foreach (var p in partiler.OrderBy(p => p.SonKullanmaTarihi ?? DateTime.MaxValue).Take(2))
        {
            malzemeler.TryGetValue(p.MalzemeId, out var m);
            bool grupKritikMi = m is not null &&
                                grupToplamlari.GetValueOrDefault((p.DepoId, p.MalzemeId), p.Miktar) < m.KritikEsik;
            string durum = p.SonKullanmaTarihi.HasValue && (p.SonKullanmaTarihi.Value.Date - DateTime.Today).Days <= sktEsik
                ? $"SKT < {Math.Max(0, (p.SonKullanmaTarihi.Value.Date - DateTime.Today).Days)} Gün"
                : (grupKritikMi ? "KRİTİK" : "Stokta Uygun");

            ozetKayitlar.Add(new DashboardHareketDto(
                $"PRT-{p.Id}",
                m?.MalzemeAdi ?? $"Malzeme #{p.MalzemeId}",
                $"Raf {p.RafKodu}",
                $"{p.Miktar} Koli",
                m?.Kategori.ToString() ?? "-",
                durum));
        }

        var uyarilar = anlikUyarilar
            .Select(u => new CanliUyariDto(
                u.PartiId,
                u.Seviye,
                u.Mesaj,
                $"Parti #PRT-{u.PartiId}",
                "Canlı"))
            .ToList();

        return new DashboardVeriDto(
            kpis,
            ozetKayitlar,
            uyarilar,
            depolar.Select(d => new DepoOzetDto(d.Id, d.DepoAdi, d.Sehir, d.ToplamKapasiteM3, d.MevcutDolulukM3)).ToList(),
            malzemeler.Values.Select(m => new MalzemeOzetDto(m.Id, m.Barkod, m.MalzemeAdi, m.Kategori, m.BirimHacim, m.KritikEsik)).ToList());
    }

    public List<StokPartisiDetayDto> StoklariGetir()
    {
        var depolar = _db.Depolar.ToDictionary(d => d.Id);
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        var partiler = _db.StokPartileri.OrderByDescending(p => p.Id).ToList();
        var grupToplamlari = GrupToplamlariOlustur(partiler);

        return partiler.Select(p => PartiDetayOlustur(p, depolar, malzemeler, grupToplamlari)).ToList();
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
        return PartiDetayOlustur(parti, depolar, malzemeler, grupToplamlari);
    }

    public StratejiOnizlemeDto StratejiOnizle(MalzemeKategorisi kategori, int miktar, AciliyetSeviyesi aciliyet)
    {
        var malzemeler = _db.Malzemeler.Where(m => m.Kategori == kategori).ToDictionary(m => m.Id);
        var depolar = _db.Depolar.ToDictionary(d => d.Id);
        var ilgiliPartiler = _db.StokPartileri
            .Where(p => malzemeler.Keys.Contains(p.MalzemeId) && p.Miktar > 0)
            .ToList();
        var grupToplamlari = GrupToplamlariOlustur(ilgiliPartiler);

        var strateji = StokCikisStrategySecici.StratejiGetir(kategori);
        var secilenler = strateji.CikisPartileriniSec(ilgiliPartiler, miktar, aciliyet);

        return new StratejiOnizlemeDto(
            kategori.ToString(),
            strateji.GetType().Name,
            miktar,
            secilenler.Select(p => PartiDetayOlustur(p, depolar, malzemeler, grupToplamlari)).ToList());
    }

    public List<TalepDetayDto> TalepleriGetir()
    {
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        return _db.YardimTalepleri
            .OrderByDescending(t => t.Id)
            .ToList()
            .Select(t => TalepDetayOlustur(t, malzemeler))
            .ToList();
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
        return TalepDetayOlustur(talep, malzemeler);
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
        return TalepDetayOlustur(talep, malzemeler);
    }

    public List<SevkiyatDetayDto> SevkiyatlariGetir()
    {
        var talepler = _db.YardimTalepleri.ToDictionary(t => t.Id);
        return _db.Sevkiyatlar
            .OrderByDescending(s => s.Id)
            .ToList()
            .Select(s =>
            {
                talepler.TryGetValue(s.TalepId, out var t);
                return new SevkiyatDetayDto(
                    s.Id,
                    $"SVK-{s.Id}",
                    s.TalepId,
                    $"TLP-{s.TalepId}",
                    t?.TalepEdenBolge ?? "-",
                    s.AracPlaka,
                    s.AracTipi,
                    s.Durum.ToString(),
                    s.OlusturmaTarihi);
            })
            .ToList();
    }

    public SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum)
    {
        var sevkiyat = _db.Sevkiyatlar.FirstOrDefault(s => s.Id == sevkiyatId)
            ?? throw new KeyNotFoundException($"Sevkiyat #{sevkiyatId} bulunamadı.");

        SevkiyatDurumIlerlet(sevkiyat, hedefDurum);
        _db.SaveChanges();

        var talep = _db.YardimTalepleri.FirstOrDefault(t => t.Id == sevkiyat.TalepId);
        return new SevkiyatDetayDto(
            sevkiyat.Id,
            $"SVK-{sevkiyat.Id}",
            sevkiyat.TalepId,
            $"TLP-{sevkiyat.TalepId}",
            talep?.TalepEdenBolge ?? "-",
            sevkiyat.AracPlaka,
            sevkiyat.AracTipi,
            sevkiyat.Durum.ToString(),
            sevkiyat.OlusturmaTarihi);
    }

    public VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek)
    {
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

    private static Dictionary<(int DepoId, int MalzemeId), int> GrupToplamlariOlustur(
        IEnumerable<StokPartisi> partiler) =>
        partiler
            .GroupBy(p => (p.DepoId, p.MalzemeId))
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Miktar));

    private IReadOnlyList<KritikUyariKaydi> TumStoklariTarayarakUyarilariGuncelle()
    {
        lock (_uyariTaramaKilidi)
        {
            _uyariGozlemcisi.UyarilariTemizle();
            var depolar = _db.Depolar.ToDictionary(d => d.Id);
            var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
            var partiler = _db.StokPartileri.ToList();

            foreach (var parti in partiler)
            {
                if (malzemeler.TryGetValue(parti.MalzemeId, out var malzeme))
                    _stokIzleyici.SktKontrolEt(parti, malzeme);
            }

            foreach (var grup in partiler.GroupBy(p => (p.DepoId, p.MalzemeId)))
            {
                if (!malzemeler.TryGetValue(grup.Key.MalzemeId, out var malzeme))
                    continue;

                var temsilParti = grup.OrderBy(p => p.Id).First();
                int toplam = grup.Sum(p => p.Miktar);
                string depoAdi = depolar.TryGetValue(grup.Key.DepoId, out var depo)
                    ? depo.DepoAdi
                    : $"Depo #{grup.Key.DepoId}";
                _stokIzleyici.KritikStokKontrolEt(temsilParti, malzeme, toplam, depoAdi);
            }

            return _uyariGozlemcisi.Uyarilar;
        }
    }

    private static StokPartisiDetayDto PartiDetayOlustur(
        StokPartisi p,
        IReadOnlyDictionary<int, Depo> depolar,
        IReadOnlyDictionary<int, Malzeme> malzemeler,
        IReadOnlyDictionary<(int DepoId, int MalzemeId), int> grupToplamlari)
    {
        depolar.TryGetValue(p.DepoId, out var depo);
        malzemeler.TryGetValue(p.MalzemeId, out var malzeme);
        int sktEsik = DepoKonfigurasyon.Instance.SktUyariGunEsigi;

        bool kritikMi = malzeme is not null &&
                        grupToplamlari.GetValueOrDefault((p.DepoId, p.MalzemeId), p.Miktar) < malzeme.KritikEsik;
        bool sktYakinMi = p.SonKullanmaTarihi.HasValue &&
                          (p.SonKullanmaTarihi.Value.Date - DateTime.Today).Days <= sktEsik;

        return new StokPartisiDetayDto(
            p.Id,
            $"PRT-{p.Id}",
            p.DepoId,
            depo?.DepoAdi ?? $"Depo #{p.DepoId}",
            p.MalzemeId,
            malzeme?.Barkod ?? "-",
            malzeme?.MalzemeAdi ?? $"Malzeme #{p.MalzemeId}",
            malzeme?.Kategori.ToString() ?? "-",
            p.Miktar,
            malzeme?.BirimHacim ?? 0.1,
            malzeme?.KritikEsik ?? 50,
            p.RafKodu,
            p.GirisTarihi,
            p.SonKullanmaTarihi,
            kritikMi,
            sktYakinMi);
    }

    private TalepDetayDto TalepDetayOlustur(
        YardimTalebi t,
        IReadOnlyDictionary<int, Malzeme> malzemeler)
    {
        malzemeler.TryGetValue(t.MalzemeId, out var malzeme);
        t.MalzemeKategorisi = malzeme?.Kategori;

        var iz = new List<ZincirAdimi>();
        _onayZinciri.YetkiliMakamiBelirle(t, iz);
        var zincirIzi = iz
            .Select(a => new ZincirAdimDto(a.Rol.ToString(), a.Karar, a.Gerekce))
            .ToList();

        return new TalepDetayDto(
            t.Id,
            $"TLP-{t.Id}",
            t.TalepEdenBolge,
            t.MalzemeId,
            malzeme?.MalzemeAdi ?? $"Malzeme #{t.MalzemeId}",
            malzeme?.Kategori.ToString() ?? "-",
            t.IstenenMiktar,
            t.AciliyetSeviyesi.ToString(),
            t.OnayDurumu.ToString(),
            t.OnaylayanRol?.ToString() ?? "-",
            t.TalepTarihi,
            t.GerekenOnayRolu?.ToString() ?? "-",
            t.OnaylayanKullaniciAdi ?? "-",
            t.KararTarihi,
            zincirIzi);
    }
}
