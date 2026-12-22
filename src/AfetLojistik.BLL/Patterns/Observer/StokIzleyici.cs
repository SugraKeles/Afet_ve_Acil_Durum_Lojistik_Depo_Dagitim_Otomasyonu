using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Singleton;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Patterns.Observer;

/// <summary>
/// Observer Deseni (Subject): Stok ekleme veya düşüm sonrasında depo bazlı kritik eşik ve parti bazlı SKT
/// sınırını denetleyerek kayıtlı tüm gözlemcilere thread-safe biçimde bildirim gönderir (SOLID: OCP &amp; DIP).
/// </summary>
/// <remarks>
/// DESEN: Observer (Subject)
/// NEDEN: Depo bazlı kritik stok ve parti bazlı SKT ihlallerini aynı süreçte senkron olarak abone gözlemcilere yayınlar.
/// KULLANIM YERİ: ServiceCollectionExtensions.cs (DI: Singleton); StokKomutServisi.StokGirisYap; SevkiyatKomutServisi.SevkiyatOlustur; OperasyonSorguServisi.TumStoklariTarayarakUyarilariGuncelle; StokKritikTests, OperasyonSorguServisiTests ve diğer Facade testleri.
/// İLKE: OCP, DIP (yeni gözlemci sınıfları StokIzleyici değiştirilmeden abone olabilir).
/// </remarks>
public class StokIzleyici : IStokSubject
{
    private readonly object _kilit = new();
    private readonly List<IStokGozlemci> _gozlemciler = [];

    public void AboneEkle(IStokGozlemci gozlemci)
    {
        lock (_kilit)
        {
            if (!_gozlemciler.Contains(gozlemci))
                _gozlemciler.Add(gozlemci);
        }
    }

    public void AboneCikar(IStokGozlemci gozlemci)
    {
        lock (_kilit)
        {
            _gozlemciler.Remove(gozlemci);
        }
    }

    public void Bildir(string uyariMesaji, StokPartisi parti)
    {
        // [Observer] Gözlemci listesinin kopyası kilit altında alınır, bildirim kilit dışında yapılır.
        IStokGozlemci[] kopya;
        lock (_kilit)
        {
            kopya = [.. _gozlemciler];
        }

        // Abone olan tüm gözlemci panellere kilidin dışında eşzamanlı yayın yapar.
        foreach (var gozlemci in kopya)
            gozlemci.Guncelle(uyariMesaji, parti);
    }

    public void KritikStokKontrolEt(
        StokPartisi temsilParti,
        Malzeme malzeme,
        int depoToplamMiktar,
        string depoAdi)
    {
        if (depoToplamMiktar < malzeme.KritikEsik)
        {
            Bildir(
                $"[KRİTİK] {malzeme.MalzemeAdi} — {depoAdi} toplam stok: {depoToplamMiktar} Koli (Eşik: {malzeme.KritikEsik})",
                temsilParti);
        }
    }

    public void SktKontrolEt(StokPartisi parti, Malzeme malzeme)
    {
        int sktEsikGun = DepoKonfigurasyon.Instance.SktUyariGunEsigi;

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
