# CMaps – Gestió de llocs públics

## Descripció

CMaps és una aplicació per gestionar i consultar llocs públics. Permet organitzar els llocs per zones, consultar-ne les característiques i gestionar les ressenyes dels usuaris.

El projecte està desenvolupat amb C# i .NET 10, utilitzant Entity Framework Core i SQLite per a la persistència de dades.

## Estructura del projecte

- **CMaps.Data**: biblioteca de classes amb les entitats, el context de dades, els serveis, les excepcions i les dades inicials.
- **CMaps.Consola**: aplicació de consola per provar els serveis i les funcionalitats de la capa de dades.
- **CMaps.Api**: API REST amb controladors i documentació Swagger.

## Requisits

- .NET 10 SDK.
- JetBrains Rider o un altre entorn compatible amb .NET.
- Entity Framework Core 10.
- SQLite.

## Variant de base de dades

El projecte utilitza la **Variant B: SQLite**.

La base de dades es crea automàticament quan s'executa l'aplicació, si encara no existeix.

No s'ha d'incloure el fitxer de base de dades al repositori Git.

## Execució de l'aplicació de consola

Des de la carpeta principal de la solució:

```bash
dotnet run --project LlocsPublics/CMaps.Consola/CMaps.Consola.csproj
```

Aquesta aplicació permet comprovar el funcionament dels serveis i les dades inicials.

## Execució de l'API

Des de la carpeta principal de la solució:

```bash
dotnet run --project CMaps.Api/CMaps.Api.csproj
```

L'API estarà disponible a:

http://localhost:5080

La documentació Swagger es pot consultar a:

http://localhost:5080/swagger

## Endpoints principals

| Mètode | Endpoint | Descripció |
|---|---|---|
| GET | `/api/funcionalitats` | Consulta les funcionalitats disponibles |
| GET | `/api/llocs` | Llistat de llocs amb filtres i paginació |
| GET | `/api/llocs/{id}` | Detall d'un lloc |
| GET | `/api/llocs/{id}/ressenyes` | Ressenyes d'un lloc |
| POST | `/api/llocs/{id}/ressenyes` | Afegir una ressenya |
| GET | `/api/zones` | Consulta les zones |
| GET | `/api/usuaris` | Consulta els usuaris |

## Capçalera d'usuari

Per crear una ressenya cal enviar la capçalera:

```http
X-Usuari-Id: 2
```

L'usuari ha d'existir a la base de dades.

## Compilació

Per compilar tota la solució:

```bash
dotnet build CMaps.slnx
```

## Proves de l'API

El fitxer `CMaps.Api.http` conté peticions HTTP per provar els endpoints i comprovar els diferents codis de resposta, inclosos els errors de validació i autorització.

## Tecnologies utilitzades

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / Swashbuckle
- JetBrains Rider