using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.DAL.Context;
using AfetLojistik.DAL.Security;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.BLL.Services;

/// <summary>
/// Kullanıcı adı ve şifre doğrulamasını veritabanı ve SifreHasher üzerinden gerçekleştiren servis.
/// </summary>
public class KimlikDogrulamaServisi : IKimlikDogrulamaServisi
{
    private readonly AfetLojistikDbContext _db;

    public KimlikDogrulamaServisi(AfetLojistikDbContext db)
    {
        _db = db;
    }

    public KullaniciOturumDto? KullaniciDogrula(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            return null;

        string aranan = kullaniciAdi.Trim().ToLowerInvariant();

        var kullanici = _db.Kullanicilar
            .AsNoTracking()
            .FirstOrDefault(k => k.KullaniciAdi.ToLower() == aranan);

        if (kullanici is null)
            return null;

        if (!SifreHasher.Dogrula(sifre, kullanici.Sifre))
            return null;

        return new KullaniciOturumDto(
            kullanici.Id,
            kullanici.AdSoyad,
            kullanici.KullaniciAdi,
            kullanici.Rol,
            kullanici.DepoId);
    }
}
