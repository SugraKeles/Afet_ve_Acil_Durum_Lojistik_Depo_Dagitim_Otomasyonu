using AfetLojistik.BLL.DTOs;
using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize(Roles = "DepoMuduru,AfetKoordinatoru")]
[ApiController]
[Route("api/veri-aktarim")]
public class VeriAktarimController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;

    public VeriAktarimController(ISevkiyatOperasyonFacade facade)
    {
        _facade = facade;
    }

    [HttpPost]
    public IActionResult Post([FromBody] VeriAktarimIstekDto istek)
    {
        try
        {
            return Ok(_facade.HariciVeriIceAktar(istek));
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException or System.Text.Json.JsonException)
        {
            return BadRequest(new { hata = ex.Message });
        }
    }
}
