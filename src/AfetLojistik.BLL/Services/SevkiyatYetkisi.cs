using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Sevkiyat durum geçişlerinde rol yetkisi kuralı. Kural iş katmanında durur; denetleyici yalnızca sorar.
/// </summary>
/// <remarks>
/// KULLANIM YERİ: SevkiyatlarController.DurumGuncelle.
/// İLKE: SRP, katmanlı mimari (iş kuralı sunum katmanında değil).
/// </remarks>
public static class SevkiyatYetkisi
{
    public static bool DurumDegistirebilir(KullaniciRolu rol, SevkiyatDurumu hedefDurum) => hedefDurum switch
    {
        SevkiyatDurumu.Yolda => rol is KullaniciRolu.Operator
            or KullaniciRolu.DepoMuduru
            or KullaniciRolu.AfetKoordinatoru,
        SevkiyatDurumu.TeslimEdildi => rol is KullaniciRolu.SahaSorumlusu
            or KullaniciRolu.AfetKoordinatoru,
        _ => false
    };
}
