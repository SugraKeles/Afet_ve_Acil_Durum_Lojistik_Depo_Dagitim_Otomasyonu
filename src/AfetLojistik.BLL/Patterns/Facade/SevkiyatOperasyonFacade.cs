using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Services;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Facade;

/// <summary>
/// Facade Deseni: Yazma işlemlerinin tek giriş kapısıdır. İş kurallarını kendisi yazmaz; isteği ilgili
/// alt sisteme (sevkiyat, stok, talep, veri aktarımı servisleri) iletir. Salt okuma sorguları
/// OperasyonSorguServisi'ndedir.
/// </summary>
/// <remarks>
/// DESEN: Facade (Komut Tarafı)
/// NEDEN: Controller katmanı tek arayüz tanır; alt servisleri ve arkalarındaki desenleri (Strategy, Builder, State, Chain, Observer, Adapter) bilmez.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: ISevkiyatOperasyonFacade); StokController.Post; TaleplerController.Post, DurumGuncelle; SevkiyatlarController.Post, DurumGuncelle; VeriAktarimController.Post; Facade test sınıfları.
/// İLKE: SRP (yalnızca yönlendirir), DIP (denetleyiciler somut sınıfa değil ISevkiyatOperasyonFacade arayüzüne bağımlıdır).
/// </remarks>
public class SevkiyatOperasyonFacade : ISevkiyatOperasyonFacade
{
    private readonly SevkiyatKomutServisi _sevkiyatServisi;
    private readonly StokKomutServisi _stokServisi;
    private readonly TalepKomutServisi _talepServisi;
    private readonly VeriAktarimServisi _veriAktarimServisi;

    public SevkiyatOperasyonFacade(
        SevkiyatKomutServisi sevkiyatServisi,
        StokKomutServisi stokServisi,
        TalepKomutServisi talepServisi,
        VeriAktarimServisi veriAktarimServisi)
    {
        _sevkiyatServisi = sevkiyatServisi;
        _stokServisi = stokServisi;
        _talepServisi = talepServisi;
        _veriAktarimServisi = veriAktarimServisi;
    }

    public SevkiyatPaketi SevkiyatOlustur(
        int talepId,
        int depoId,
        string aracPlaka,
        string aracTipi,
        double aracKapasiteM3,
        bool sogukZincirGerekli) =>
        _sevkiyatServisi.SevkiyatOlustur(talepId, depoId, aracPlaka, aracTipi, aracKapasiteM3, sogukZincirGerekli);

    public SevkiyatDetayDto SevkiyatDurumGuncelle(int sevkiyatId, SevkiyatDurumu hedefDurum) =>
        _sevkiyatServisi.SevkiyatDurumGuncelle(sevkiyatId, hedefDurum);

    public StokPartisiDetayDto YeniStokPartisiEkle(StokGirisIstekDto istek) =>
        _stokServisi.YeniStokPartisiEkle(istek);

    public TalepDetayDto TalepOlustur(TalepOlusturIstekDto istek) =>
        _talepServisi.TalepOlustur(istek);

    public TalepDetayDto TalepDurumGuncelle(
        int talepId,
        OnayDurumu yeniDurum,
        KullaniciRolu kararVerenRol,
        string kararVerenKullanici) =>
        _talepServisi.TalepDurumGuncelle(talepId, yeniDurum, kararVerenRol, kararVerenKullanici);

    public VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek) =>
        _veriAktarimServisi.HariciVeriIceAktar(istek);
}
