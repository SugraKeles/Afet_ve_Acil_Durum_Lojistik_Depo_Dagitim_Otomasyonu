using AfetLojistik.BLL.Interfaces;
using AfetLojistik.BLL.Patterns.Builder;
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

        services.AddSingleton<StokIzleyici>();
        services.AddSingleton<KritikUyariGozlemcisi>();
        services.AddScoped<ISevkiyatPaketiBuilder, SevkiyatPaketiBuilder>();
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
