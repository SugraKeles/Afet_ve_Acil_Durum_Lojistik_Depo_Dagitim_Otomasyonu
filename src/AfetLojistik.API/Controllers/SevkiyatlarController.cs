using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SevkiyatlarController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;
    private readonly IOperasyonSorguServisi _sorgu;

    public SevkiyatlarController(ISevkiyatOperasyonFacade facade, IOperasyonSorguServisi sorgu)
    {
        _facade = facade;
        _sorgu = sorgu;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_sorgu.SevkiyatlariGetir());
    }

    [Authorize(Roles = "Operator,DepoMuduru,AfetKoordinatoru")]
    [HttpPost]
    public IActionResult Post([FromBody] SevkiyatOlusturIstekDto istek)
    {
        try
        {
            var paket = _facade.SevkiyatOlustur(
                istek.TalepId,
                istek.DepoId,
                istek.AracPlaka,
                istek.AracTipi,
                istek.AracKapasiteM3,
                istek.SogukZincirGerekli);

            return Ok(paket);
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            return BadRequest(new { hata = ex.Message });
        }
    }

    [HttpPut("{id:int}/durum")]
    public IActionResult DurumGuncelle(int id, [FromBody] SevkiyatDurumGuncelleDto istek)
    {
        if (istek.HedefDurum == SevkiyatDurumu.Yolda &&
            !(User.IsInRole("Operator") || User.IsInRole("DepoMuduru") || User.IsInRole("AfetKoordinatoru")))
        {
            return StatusCode(403, new { hata = "Bu işlem için yetkiniz yok." });
        }

        if (istek.HedefDurum == SevkiyatDurumu.TeslimEdildi &&
            !(User.IsInRole("SahaSorumlusu") || User.IsInRole("AfetKoordinatoru")))
        {
            return StatusCode(403, new { hata = "Bu işlem için yetkiniz yok." });
        }

        try
        {
            return Ok(_facade.SevkiyatDurumGuncelle(id, istek.HedefDurum));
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
