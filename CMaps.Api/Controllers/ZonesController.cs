using CMaps.Data.Entitats;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/zones")]
public class ZonesController : ControllerBase
{
    private readonly ZonaService _zones;

    public ZonesController(ZonaService zones)
    {
        _zones = zones;
    }

    // GET /api/zones
    [HttpGet]
    public ActionResult<List<Zona>> Llistat()
    {
        return Ok(_zones.Arrels());
    }
}