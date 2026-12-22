using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Observer;

/// <summary>
/// Gözlemci tarafından yakalanan kritik stok / SKT uyarı kaydı.
/// </summary>
public sealed record KritikUyariKaydi(
    int PartiId,
    int MalzemeId,
    string Seviye,
    string Mesaj,
    DateTime OlusturmaZamani);

/// <summary>
/// Observer Deseni (Concrete Observer): StokIzleyici'den gelen kritik stok ve SKT uyarılarını
/// thread-safe biçimde canlı uyarı listesinde toplar (SOLID: SRP).
/// </summary>
/// <remarks>
/// DESEN: Observer (ConcreteObserver)
/// NEDEN: StokIzleyici'den gelen uyarıları tekilleştirip thread-safe biçimde Dashboard ve sorgular için saklar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: Singleton); SevkiyatOperasyonFacade (abone kaydı); OperasyonSorguServisi (abone kaydı ve okuma); StokKritikTests ve diğer Facade testleri.
/// İLKE: SRP (uyarı saklama ve tekilleştirme bildirim üretiminden ayrıdır).
/// </remarks>
public class KritikUyariGozlemcisi : IStokGozlemci
{
    private readonly object _kilit = new();
    private readonly List<KritikUyariKaydi> _uyarilar = [];

    public IReadOnlyList<KritikUyariKaydi> Uyarilar
    {
        get
        {
            lock (_kilit)
            {
                return _uyarilar.ToList();
            }
        }
    }

    public void UyarilariTemizle()
    {
        lock (_kilit)
        {
            _uyarilar.Clear();
        }
    }

    public void Guncelle(string uyariMesaji, StokPartisi parti)
    {
        // Uyarı seviyesi yalnızca mesaj başındaki kesin etiketten belirlenir.
        string seviye = uyariMesaji.StartsWith("[KRİTİK]", StringComparison.Ordinal)
            ? "KRİTİK"
            : "SKT UYARISI";

        lock (_kilit)
        {
            bool zatenVar = _uyarilar.Any(u => u.PartiId == parti.Id && u.Mesaj == uyariMesaji);
            if (!zatenVar)
            {
                _uyarilar.Add(new KritikUyariKaydi(
                    parti.Id,
                    parti.MalzemeId,
                    seviye,
                    uyariMesaji,
                    DateTime.Now));
            }
        }
    }
}
