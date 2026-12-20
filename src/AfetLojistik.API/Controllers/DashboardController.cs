using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IOperasyonSorguServisi _sorgu;

    public DashboardController(IOperasyonSorguServisi sorgu)
    {
        _sorgu = sorgu;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_sorgu.DashboardGetir());
    }
}
