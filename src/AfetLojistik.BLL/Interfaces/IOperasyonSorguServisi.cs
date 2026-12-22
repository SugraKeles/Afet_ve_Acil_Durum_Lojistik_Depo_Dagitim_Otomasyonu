using AfetLojistik.BLL.DTOs;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Salt okuma operasyon sorgularının sözleşmesi (komut/sorgu ayrımı - SRP).
/// </summary>
/// <remarks>
/// DESEN: Facade (Sorgu Tarafı Sözleşmesi)
/// NEDEN: Dashboard ve listeleme sorgularını komut arayüzünden ayırarak arayüz kirliliğini önler.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI); DashboardController; StokController; TaleplerController; SevkiyatlarController.
/// İLKE: ISP, SRP, DIP.
/// </remarks>
public interface IOperasyonSorguServisi
{
    DashboardVeriDto DashboardGetir();
    List<StokPartisiDetayDto> StoklariGetir();
    StratejiOnizlemeDto StratejiOnizle(MalzemeKategorisi kategori, int miktar, AciliyetSeviyesi aciliyet);
    List<TalepDetayDto> TalepleriGetir();
    List<SevkiyatDetayDto> SevkiyatlariGetir();
    List<StokPartisi> KritikUyarilariGetir();
}
