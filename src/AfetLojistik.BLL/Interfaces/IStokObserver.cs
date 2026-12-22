using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Observer Deseni: Kritik stok veya SKT uyarılarını dinleyen gözlemci sözleşmesi.
/// </summary>
/// <remarks>
/// DESEN: Observer (Observer Arayüzü)
/// NEDEN: Özne nesnenin somut uyarı toplayıcı sınıflara bağımlı olmadan bildirim yapmasını sağlar.
/// KULLANIM YERİ: KritikUyariGozlemcisi; StokUyariGunlukGozlemcisi; StokIzleyici; ServiceCollectionExtensions.cs (DI).
/// İLKE: DIP, OCP.
/// </remarks>
public interface IStokGozlemci
{
    void Guncelle(string uyariMesaji, StokPartisi parti);
}

/// <summary>
/// Observer Deseni: Abone yönetimi ve kritik stok bildirimlerini yayınlayan özne sözleşmesi.
/// </summary>
/// <remarks>
/// DESEN: Observer (Subject Arayüzü)
/// NEDEN: Gözlemci ekleme/çıkarma ve senkron bildirim yayınlama sözleşmesini tanımlar.
/// KULLANIM YERİ: StokIzleyici.
/// İLKE: DIP, ISP.
/// </remarks>
public interface IStokSubject
{
    void AboneEkle(IStokGozlemci gozlemci);
    void AboneCikar(IStokGozlemci gozlemci);
    void Bildir(string uyariMesaji, StokPartisi parti);
}
