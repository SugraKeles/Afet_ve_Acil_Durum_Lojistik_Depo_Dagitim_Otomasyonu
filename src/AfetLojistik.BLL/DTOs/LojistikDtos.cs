using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.DTOs;

public sealed record KpiOzetDto(string Id, string Baslik, string Deger, string AltBilgi, string Renk);

public sealed record DashboardHareketDto(
    string Kod,
    string Malzeme,
    string Konum,
    string Miktar,
    string Kategori,
    string Durum);

public sealed record CanliUyariDto(
    int PartiId,
    string Seviye,
    string Baslik,
    string Detay,
    string Zaman);

public sealed record DepoOzetDto(
    int Id,
    string DepoAdi,
    string Sehir,
    double ToplamKapasiteM3,
    double MevcutDolulukM3);

public sealed record MalzemeOzetDto(
    int Id,
    string Barkod,
    string MalzemeAdi,
    MalzemeKategorisi Kategori,
    double BirimHacim,
    int KritikEsik);

public sealed record DashboardVeriDto(
    List<KpiOzetDto> Kpis,
    List<DashboardHareketDto> OzetKayitlar,
    List<CanliUyariDto> KritikUyarilar,
    List<DepoOzetDto> Depolar,
    List<MalzemeOzetDto> Malzemeler);

public sealed record StokPartisiDetayDto(
    int Id,
    string PartiKodu,
    int DepoId,
    string DepoAdi,
    int MalzemeId,
    string Barkod,
    string MalzemeAdi,
    string Kategori,
    int Miktar,
    double BirimHacim,
    int KritikEsik,
    string RafKodu,
    DateTime GirisTarihi,
    DateTime? SonKullanmaTarihi,
    bool KritikMi,
    bool SktYakinMi);

public sealed record StokGirisIstekDto(
    string Barkod,
    string MalzemeAdi,
    MalzemeKategorisi Kategori,
    int DepoId,
    int Miktar,
    double BirimHacim,
    int KritikEsik,
    string RafKodu,
    DateTime? SonKullanmaTarihi);

public sealed record StratejiOnizlemeDto(
    string Kategori,
    string SecilenStrateji,
    int TalepEdilenMiktar,
    List<StokPartisiDetayDto> SecilenPartiler);

public sealed record ZincirAdimDto(string Rol, string Karar, string Gerekce);

public sealed record TalepDetayDto(
    int Id,
    string TalepKodu,
    string TalepEdenBolge,
    int MalzemeId,
    string MalzemeAdi,
    string Kategori,
    int IstenenMiktar,
    string AciliyetSeviyesi,
    string OnayDurumu,
    string OnaylayanRol,
    DateTime TalepTarihi,
    string GerekenOnayRolu,
    string OnaylayanKullanici,
    DateTime? KararTarihi,
    List<ZincirAdimDto> ZincirIzi);

public sealed record TalepOlusturIstekDto(
    string TalepEdenBolge,
    int MalzemeId,
    int IstenenMiktar,
    AciliyetSeviyesi AciliyetSeviyesi);

public sealed record TalepDurumGuncelleDto(OnayDurumu OnayDurumu);

public sealed record SevkiyatDetayDto(
    int Id,
    string SevkiyatKodu,
    int TalepId,
    string TalepKodu,
    string HedefBolge,
    string AracPlaka,
    string AracTipi,
    string Durum,
    DateTime OlusturmaTarihi);

public sealed record SevkiyatOlusturIstekDto(
    int TalepId,
    int DepoId,
    string AracPlaka,
    string AracTipi,
    double AracKapasiteM3,
    bool SogukZincirGerekli);

public sealed record SevkiyatDurumGuncelleDto(SevkiyatDurumu HedefDurum);

public sealed record VeriAktarimIstekDto(
    string KaynakFormat,
    string VeriTuru,
    string Icerik);

public sealed record VeriAktarimSatirHatasiDto(
    int SatirNo,
    string HamVeri,
    string Neden);

public sealed record VeriAktarimSonucDto(
    string KaynakFormat,
    string VeriTuru,
    int AktarilanKayitSayisi,
    string Mesaj,
    int ReddedilenSatirSayisi,
    List<VeriAktarimSatirHatasiDto> Hatalar);
