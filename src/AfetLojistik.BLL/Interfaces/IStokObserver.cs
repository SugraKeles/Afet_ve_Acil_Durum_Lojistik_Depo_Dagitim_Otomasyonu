using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Observer Deseni: Kritik stok veya SKT uyarılarını dinleyen gözlemci sözleşmesi.
/// </summary>
public interface IStokGozlemci
{
    void Guncelle(string uyariMesaji, StokPartisi parti);
}

/// <summary>
/// Observer Deseni: Abone yönetimi ve kritik stok bildirimlerini yayınlayan özne sözleşmesi.
/// </summary>
public interface IStokSubject
{
    void AboneEkle(IStokGozlemci gozlemci);
    void AboneCikar(IStokGozlemci gozlemci);
    void Bildir(string uyariMesaji, StokPartisi parti);
}
