using AfetLojistik.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AfetLojistik.DAL.Context;

/// <summary>
/// Entity Framework Core + SQLite veritabanı bağlam sınıfı.
/// </summary>
public class AfetLojistikDbContext : DbContext
{
    public AfetLojistikDbContext(DbContextOptions<AfetLojistikDbContext> options)
        : base(options)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Depo> Depolar => Set<Depo>();
    public DbSet<Malzeme> Malzemeler => Set<Malzeme>();
    public DbSet<StokPartisi> StokPartileri => Set<StokPartisi>();
    public DbSet<YardimTalebi> YardimTalepleri => Set<YardimTalebi>();
    public DbSet<Sevkiyat> Sevkiyatlar => Set<Sevkiyat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kullanici>().ToTable("Kullanicilar");
        modelBuilder.Entity<Depo>().ToTable("Depolar");
        modelBuilder.Entity<Malzeme>().ToTable("Malzemeler");
        modelBuilder.Entity<StokPartisi>().ToTable("StokPartileri");
        modelBuilder.Entity<YardimTalebi>().ToTable("YardimTalepleri");
        modelBuilder.Entity<Sevkiyat>().ToTable("Sevkiyatlar");
    }
}
