using AfetLojistik.Entities.Enums;

namespace AfetLojistik.BLL.DTOs;

public sealed record GirisIstekDto(string KullaniciAdi, string Sifre);

public sealed record KullaniciOturumDto(
    int Id,
    string AdSoyad,
    string KullaniciAdi,
    KullaniciRolu Rol,
    int? DepoId);
