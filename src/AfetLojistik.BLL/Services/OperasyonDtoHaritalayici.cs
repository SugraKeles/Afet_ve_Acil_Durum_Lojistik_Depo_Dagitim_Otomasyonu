using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Komut servisleri ve OperasyonSorguServisi arasında paylaşılan DTO dönüştürme ve grup toplamı yardımcıları.
/// </summary>
/// <remarks>
/// DESEN: Ortak DTO Haritalayıcı (yardımcı sınıf)
/// NEDEN: Depo bazlı grup toplamı ve DTO dönüştürme kurallarının komut ve sorgu tarafında kopyalanmasını önler.
/// KULLANIM YERİ: StokKomutServisi; TalepKomutServisi; SevkiyatKomutServisi; OperasyonSorguServisi.
/// İLKE: DRY, SRP.
/// </remarks>
internal static class OperasyonDtoHaritalayici
{
    internal static Dictionary<(int DepoId, int MalzemeId), int> GrupToplamlariOlustur(
        IEnumerable<StokPartisi> partiler) =>
        partiler
            .GroupBy(p => (p.DepoId, p.MalzemeId))
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Miktar));

    internal static StokPartisiDetayDto PartiDetayOlustur(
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
            malzeme?.KritikEsik ?? DepoKonfigurasyon.Instance.VarsayilanKritikStokEsigi,
            p.RafKodu,
            p.GirisTarihi,
            p.SonKullanmaTarihi,
            kritikMi,
            sktYakinMi);
    }

    internal static TalepDetayDto TalepDetayOlustur(
        YardimTalebi t,
        IReadOnlyDictionary<int, Malzeme> malzemeler,
        ITalepOnayHandler zincir)
    {
        malzemeler.TryGetValue(t.MalzemeId, out var malzeme);
        t.MalzemeKategorisi = malzeme?.Kategori;

        var iz = new List<ZincirAdimi>();
        zincir.YetkiliMakamiBelirle(t, iz);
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

    internal static SevkiyatDetayDto SevkiyatDetayOlustur(Sevkiyat s, YardimTalebi? talep) =>
        new(
            s.Id,
            $"SVK-{s.Id}",
            s.TalepId,
            $"TLP-{s.TalepId}",
            talep?.TalepEdenBolge ?? "-",
            s.AracPlaka,
            s.AracTipi,
            s.Durum.ToString(),
            s.OlusturmaTarihi);
}
