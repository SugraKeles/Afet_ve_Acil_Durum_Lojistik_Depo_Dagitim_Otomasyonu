using AfetLojistik.BLL.Patterns.Builder;
using AfetLojistik.BLL.Patterns.ChainOfResponsibility;
using AfetLojistik.BLL.Patterns.Facade;
using AfetLojistik.BLL.Patterns.Observer;
using AfetLojistik.BLL.Services;
using AfetLojistik.DAL.Context;

namespace AfetLojistik.Tests;

/// <summary>
/// Test sınıflarında Facade ve sorgu servisini, uygulamadaki DI kayıtlarıyla aynı bağımlılık düzeninde kurar.
/// </summary>
internal static class TestKurulumu
{
    internal static SevkiyatOperasyonFacade Facade(AfetLojistikDbContext db, StokIzleyici izleyici)
    {
        var stokServisi = new StokKomutServisi(db, izleyici);
        var talepServisi = new TalepKomutServisi(db, TalepOnayZinciriFabrikasi.Olustur());
        var sevkiyatServisi = new SevkiyatKomutServisi(db, new SevkiyatPaketiBuilder(), izleyici);
        var veriAktarimServisi = new VeriAktarimServisi(db, stokServisi, talepServisi);

        return new SevkiyatOperasyonFacade(sevkiyatServisi, stokServisi, talepServisi, veriAktarimServisi);
    }

    internal static OperasyonSorguServisi Sorgu(
        AfetLojistikDbContext db,
        StokIzleyici izleyici,
        KritikUyariGozlemcisi gozlemci) =>
        new(db, izleyici, gozlemci, TalepOnayZinciriFabrikasi.Olustur());
}
