using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Talep onay hiyerarşisindeki rol sıralamasını ve karar yetkisi kontrolünü tek yerde tutar.
/// </summary>
public static class OnayYetkisi
{
    public static int Sira(KullaniciRolu rol) => rol switch
    {
        KullaniciRolu.SahaSorumlusu => 1,
        KullaniciRolu.DepoMuduru => 2,
        KullaniciRolu.AfetKoordinatoru => 3,
        _ => 0
    };

    public static bool KararVerebilir(KullaniciRolu karar, KullaniciRolu gereken)
        => Sira(karar) > 0 && Sira(karar) >= Sira(gereken);

    public static string RolEtiketi(KullaniciRolu rol) => rol switch
    {
        KullaniciRolu.SahaSorumlusu => "Saha Sorumlusu",
        KullaniciRolu.DepoMuduru => "Depo Müdürü",
        KullaniciRolu.AfetKoordinatoru => "Afet Bölge Koordinatörü",
        KullaniciRolu.Operator => "Depo Operatörü",
        _ => rol.ToString()
    };
}
