using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Stok hareketinden sonra (depo, malzeme) toplamını hesaplayıp kritik stok kontrolünü tetikleyen ortak yardımcı.
/// </summary>
/// <remarks>
/// NEDEN: Stok girişi ve sevkiyat aynı kontrolü yapar; kod tek yerde durur (DRY).
/// KULLANIM YERİ: StokKomutServisi.StokGirisYap; SevkiyatKomutServisi.SevkiyatOlustur.
/// </remarks>
internal static class StokDenetimi
{
    internal static int DepoMalzemeToplami(this AfetLojistikDbContext db, int depoId, int malzemeId) =>
        db.StokPartileri
            .Where(p => p.DepoId == depoId && p.MalzemeId == malzemeId)
            .Sum(p => p.Miktar);

    internal static void KritikStokDenetle(
        this StokIzleyici izleyici,
        AfetLojistikDbContext db,
        Malzeme malzeme,
        Depo depo,
        StokPartisi yedekParti)
    {
        // Uyarı, grubun en eski parti kaydı üzerinden yayınlanır (aynı grup için tek uyarı).
        var temsilParti = db.StokPartileri
            .Where(p => p.DepoId == depo.Id && p.MalzemeId == malzeme.Id)
            .OrderBy(p => p.Id)
            .FirstOrDefault() ?? yedekParti;

        izleyici.KritikStokKontrolEt(temsilParti, malzeme, db.DepoMalzemeToplami(depo.Id, malzeme.Id), depo.DepoAdi);
    }
}
