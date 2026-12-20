using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using AfetLojistik.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StokController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;

    public StokController(ISevkiyatOperasyonFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_facade.StoklariGetir());
    }

    [Authorize(Roles = "Operator,DepoMuduru,AfetKoordinatoru")]
    [HttpPost]
    public IActionResult Post([FromBody] StokGirisIstekDto istek)
    {
        try
        {
            var sonuc = _facade.YeniStokPartisiEkle(istek);
            return CreatedAtAction(nameof(Get), new { id = sonuc.Id }, sonuc);
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            return BadRequest(new { hata = ex.Message });
        }
    }

    [HttpGet("strateji-onizle")]
    public IActionResult StratejiOnizle(
        [FromQuery] MalzemeKategorisi kategori = MalzemeKategorisi.Gida,
        [FromQuery] int miktar = 100,
        [FromQuery] AciliyetSeviyesi aciliyet = AciliyetSeviyesi.Yuksek)
    {
        return Ok(_facade.StratejiOnizle(kategori, Math.Max(1, miktar), aciliyet));
    }
}
