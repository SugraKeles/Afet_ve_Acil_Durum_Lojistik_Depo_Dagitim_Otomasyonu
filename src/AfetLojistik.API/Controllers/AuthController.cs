using AfetLojistik.API.Services;
using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IKimlikDogrulamaServisi _kimlikServisi;
    private readonly TokenUretici _tokenUretici;

    public AuthController(IKimlikDogrulamaServisi kimlikServisi, TokenUretici tokenUretici)
    {
        _kimlikServisi = kimlikServisi;
        _tokenUretici = tokenUretici;
    }

    [AllowAnonymous]
    [HttpPost("giris")]
    public IActionResult Giris([FromBody] GirisIstekDto istek)
    {
        if (istek is null ||
            string.IsNullOrWhiteSpace(istek.KullaniciAdi) ||
            string.IsNullOrWhiteSpace(istek.Sifre))
        {
            return BadRequest(new { hata = "Kullanıcı adı ve şifre zorunludur." });
        }

        var kullanici = _kimlikServisi.KullaniciDogrula(istek.KullaniciAdi, istek.Sifre);
        if (kullanici is null)
        {
            return Unauthorized(new { hata = "Kullanıcı adı veya şifre hatalı." });
        }

        var (token, bitisZamani) = _tokenUretici.TokenOlustur(kullanici);

        return Ok(new
        {
            token,
            kullaniciAdi = kullanici.KullaniciAdi,
            adSoyad = kullanici.AdSoyad,
            rol = kullanici.Rol.ToString(),
            depoId = kullanici.DepoId,
            bitisZamani
        });
    }
}
