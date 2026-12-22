namespace AfetLojistik.BLL.Patterns.Singleton;

/// <summary>
/// Singleton Deseni: Uygulama genelindeki depo kapasite limiti ve SKT uyarı eşiği gibi ortak yapılandırmaları
/// thread-safe biçimde tek bir örnekte tutarak tutarsız ayar kopyaları oluşmasını önler (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: Singleton (Tekil Örnek)
/// NEDEN: Depo kapasite limiti ve SKT eşiği gibi uygulama geneli sabitlerin farklı modüllerde tutarsız kopyalarının oluşmasını önler.
/// KULLANIM YERİ: SistemDurumController.GetSaglik; StokIzleyici.SktKontrolEt; OperasyonSorguServisi.DashboardGetir; OperasyonDtoHaritalayici.PartiDetayOlustur; TasarimDesenleriTests.
/// İLKE: SRP (yapılandırma tek merkezde tutulur).
/// </remarks>
public sealed class DepoKonfigurasyon
{
    // Lazy<T> sayesinde ilk erişimde yalnızca bir kez ve thread-safe olarak örneklenir.
    private static readonly Lazy<DepoKonfigurasyon> _instance =
        new(() => new DepoKonfigurasyon());

    public static DepoKonfigurasyon Instance => _instance.Value;

    // Ayarlar salt okunurdur: tekil örneğin durumu çalışma sırasında dışarıdan değiştirilemez.
    public int AktifDepoId { get; } = 1;
    public double MaksimumDepoKapasiteM3 { get; } = 5000.0;
    public int SktUyariGunEsigi { get; } = 7;
    public int VarsayilanKritikStokEsigi { get; } = 50;

    private DepoKonfigurasyon()
    {
    }
}
