using AfetLojistik.BLL.DTOs;

namespace AfetLojistik.BLL.Interfaces;

public interface IKimlikDogrulamaServisi
{
    KullaniciOturumDto? KullaniciDogrula(string kullaniciAdi, string sifre);
}
