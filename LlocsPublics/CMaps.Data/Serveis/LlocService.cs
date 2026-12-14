using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class LlocService
{
    private readonly CMapsContext _ctx;

    public LlocService(CMapsContext ctx)
    {
        _ctx = ctx;
    }
    
    
    public (List<LlocPublic> Elements, int Total) Llistat(
        int? idZona,
        string? cerca,
        TipusLloc? tipus,
        int pagina,
        int mida)
    {
        // Comprovem els valors de paginació
        if (pagina < 1)
            pagina = 1;

        if (mida < 1)
            mida = 20;

        if (mida > 50)
            mida = 50;

        // Consulta inicial: tots els llocs
        var consulta = _ctx.Llocs.AsQueryable();

        // Filtre per zona
        if (idZona.HasValue)
            consulta = consulta.Where(l => l.ZonaId == idZona.Value);

        // Cerca pel nom
        if (!string.IsNullOrWhiteSpace(cerca))
            consulta = consulta.Where(l =>
                EF.Functions.Like(l.Nom, $"%{cerca}%"));

        // Filtre per tipus
        if (tipus.HasValue)
            consulta = consulta.Where(l => l.Tipus == tipus.Value);

        // Total abans de paginar
        int total = consulta.Count();

        // Ordenem i apliquem la paginació
        var elements = consulta
            .OrderBy(l => l.Nom)
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        return (elements, total);
    }
    
    
    public LlocPublic Detall(int idLloc)
    {
        var lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocId == idLloc);

        if (lloc == null)
            throw new NoTrobatException($"No existeix el lloc amb ID {idLloc}");

        return lloc;
    }
    
    
    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        // Comprovem que el lloc existeix
        if (!_ctx.Llocs.Any(l => l.LlocId == idLloc))
            throw new NoTrobatException($"No existeix el lloc amb ID {idLloc}");

        // Calculem les mitjanes directament a SQLite
        var ressenyes = _ctx.Ressenyes
            .Where(r => r.LlocId == idLloc);

        double? neteja = ressenyes.Average(r => (double?)r.Neteja);
        double? olor = ressenyes.Average(r => (double?)r.Olor);
        double? privacitat = ressenyes.Average(r => (double?)r.Privacitat);

        double? global = null;

        if (neteja.HasValue && olor.HasValue && privacitat.HasValue)
            global = (neteja.Value + olor.Value + privacitat.Value) / 3.0;

        return new Mitjanes(neteja, olor, privacitat, global);
    }

}