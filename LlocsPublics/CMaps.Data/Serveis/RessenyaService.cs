using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class RessenyaService
{
    private readonly CMapsContext _ctx;

    public RessenyaService(CMapsContext ctx)
    {
        _ctx = ctx;
    }
    
    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        // Comprovem que el lloc existeix
        var lloc = _ctx.Llocs
            .FirstOrDefault(l => l.LlocId == idLloc);

        if (lloc == null)
            throw new NoTrobatException($"No existeix el lloc amb ID {idLloc}");

        // Comprovem que l'usuari existeix
        var usuari = _ctx.Usuaris
            .FirstOrDefault(u => u.IdUsuari == idUsuari);

        if (usuari == null)
            throw new NoTrobatException($"No existeix l'usuari amb ID {idUsuari}");

        // No es poden ressenyar llocs tancats
        if (lloc.Estat == Estat.TANCAT)
            throw new ConflicteException("No es poden afegir ressenyes a un lloc tancat");

        // Un usuari no pot ressenyar el seu propi lloc
        if (lloc.IdCreador == idUsuari)
            throw new ProhibitException("No pots ressenyar un lloc que has creat");

        // Comprovem que no hi hagi una ressenya anterior
        bool jaExisteix = _ctx.Ressenyes.Any(
            x => x.LlocId == idLloc && x.UsuariId == idUsuari);

        if (jaExisteix)
            throw new ConflicteException("Aquest usuari ja ha ressenyat aquest lloc");

        // Validem les puntuacions
        if (r.Neteja < 1 || r.Neteja > 5 ||
            r.Olor < 1 || r.Olor > 5 ||
            r.Privacitat < 1 || r.Privacitat > 5)
        {
            throw new DadesInvalidesException("Les puntuacions han d'estar entre 1 i 5");
        }

        // Assignem les relacions i la data
        r.LlocId = idLloc;
        r.UsuariId = idUsuari;
        r.Lloc = lloc;
        r.Usuari = usuari;
        r.Data = DateTime.UtcNow;

        // Actualitzem el karma de l'usuari
        usuari.Karma += 2;

        // Afegim la ressenya i desem els canvis
        _ctx.Ressenyes.Add(r);
        _ctx.SaveChanges();

        return r;
    }
    
    public (List<Ressenya> Elements, int Total) DeLloc(
        int idLloc,
        string? ordre,
        int pagina,
        int mida)
    {
        // Comprovem que el lloc existeix
        bool existeix = _ctx.Llocs.Any(l => l.LlocId == idLloc);

        if (!existeix)
            throw new NoTrobatException($"No existeix el lloc amb ID {idLloc}");

        // Normalitzem la paginació
        if (pagina < 1)
            pagina = 1;

        if (mida < 1)
            mida = 20;

        if (mida > 50)
            mida = 50;

        // Consulta inicial
        var consulta = _ctx.Ressenyes
            .Where(r => r.LlocId == idLloc);

        // Ordenació de les ressenyes
        if (ordre == "millors")
        {
            consulta = consulta.OrderByDescending(
                r => r.Neteja + r.Olor + r.Privacitat);
        }
        else if (ordre == "pitjors")
        {
            consulta = consulta.OrderBy(
                r => r.Neteja + r.Olor + r.Privacitat);
        }
        else
        {
            // Per defecte, més recents primer
            consulta = consulta.OrderByDescending(r => r.Data);
        }

        // Calculem el total abans de paginar
        int total = consulta.Count();

        // Apliquem la paginació
        var elements = consulta
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        return (elements, total);
    }
}