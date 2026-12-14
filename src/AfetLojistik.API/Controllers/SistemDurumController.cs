using AfetLojistik.BLL.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

/// <summary>
/// API sağlık ve temel depo konfigürasyon bilgisi uç noktası (Adım 2 İskelet).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SistemDurumController : ControllerBase
{
    [HttpGet("saglik")]
    public IActionResult GetSaglik()
    {
        var config = DepoKonfigurasyon.Instance;

        // TODO: Adım 3 - ISevkiyatOperasyonFacade üzerinden gerçek özet endpoint'leri eklenecek.
        return Ok(new
        {
            durum = "Hazır",
            aktifDepoId = config.AktifDepoId,
            sktUyariGunEsigi = config.SktUyariGunEsigi,
            maksimumDepoKapasiteM3 = config.MaksimumDepoKapasiteM3
        });
    }
}
