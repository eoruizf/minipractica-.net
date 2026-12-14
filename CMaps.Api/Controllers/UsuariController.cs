using CMaps.Api.Dtos;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/usuaris")]
public class UsuarisController : ControllerBase
{
    private readonly UsuariService _usuaris;

    public UsuarisController(UsuariService usuaris)
    {
        _usuaris = usuaris;
    }

    // GET /api/usuaris
    [HttpGet]
    public ActionResult<List<UsuariDTO>> Llistat()
    {
        var elements = _usuaris.Llistat()
            .Select(x => new UsuariDTO(
                x.Usuari.IdUsuari,
                x.Usuari.NomUsuari,
                x.Usuari.Karma))
            .ToList();

        return Ok(elements);
    }
}