namespace AfetLojistik.BLL.Configuration;

/// <summary>
/// Singleton Deseni: Aktif depo kapasite ve kritik eşik ayarlarını uygulama boyunca
/// thread-safe biçimde yöneten yapılandırma sınıfı iskeleti.
/// </summary>
public sealed class DepoKonfigurasyon
{
    private static readonly Lazy<DepoKonfigurasyon> _instance =
        new(() => new DepoKonfigurasyon());

    public static DepoKonfigurasyon Instance => _instance.Value;

    public int AktifDepoId { get; set; } = 1;
    public double MaksimumDepoKapasiteM3 { get; set; } = 5000.0;
    public int SktUyariGunEsigi { get; set; } = 7;
    public int VarsayilanKritikStokEsigi { get; set; } = 50;

    private DepoKonfigurasyon()
    {
        // Adım 3: Yapılandırma ayarları başlangıç yüklemesi burada yapılacaktır.
    }
}
