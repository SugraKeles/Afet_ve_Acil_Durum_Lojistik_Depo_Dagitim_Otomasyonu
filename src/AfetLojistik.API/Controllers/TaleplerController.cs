using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaleplerController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;

    public TaleplerController(ISevkiyatOperasyonFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_facade.TalepleriGetir());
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
        try
        {
            return Ok(_facade.TalepDurumGuncelle(id, istek.OnayDurumu));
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
