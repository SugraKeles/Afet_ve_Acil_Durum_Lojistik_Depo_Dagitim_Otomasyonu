using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.DAL.Security;
using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.Tests;

public class KimlikDogrulamaTests
{
    private static (SqliteConnection Baglanti, AfetLojistikDbContext Db) BellekVeritabaniOlustur()
    {
        var baglanti = new SqliteConnection("DataSource=:memory:");
        baglanti.Open();

        var options = new DbContextOptionsBuilder<AfetLojistikDbContext>()
            .UseSqlite(baglanti)
            .Options;

        var db = new AfetLojistikDbContext(options);
        db.Database.EnsureCreated();

        return (baglanti, db);
    }

    [Fact]
    public void SifreHasher_HashleVeDogrula_DogruSifreyiKabulEtmeli()
    {
        string hash = SifreHasher.Hashle("123456");

        Assert.StartsWith("pbkdf2$100000$", hash);
        Assert.True(SifreHasher.Dogrula("123456", hash));
    }

    [Fact]
    public void SifreHasher_YanlisSifreyiReddetmeli()
    {
        string hash = SifreHasher.Hashle("123456");

        Assert.False(SifreHasher.Dogrula("yanlisSifre", hash));
    }

    [Fact]
    public void SifreHasher_AyniSifreFarkliHashUretmeli()
    {
        string ilkHash = SifreHasher.Hashle("123456");
        string ikinciHash = SifreHasher.Hashle("123456");

        Assert.NotEqual(ilkHash, ikinciHash);
        Assert.True(SifreHasher.Dogrula("123456", ilkHash));
        Assert.True(SifreHasher.Dogrula("123456", ikinciHash));
    }

    [Fact]
    public void SifreHasher_BozukBicimdeFalseDonmeli()
    {
        Assert.False(SifreHasher.Dogrula("123456", "123456"));
        Assert.False(SifreHasher.Dogrula("123456", ""));
        Assert.False(SifreHasher.Dogrula("123456", "pbkdf2$100000$gecersiz!base64$abc"));
        Assert.False(SifreHasher.Dogrula("123456", "pbkdf2$0$AA==$BB=="));
    }

    [Fact]
    public void KullaniciDogrula_DogruBilgilerleOturumDonmeli()
    {
        var (baglanti, db) = BellekVeritabaniOlustur();
        using (baglanti)
        using (db)
        {
            db.Kullanicilar.Add(new Kullanici
            {
                Id = 10,
                AdSoyad = "Elif Demir",
                KullaniciAdi = "mudur.elif",
                Sifre = SifreHasher.Hashle("123456"),
                Rol = KullaniciRolu.DepoMuduru,
                DepoId = 1
            });
            db.SaveChanges();

            var servis = new KimlikDogrulamaServisi(db);
            var oturum = servis.KullaniciDogrula("mudur.elif", "123456");

            Assert.NotNull(oturum);
            Assert.Equal(10, oturum.Id);
            Assert.Equal("Elif Demir", oturum.AdSoyad);
            Assert.Equal("mudur.elif", oturum.KullaniciAdi);
            Assert.Equal(KullaniciRolu.DepoMuduru, oturum.Rol);
            Assert.Equal(1, oturum.DepoId);
        }
    }

    [Fact]
    public void KullaniciDogrula_YanlisSifreVeOlmayanKullaniciNullDonmeli()
    {
        var (baglanti, db) = BellekVeritabaniOlustur();
        using (baglanti)
        using (db)
        {
            db.Kullanicilar.Add(new Kullanici
            {
                Id = 11,
                AdSoyad = "Mehmet Kaya",
                KullaniciAdi = "saha.mehmet",
                Sifre = SifreHasher.Hashle("123456"),
                Rol = KullaniciRolu.SahaSorumlusu,
                DepoId = 2
            });
            db.SaveChanges();

            var servis = new KimlikDogrulamaServisi(db);

            Assert.Null(servis.KullaniciDogrula("saha.mehmet", "000000"));
            Assert.Null(servis.KullaniciDogrula("olmayan.kullanici", "123456"));
        }
    }

    [Fact]
    public void KullaniciDogrula_KullaniciAdiBuyukKucukHarfDuyarsizOlmali()
    {
        var (baglanti, db) = BellekVeritabaniOlustur();
        using (baglanti)
        using (db)
        {
            db.Kullanicilar.Add(new Kullanici
            {
                Id = 12,
                AdSoyad = "Zeynep Aksoy",
                KullaniciAdi = "operator.zeynep",
                Sifre = SifreHasher.Hashle("123456"),
                Rol = KullaniciRolu.Operator,
                DepoId = 1
            });
            db.SaveChanges();

            var servis = new KimlikDogrulamaServisi(db);
            var oturum = servis.KullaniciDogrula("Operator.ZEYNEP", "123456");

            Assert.NotNull(oturum);
            Assert.Equal("operator.zeynep", oturum.KullaniciAdi);
            Assert.Equal(KullaniciRolu.Operator, oturum.Rol);
        }
    }
}
