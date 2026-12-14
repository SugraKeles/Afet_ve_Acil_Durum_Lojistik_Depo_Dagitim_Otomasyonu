using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Facade Deseni: UI katmanının stok, talep onay, sevkiyat ve veri aktarımı operasyonlarını
/// tek bir giriş kapısı üzerinden çağırmasını sağlayan sözleşme.
/// </summary>
public interface ISevkiyatOperasyonFacade
{
    SevkiyatPaketi SevkiyatOlustur(
        int talepId,
        int depoId,
        string aracPlaka,
        string aracTipi,
        double aracKapasiteM3,
        bool sogukZincirGerekli);

    void StokGirisYap(StokPartisi parti);
    OnayDurumu TalepDegerlendir(YardimTalebi talep);
    void SevkiyatDurumIlerlet(Sevkiyat sevkiyat, SevkiyatDurumu hedefDurum);
    List<StokPartisi> KritikUyarilariGetir();
    void HariciVeriAktar(string dosyaYolu, string kaynakTipi);
}
