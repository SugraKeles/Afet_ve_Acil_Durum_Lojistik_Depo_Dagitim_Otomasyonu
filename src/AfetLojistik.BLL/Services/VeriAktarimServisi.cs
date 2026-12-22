using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Patterns.Adapter;
using AfetLojistik.DAL.Context;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Kurum verisi aktarımı: biçime uygun adaptörü seçer, dönüşen kayıtları stok veya talep servisine iletir.
/// </summary>
/// <remarks>
/// DESEN: Facade alt sistemi; Adapter istemcisi.
/// KULLANIM YERİ: SevkiyatOperasyonFacade.HariciVeriIceAktar.
/// İLKE: SRP (yalnızca dış veri aktarım akışından sorumludur).
/// </remarks>
public class VeriAktarimServisi
{
    private readonly AfetLojistikDbContext _db;
    private readonly StokKomutServisi _stokServisi;
    private readonly TalepKomutServisi _talepServisi;

    public VeriAktarimServisi(
        AfetLojistikDbContext db,
        StokKomutServisi stokServisi,
        TalepKomutServisi talepServisi)
    {
        _db = db;
        _stokServisi = stokServisi;
        _talepServisi = talepServisi;
    }

    public VeriAktarimSonucDto HariciVeriIceAktar(VeriAktarimIstekDto istek)
    {
        // [Adapter] Kaynak kurum biçimine göre AFAD/Kızılay/Belediye adaptörü seçilir.
        var adapter = VeriAktarimAdapterSecici.AdapterGetir(istek.KaynakFormat);
        var cozumleyici = new VeriReferansCozumleyici(_db);

        return istek.VeriTuru.Equals("YardimTalepleri", StringComparison.OrdinalIgnoreCase)
            ? TalepleriAktar(istek, adapter.TalepleriDonustur(istek.Icerik, cozumleyici))
            : StoklariAktar(istek, adapter.StokPartileriniDonustur(istek.Icerik, cozumleyici));
    }

    private VeriAktarimSonucDto TalepleriAktar(
        VeriAktarimIstekDto istek,
        AktarimSonucu<YardimTalebi> donusum)
    {
        foreach (var kayit in donusum.Kayitlar)
        {
            _talepServisi.TalepDegerlendir(kayit.Veri);
            _db.YardimTalepleri.Add(kayit.Veri);
        }
        if (donusum.Kayitlar.Count > 0)
            _db.SaveChanges();

        int eklenen = donusum.Kayitlar.Count;
        int reddedilen = donusum.Hatalar.Count;
        string mesaj = reddedilen == 0
            ? $"{eklenen} adet saha talebi Adapter ile dönüştürülüp onay zincirine alındı (yetkili makama yönlendirildi)."
            : $"{eklenen} kayıt aktarıldı, {reddedilen} satır reddedildi (ayrıntılar hata listesinde).";

        return SonucOlustur(istek, eklenen, mesaj, donusum.Hatalar);
    }

    private VeriAktarimSonucDto StoklariAktar(
        VeriAktarimIstekDto istek,
        AktarimSonucu<StokPartisi> donusum)
    {
        var hatalar = new List<AktarimSatirHatasi>(donusum.Hatalar);
        int eklenen = 0;

        foreach (var kayit in donusum.Kayitlar)
        {
            try
            {
                _stokServisi.StokGirisYap(kayit.Veri);
                eklenen++;
            }
            catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
            {
                hatalar.Add(new AktarimSatirHatasi(kayit.SatirNo, kayit.HamVeri, ex.Message));
            }
        }

        string mesaj = hatalar.Count == 0
            ? $"{eklenen} adet stok partisi Adapter ile dönüştürülüp depoya eklendi."
            : $"{eklenen} kayıt aktarıldı, {hatalar.Count} satır reddedildi (ayrıntılar hata listesinde).";

        return SonucOlustur(istek, eklenen, mesaj, hatalar);
    }

    private static VeriAktarimSonucDto SonucOlustur(
        VeriAktarimIstekDto istek,
        int eklenen,
        string mesaj,
        IEnumerable<AktarimSatirHatasi> hatalar)
    {
        var siraliHatalar = hatalar
            .OrderBy(h => h.SatirNo)
            .Select(h => new VeriAktarimSatirHatasiDto(h.SatirNo, h.HamVeri, h.Neden))
            .ToList();

        return new VeriAktarimSonucDto(
            istek.KaynakFormat,
            istek.VeriTuru,
            eklenen,
            mesaj,
            siraliHatalar.Count,
            siraliHatalar);
    }
}
