using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;
using AfetLojistik.DAL.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AfetLojistik.BLL;

/// <summary>
/// BLL ve DAL bağımlılıklarını API katmanından izole biçimde DI konteynerine kaydeder.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAfetLojistikServices(
        this IServiceCollection services,
        string sqliteConnectionString)
    {
        services.AddDbContext<AfetLojistikDbContext>(options =>
            options.UseSqlite(sqliteConnectionString));

        services.AddLogging();

        // [Observer] Gözlemciler ve abonelik yalnızca burada bağlanır; yayınlayan servisler somut gözlemcileri tanımaz.
        services.AddSingleton<KritikUyariGozlemcisi>();
        services.AddSingleton<IStokGozlemci>(sp => sp.GetRequiredService<KritikUyariGozlemcisi>());
        services.AddSingleton<IStokGozlemci, StokUyariGunlukGozlemcisi>();
        services.AddSingleton(sp =>
        {
            var izleyici = new StokIzleyici();
            foreach (var gozlemci in sp.GetServices<IStokGozlemci>())
                izleyici.AboneEkle(gozlemci);
            return izleyici;
        });

        // [Chain of Responsibility] Halkalar istek verisi tutmadığı için zincir bir kez kurulup paylaşılır.
        services.AddSingleton<ITalepOnayHandler>(_ => TalepOnayZinciriFabrikasi.Olustur());

        // [Builder]
        services.AddScoped<ISevkiyatPaketiBuilder, SevkiyatPaketiBuilder>();

        // [Facade] Alt sistem servisleri ve tek giriş kapısı.
        services.AddScoped<StokKomutServisi>();
        services.AddScoped<TalepKomutServisi>();
        services.AddScoped<SevkiyatKomutServisi>();
        services.AddScoped<VeriAktarimServisi>();
        services.AddScoped<ISevkiyatOperasyonFacade, SevkiyatOperasyonFacade>();
        services.AddScoped<IOperasyonSorguServisi, OperasyonSorguServisi>();
        services.AddScoped<IKimlikDogrulamaServisi, KimlikDogrulamaServisi>();

        return services;
    }

    public static void VeritabaniniHazirla(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AfetLojistikDbContext>();
        DbInitializer.Baslat(db);
    }
}
