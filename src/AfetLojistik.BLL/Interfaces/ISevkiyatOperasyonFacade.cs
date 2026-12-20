using AfetLojistik.BLL.DTOs;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Facade Deseni: UI/API katmanının stok, talep onay, sevkiyat ve veri aktarımı operasyonlarını
/// tek bir giriş kapısı üzerinden çağırmasını sağlayan sözleşme (SOLID: DIP).
/// </summary>
public interface ISevkiyatOperasyonFacade
{
    SevkiyatPaketi SevkiyatOlustur(
        int talepId,
        int depoId,
        string aracPlaka,
        string aracTipi,
        double aracKapasiteM3,
        bool sogukZincirGerekli);

    void StokGirisYap(StokPartisi parti);
    OnayDurumu TalepDegerlendir(YardimTalebi talep);
    void SevkiyatDurumIlerlet(Sevkiyat sevkiyat, SevkiyatDurumu hedefDurum);
    List<StokPartisi> KritikUyarilariGetir();
    void HariciVeriAktar(string dosyaYolu, string kaynakTipi);

    DashboardVeriDto DashboardGetir();
    List<StokPartisiDetayDto> StoklariGetir();
    StokPartisiDetayDto YeniStokPartisiEkle(StokGirisIstekDto istek);
    StratejiOnizlemeDto StratejiOnizle(MalzemeKategorisi kategori, int miktar, AciliyetSeviyesi aciliyet);
    List<TalepDetayDto> TalepleriGetir();
    TalepDetayDto TalepOlustur(TalepOlusturIstekDto istek);
    TalepDetayDto TalepDurumGuncelle(
        int talepId,
        OnayDurumu yeniDurum,
        KullaniciRolu kararVerenRol,
        string kararVerenKullanici);
    List<SevkiyatDetayDto> SevkiyatlariGetir();
    SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum);
    VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek);
}
