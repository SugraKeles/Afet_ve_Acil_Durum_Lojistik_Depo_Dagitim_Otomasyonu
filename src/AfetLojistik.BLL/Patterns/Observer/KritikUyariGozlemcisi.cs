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
/// yakalayarak arayüzün okuyabileceği canlı uyarı listesinde toplar (SOLID: SRP).
/// </summary>
public class KritikUyariGozlemcisi : IStokGozlemci
{
    private readonly List<KritikUyariKaydi> _uyarilar = [];

    public IReadOnlyList<KritikUyariKaydi> Uyarilar => _uyarilar;

    public void UyarilariTemizle() => _uyarilar.Clear();

    public void Guncelle(string uyariMesaji, StokPartisi parti)
    {
        // Mesaj ön ekinden uyarı seviyesini belirleyip tekrarlı bildirimleri önler.
        string seviye = uyariMesaji.Contains("SKT", StringComparison.OrdinalIgnoreCase)
            ? "SKT UYARISI"
            : "KRİTİK";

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
