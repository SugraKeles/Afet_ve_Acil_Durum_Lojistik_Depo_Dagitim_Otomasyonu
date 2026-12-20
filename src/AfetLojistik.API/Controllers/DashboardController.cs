using AfetLojistik.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfetLojistik.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ISevkiyatOperasyonFacade _facade;

    public DashboardController(ISevkiyatOperasyonFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_facade.DashboardGetir());
    }
}
