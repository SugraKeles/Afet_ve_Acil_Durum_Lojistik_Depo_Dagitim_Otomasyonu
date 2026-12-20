using AfetLojistik.BLL.Patterns.Singleton;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

/// <summary>
/// API sağlık ve temel depo konfigürasyon bilgisi uç noktası.
/// </summary>
[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class SistemDurumController : ControllerBase
{
    [HttpGet("saglik")]
    public IActionResult GetSaglik()
    {
        var config = DepoKonfigurasyon.Instance;

        return Ok(new
        {
            durum = "Aktif",
            aktifDepoId = config.AktifDepoId,
            sktUyariGunEsigi = config.SktUyariGunEsigi,
            maksimumDepoKapasiteM3 = config.MaksimumDepoKapasiteM3
        });
    }
}
