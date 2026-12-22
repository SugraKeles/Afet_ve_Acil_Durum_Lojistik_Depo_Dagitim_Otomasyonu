using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Models;
using Microsoft.Extensions.Logging;

namespace AfetLojistik.BLL.Patterns.Observer;

/// <summary>
/// Observer Deseni (ikinci Concrete Observer): Yayınlanan stok uyarılarını uygulama günlüğüne (log) yazar.
/// StokIzleyici'de hiçbir değişiklik yapılmadan abone listesine eklenmiştir (SOLID: OCP).
/// </summary>
/// <remarks>
/// DESEN: Observer (ConcreteObserver)
/// NEDEN: Komutlardan gelen uyarıların, ekrandaki listeden bağımsız olarak günlükte de iz bırakmasını sağlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI kaydı ve abonelik).
/// İLKE: SRP, OCP.
/// </remarks>
public class StokUyariGunlukGozlemcisi : IStokGozlemci
{
    private readonly ILogger<StokUyariGunlukGozlemcisi> _logger;
    private readonly HashSet<(int PartiId, string Mesaj)> _yazilanlar = [];
    private readonly object _kilit = new();

    public StokUyariGunlukGozlemcisi(ILogger<StokUyariGunlukGozlemcisi> logger)
    {
        _logger = logger;
    }

    public void Guncelle(string uyariMesaji, StokPartisi parti)
    {
        // Panel her yenilendiğinde aynı uyarı tekrar yayınlanır; günlüğe yalnızca ilk kez yazılır.
        bool ilkKez;
        lock (_kilit)
        {
            ilkKez = _yazilanlar.Add((parti.Id, uyariMesaji));
        }

        if (ilkKez)
            _logger.LogWarning("Stok uyarısı (Parti #{PartiId}): {Mesaj}", parti.Id, uyariMesaji);
    }
}
