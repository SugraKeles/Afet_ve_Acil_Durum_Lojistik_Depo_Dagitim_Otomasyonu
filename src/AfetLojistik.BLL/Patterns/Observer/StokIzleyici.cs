using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Observer;

/// <summary>
/// Observer Deseni (Subject): Stok ekleme veya düşüm sonrasında kritik eşik ve SKT sınırını
/// denetleyerek kayıtlı tüm gözlemcilere anlık bildirim gönderir (SOLID: OCP &amp; DIP).
/// </summary>
public class StokIzleyici : IStokSubject
{
    private readonly List<IStokGozlemci> _gozlemciler = [];

    public void AboneEkle(IStokGozlemci gozlemci)
    {
        if (!_gozlemciler.Contains(gozlemci))
            _gozlemciler.Add(gozlemci);
    }

    public void AboneCikar(IStokGozlemci gozlemci)
    {
        _gozlemciler.Remove(gozlemci);
    }

    public void Bildir(string uyariMesaji, StokPartisi parti)
    {
        // Abone olan tüm gözlemci panellere olayı eşzamanlı yayınlar.
        foreach (var gozlemci in _gozlemciler)
            gozlemci.Guncelle(uyariMesaji, parti);
    }

    public void StokKontrolEt(StokPartisi parti, Malzeme malzeme)
    {
        int sktEsikGun = DepoKonfigurasyon.Instance.SktUyariGunEsigi;

        if (parti.Miktar < malzeme.KritikEsik)
        {
            Bildir(
                $"[KRİTİK] {malzeme.MalzemeAdi} — Stok: {parti.Miktar} Koli (Eşik: {malzeme.KritikEsik}) | Raf {parti.RafKodu}",
                parti);
        }

        if (parti.SonKullanmaTarihi.HasValue)
        {
            int kalanGun = (parti.SonKullanmaTarihi.Value.Date - DateTime.Today).Days;
            if (kalanGun <= sktEsikGun)
            {
                string gunMetni = kalanGun <= 0 ? "SKT DOLDU" : $"SKT < {kalanGun} GÜN";
                Bildir(
                    $"[{gunMetni}] {malzeme.MalzemeAdi} Parti #PRT-{parti.Id} — Raf {parti.RafKodu} (FEFO önceliği)",
                    parti);
            }
        }
    }
}
