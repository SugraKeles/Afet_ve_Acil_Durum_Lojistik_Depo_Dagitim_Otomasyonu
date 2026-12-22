using AfetLojistik.BLL.DTOs;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Facade Deseni: Komut (yazma/koordinasyon) işlemlerini tek giriş kapısı arkasında toplar.
/// Salt okuma sorguları IOperasyonSorguServisi sözleşmesindedir (SOLID: SRP &amp; DIP).
/// </summary>
/// <remarks>
/// DESEN: Facade (Komut Tarafı Sözleşmesi)
/// NEDEN: API Controller'larının yalnızca yazma operasyonlarına bağımlı kalmasını sağlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI); StokController; TaleplerController; SevkiyatlarController; VeriAktarimController; OperasyonSorguServisiTests.
/// İLKE: DIP, SRP, ISP.
/// </remarks>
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
    StokPartisiDetayDto YeniStokPartisiEkle(StokGirisIstekDto istek);
    TalepDetayDto TalepOlustur(TalepOlusturIstekDto istek);
    TalepDetayDto TalepDurumGuncelle(
        int talepId,
        OnayDurumu yeniDurum,
        KullaniciRolu kararVerenRol,
        string kararVerenKullanici);
    SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum);
    VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek);
}
