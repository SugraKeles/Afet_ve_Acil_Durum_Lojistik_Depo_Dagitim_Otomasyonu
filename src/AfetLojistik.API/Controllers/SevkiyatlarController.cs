using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SevkiyatlarController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;

    public SevkiyatlarController(ISevkiyatOperasyonFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_facade.SevkiyatlariGetir());
    }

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
