using CMaps.Data;
using CMaps.Data.Serveis;
using Microsoft.EntityFrameworkCore;

using var ctx = new CMapsContext();

// Esborra la base de dades anterior
ctx.Database.EnsureDeleted();

// Crea la base de dades i hi aplica el Seed
ctx.Database.EnsureCreated();

// Creem els serveis
var llocService = new LlocService(ctx);
var ressenyaService = new RessenyaService(ctx);
var zonaService = new ZonaService(ctx);
var usuariService = new UsuariService(ctx);

void ProvarError(string descripcio, Action accio)
{
    Console.WriteLine();
    Console.WriteLine($"--- {descripcio} ---");

    try
    {
        accio();
        Console.WriteLine("No s'ha produït cap error.");
    }
    catch (CMaps.Data.Excepcions.CMapsException ex)
    {
        Console.WriteLine($"Excepció: {ex.GetType().Name}");
        Console.WriteLine($"Missatge: {ex.Message}");
    }
}

Console.WriteLine("=== CMaps ===");
Console.WriteLine("Base de dades creada correctament.");

// Arbre de zones
Console.WriteLine();
Console.WriteLine("=== ARBRE DE ZONES ===");

void MostrarZones(CMaps.Data.Entitats.Zona zona, int nivell)
{
    Console.WriteLine($"{new string(' ', nivell * 4)}- {zona.Nom} ({zona.Tipus})");

    foreach (var subzona in zona.Subzones.OrderBy(z => z.Nom))
    {
        MostrarZones(subzona, nivell + 1);
    }
}

foreach (var arrel in zonaService.Arrels())
{
    MostrarZones(arrel, 0);
}

// Llistat de llocs

Console.WriteLine();
Console.WriteLine("=== LLISTAT DE LLOCS ===");

var resultat = llocService.Llistat(
    idZona: null,
    cerca: "Estació",
    tipus: null,
    pagina: 1,
    mida: 20);

Console.WriteLine($"Total de llocs: {resultat.Total}");

foreach (var lloc in resultat.Elements)
{
    Console.WriteLine(
        $"{lloc.Nom} - {lloc.Tipus} - " +
        $"Ressenyes: {lloc.Ressenyes.Count}");
}

// Lloc amb ressenyes i un sense

Console.WriteLine();
Console.WriteLine("=== DETALL I MITJANES ===");

// Cas 1: lloc amb ressenyes
int idAmbRessenyes = 1;

var detall1 = llocService.Detall(idAmbRessenyes);
var mitjanes1 = llocService.PuntuacioMitjana(idAmbRessenyes);

Console.WriteLine($"Lloc: {detall1.Nom}");
Console.WriteLine($"Zona: {detall1.Zona.Nom}");
Console.WriteLine($"Creador: {detall1.Usuari.NomUsuari}");
Console.WriteLine($"Neteja: {mitjanes1.Neteja}");
Console.WriteLine($"Olor: {mitjanes1.Olor}");
Console.WriteLine($"Privacitat: {mitjanes1.Privacitat}");
Console.WriteLine($"Global: {mitjanes1.Global}");

// Cas 2: lloc sense ressenyes
int idSenseRessenyes = 2;

var detall2 = llocService.Detall(idSenseRessenyes);
var mitjanes2 = llocService.PuntuacioMitjana(idSenseRessenyes);

Console.WriteLine();
Console.WriteLine($"Lloc: {detall2.Nom}");
Console.WriteLine($"Neteja: {mitjanes2.Neteja}");
Console.WriteLine($"Olor: {mitjanes2.Olor}");
Console.WriteLine($"Privacitat: {mitjanes2.Privacitat}");
Console.WriteLine($"Global: {mitjanes2.Global}");

//Afegir ressenya i comprovar karma

Console.WriteLine();
Console.WriteLine("=== AFEGIR RESSENYA ===");

int idLlocNou = 2;
int idUsuariNou = 1;

// Consultem el karma abans
var usuariAbans = ctx.Usuaris
    .First(u => u.IdUsuari == idUsuariNou);

Console.WriteLine($"Karma abans: {usuariAbans.Karma}");

// Creem una ressenya nova
var novaRessenya = new CMaps.Data.Entitats.Ressenya
{
    Neteja = 5,
    Olor = 4,
    Privacitat = 5,
    Comentari = "Molt bon estat i bona ubicació"
};

// Afegim la ressenya
var ressenyaAfegida = ressenyaService.Afegir(
    idLlocNou,
    idUsuariNou,
    novaRessenya);

// Consultem el karma després
Console.WriteLine($"Ressenya creada amb ID: {ressenyaAfegida.IdRessenya}");
Console.WriteLine($"Autor: {ressenyaAfegida.Usuari.NomUsuari}");
Console.WriteLine($"Karma després: {usuariAbans.Karma}");

// Proves d'errors

Console.WriteLine();
Console.WriteLine("=== PROVES D'ERRORS ===");

// 1. Ressenya duplicada
ProvarError("RESSENYA DUPLICADA", () =>
{
    ressenyaService.Afegir(2, 1, new CMaps.Data.Entitats.Ressenya
    {
        Neteja = 5,
        Olor = 5,
        Privacitat = 5
    });
});

// 2. Intentar ressenyar un lloc propi
ProvarError("RESSENYAR UN LLOC PROPI", () =>
{
    ressenyaService.Afegir(1, 1, new CMaps.Data.Entitats.Ressenya
    {
        Neteja = 5,
        Olor = 5,
        Privacitat = 5
    });
});

// 3. Puntuació fora del rang
ProvarError("PUNTUACIÓ INCORRECTA", () =>
{
    ressenyaService.Afegir(2, 3, new CMaps.Data.Entitats.Ressenya
    {
        Neteja = 6,
        Olor = 4,
        Privacitat = 5
    });
});

// 4. Lloc inexistent
ProvarError("LLOC INEXISTENT", () =>
{
    ressenyaService.Afegir(999, 1, new CMaps.Data.Entitats.Ressenya
    {
        Neteja = 5,
        Olor = 5,
        Privacitat = 5
    });
});

// 5. Lloc tancat
ProvarError("LLOC TANCAT", () =>
{
    ressenyaService.Afegir(10, 1, new CMaps.Data.Entitats.Ressenya
    {
        Neteja = 5,
        Olor = 5,
        Privacitat = 5
    });
});

// Ressenyes d'un lloc ordenades per millor

Console.WriteLine();
Console.WriteLine("=== RESSENYES ORDENADES ===");

var ressenyesMillors = ressenyaService.DeLloc(
    idLloc: 1,
    ordre: "millors",
    pagina: 1,
    mida: 20);

Console.WriteLine($"Total de ressenyes: {ressenyesMillors.Total}");

foreach (var r in ressenyesMillors.Elements)
{
    int puntuacio = r.Neteja + r.Olor + r.Privacitat;

    Console.WriteLine(
        $"Usuari: {r.Usuari.NomUsuari} - " +
        $"Puntuació total: {puntuacio} - " +
        $"Data: {r.Data}");
}

// Llistat d'usuaris

Console.WriteLine();
Console.WriteLine("=== LLISTAT D'USUARIS ===");

var usuaris = usuariService.Llistat();

foreach (var resum in usuaris)
{
    Console.WriteLine(
        $"Usuari: {resum.Usuari.NomUsuari} - " +
        $"Ressenyes: {resum.NumRessenyes} - " +
        $"Llocs creats: {resum.NumLlocsCreats}");
}