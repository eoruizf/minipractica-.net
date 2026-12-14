using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class UsuariService
{
    private readonly CMapsContext _ctx;

    public UsuariService(CMapsContext ctx)
    {
        _ctx = ctx;
    }
    
    public List<UsuariResum> Llistat()
    {
        return _ctx.Usuaris
            .OrderBy(u => u.NomUsuari)
            .Select(u => new UsuariResum(
                u,
                u.Ressenyes.Count(),
                u.Llocs.Count()))
            .ToList();
    }
    
    public bool Existeix(int idUsuari)
    {
        return _ctx.Usuaris
            .Any(u => u.IdUsuari == idUsuari);
    }
}