using System.Security.Claims;
using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Exceptions;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaleplerController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;
    private readonly IOperasyonSorguServisi _sorgu;

    public TaleplerController(ISevkiyatOperasyonFacade facade, IOperasyonSorguServisi sorgu)
    {
        _facade = facade;
        _sorgu = sorgu;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_sorgu.TalepleriGetir());
    }

    [Authorize(Roles = "SahaSorumlusu,DepoMuduru,AfetKoordinatoru")]
    [HttpPost]
    public IActionResult Post([FromBody] TalepOlusturIstekDto istek)
    {
        try
        {
            var sonuc = _facade.TalepOlustur(istek);
            return CreatedAtAction(nameof(Get), new { id = sonuc.Id }, sonuc);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { hata = ex.Message });
        }
    }

    [Authorize(Roles = "SahaSorumlusu,DepoMuduru,AfetKoordinatoru")]
    [HttpPut("{id:int}/durum")]
    public IActionResult DurumGuncelle(int id, [FromBody] TalepDurumGuncelleDto istek)
    {
        var rolClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!Enum.TryParse<KullaniciRolu>(rolClaim, out var rol))
        {
            return StatusCode(403, new { hata = "Kullanıcı rol bilgisi doğrulanamadı." });
        }

        var kullaniciAdi = User.Identity?.Name ?? User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;

        try
        {
            return Ok(_facade.TalepDurumGuncelle(id, istek.OnayDurumu, rol, kullaniciAdi));
        }
        catch (YetkiYetersizException ex)
        {
            return StatusCode(403, new { hata = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { hata = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { hata = ex.Message });
        }
    }
}
