using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.BLL.Patterns.Strategy;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Dashboard, stok/talep/sevkiyat listeleri ve strateji önizleme gibi salt okuma sorgularını yürütür.
/// Yazma/komut işlemleri SevkiyatOperasyonFacade'dedir (SRP).
/// </summary>
/// <remarks>
/// DESEN: Facade (Sorgu Tarafı / CQRS-benzeri ayrım)
/// NEDEN: Salt okuma sorgularını komut koordinasyonundan ayırarak Facade sınıfının sorumluluk yükünü azaltır.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: IOperasyonSorguServisi); DashboardController.Get; StokController.Get, StratejiOnizle; TaleplerController.Get; SevkiyatlarController.Get; OperasyonSorguServisiTests; StokKritikTests.
/// İLKE: SRP, ISP (yalnızca okuma gereksinimi olan DashboardController yazma bağımlılığı almaz).
/// </remarks>
public class OperasyonSorguServisi : IOperasyonSorguServisi
{
    private static readonly object _uyariTaramaKilidi = new();

    private readonly AfetLojistikDbContext _db;
    private readonly StokIzleyici _stokIzleyici;
    private readonly KritikUyariGozlemcisi _uyariGozlemcisi;
    private readonly ITalepOnayHandler _onayZinciri;

    public OperasyonSorguServisi(
        AfetLojistikDbContext db,
        StokIzleyici stokIzleyici,
        KritikUyariGozlemcisi uyariGozlemcisi)
    {
        _db = db;
        _stokIzleyici = stokIzleyici;
        _uyariGozlemcisi = uyariGozlemcisi;
        _stokIzleyici.AboneEkle(_uyariGozlemcisi);
        _onayZinciri = TalepOnayZinciriFabrikasi.Olustur();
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
        var grupToplamlari = OperasyonDtoHaritalayici.GrupToplamlariOlustur(partiler);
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
                $"Son tarama {u.OlusturmaZamani:HH:mm:ss}"))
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
        var grupToplamlari = OperasyonDtoHaritalayici.GrupToplamlariOlustur(partiler);

        return partiler
            .Select(p => OperasyonDtoHaritalayici.PartiDetayOlustur(p, depolar, malzemeler, grupToplamlari))
            .ToList();
    }

    public StratejiOnizlemeDto StratejiOnizle(MalzemeKategorisi kategori, int miktar, AciliyetSeviyesi aciliyet)
    {
        var malzemeler = _db.Malzemeler.Where(m => m.Kategori == kategori).ToDictionary(m => m.Id);
        var depolar = _db.Depolar.ToDictionary(d => d.Id);
        var ilgiliPartiler = _db.StokPartileri
            .Where(p => malzemeler.Keys.Contains(p.MalzemeId) && p.Miktar > 0)
            .ToList();
        var grupToplamlari = OperasyonDtoHaritalayici.GrupToplamlariOlustur(ilgiliPartiler);

        // [Strategy] Kategoriye göre önizleme stratejisi seçilir.
        var strateji = StokCikisStrategySecici.StratejiGetir(kategori);
        var secilenler = strateji.CikisPartileriniSec(ilgiliPartiler, miktar, aciliyet);

        return new StratejiOnizlemeDto(
            kategori.ToString(),
            strateji.GetType().Name,
            miktar,
            secilenler
                .Select(p => OperasyonDtoHaritalayici.PartiDetayOlustur(p, depolar, malzemeler, grupToplamlari))
                .ToList());
    }

    public List<TalepDetayDto> TalepleriGetir()
    {
        var malzemeler = _db.Malzemeler.ToDictionary(m => m.Id);
        return _db.YardimTalepleri
            .OrderByDescending(t => t.Id)
            .ToList()
            .Select(t => OperasyonDtoHaritalayici.TalepDetayOlustur(t, malzemeler, _onayZinciri))
            .ToList();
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
                return OperasyonDtoHaritalayici.SevkiyatDetayOlustur(s, t);
            })
            .ToList();
    }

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

            // [Observer] Her (depo, malzeme) grubu için toplam kritik stok kontrolü yayınlanır.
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
}
