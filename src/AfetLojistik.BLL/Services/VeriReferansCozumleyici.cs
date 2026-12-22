using AfetLojistik.BLL.Interfaces;
using AfetLojistik.DAL.Context;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Malzeme ve depo referanslarını tek sorguyla belleğe alıp satır bazlı çözümleme sağlar.
/// </summary>
public sealed class VeriReferansCozumleyici : IVeriReferansCozumleyici
{
    private readonly Dictionary<string, int> _barkoddanMalzemeId = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _adVeyaSehirdenDepoId = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<int> _malzemeIdleri = [];
    private readonly HashSet<int> _depoIdleri = [];

    public VeriReferansCozumleyici(AfetLojistikDbContext db)
    {
        foreach (var malzeme in db.Malzemeler.Select(m => new { m.Id, m.Barkod }).ToList())
        {
            _malzemeIdleri.Add(malzeme.Id);
            if (!string.IsNullOrWhiteSpace(malzeme.Barkod))
                _barkoddanMalzemeId.TryAdd(malzeme.Barkod.Trim(), malzeme.Id);
        }

        foreach (var depo in db.Depolar.Select(d => new { d.Id, d.DepoAdi, d.Sehir }).ToList())
        {
            _depoIdleri.Add(depo.Id);
            if (!string.IsNullOrWhiteSpace(depo.DepoAdi))
                _adVeyaSehirdenDepoId.TryAdd(depo.DepoAdi.Trim(), depo.Id);
            if (!string.IsNullOrWhiteSpace(depo.Sehir))
                _adVeyaSehirdenDepoId.TryAdd(depo.Sehir.Trim(), depo.Id);
        }
    }

    public int? MalzemeIdBulBarkod(string barkod)
    {
        if (string.IsNullOrWhiteSpace(barkod))
            return null;

        return _barkoddanMalzemeId.TryGetValue(barkod.Trim(), out int id) ? id : null;
    }

    public int? DepoIdBul(string depoAdiVeyaSehir)
    {
        if (string.IsNullOrWhiteSpace(depoAdiVeyaSehir))
            return null;

        return _adVeyaSehirdenDepoId.TryGetValue(depoAdiVeyaSehir.Trim(), out int id) ? id : null;
    }

    public bool MalzemeVarMi(int id) => _malzemeIdleri.Contains(id);

    public bool DepoVarMi(int id) => _depoIdleri.Contains(id);
}
