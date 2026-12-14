using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class Seed
{
     public static void Aplicar(ModelBuilder mb)
    {
        // --------------------------------
        // 1. ZONES
        // --------------------------------

        mb.Entity<Zona>().HasData(
            new Zona { IdZona = 1, Nom = "Catalunya", Tipus = TipusZona.PAIS },
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = TipusZona.COMARCA, IdZonaPare = 1 },
            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },

            new Zona { IdZona = 5, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Creu Alta", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "Gràcia", Tipus = TipusZona.BARRI, IdZonaPare = 3 },

            new Zona { IdZona = 8, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Sant Pere", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Can Roca", Tipus = TipusZona.BARRI, IdZonaPare = 4 }
        );

        // --------------------------------
        // 2. USUARIS
        // --------------------------------

        mb.Entity<Usuari>().HasData(
            new Usuari
            {
                IdUsuari = 1,
                NomUsuari = "anna",
                Email = "anna@example.com",
                DataRegistre = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                IdUsuari = 2,
                NomUsuari = "marc",
                Email = "marc@example.com",
                DataRegistre = new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                IdUsuari = 3,
                NomUsuari = "laia",
                Email = "laia@example.com",
                DataRegistre = new DateTime(2026, 1, 3, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                IdUsuari = 4,
                NomUsuari = "pau",
                Email = "pau@example.com",
                DataRegistre = new DateTime(2026, 1, 4, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                IdUsuari = 5,
                NomUsuari = "aina",
                Email = "aina@example.com",
                DataRegistre = new DateTime(2026, 1, 5, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            }
        );

        // --------------------------------
        // 3. LLOCS PÚBLICS
        // --------------------------------

        mb.Entity<LlocPublic>().HasData(
            new LlocPublic
            {
                LlocId = 1,
                Nom = "Lavabo Centre Sabadell",
                Adreca = "Plaça Sant Roc, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = false,
                Horari = "09:00-20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 1,
                Latitud = 41.546391,
                Longitud = 2.108571
            },
            new LlocPublic
            {
                LlocId = 2,
                Nom = "Lavabo Parc Catalunya",
                Adreca = "Parc de Catalunya, Sabadell",
                Tipus = TipusLloc.PUBLIC,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = true,
                Horari = "08:00-21:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 2, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 6,
                IdCreador = 2,
                Latitud = 41.552362,
                Longitud = 2.097473
            },
            new LlocPublic
            {
                LlocId = 3,
                Nom = "Lavabo Estació Sabadell",
                Adreca = "Estació Sabadell Centre",
                Tipus = TipusLloc.ESTACIO,
                EsGratuit = false,
                Preu = 0.50m,
                Accessible = true,
                TeCanviador = false,
                Unisex = false,
                Horari = "06:00-23:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 3, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 3,
                Latitud = 41.546410,
                Longitud = 2.115890
            },
            new LlocPublic
            {
                LlocId = 4,
                Nom = "Lavabo Creu Alta",
                Adreca = "Avinguda de l'Onze de Setembre, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = false,
                TeCanviador = false,
                Unisex = false,
                Horari = "09:00-19:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 4, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 6,
                IdCreador = 4,
                Latitud = 41.555096,
                Longitud = 2.102637
            },
            new LlocPublic
            {
                LlocId = 5,
                Nom = "Lavabo Gràcia",
                Adreca = "Barri de Gràcia, Sabadell",
                Tipus = TipusLloc.PUBLIC,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = true,
                Horari = "08:00-20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 5, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 7,
                IdCreador = 5,
                Latitud = 41.536360,
                Longitud = 2.102710
            },
            new LlocPublic
            {
                LlocId = 6,
                Nom = "Lavabo Centre Terrassa",
                Adreca = "Raval de Montserrat, Terrassa",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = false,
                Horari = "09:00-20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 6, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 1,
                Latitud = 41.563411	,
                Longitud = 2.008228
            },
            new LlocPublic
            {
                LlocId = 7,
                Nom = "Lavabo Sant Pere",
                Adreca = "Barri de Sant Pere, Terrassa",
                Tipus = TipusLloc.PUBLIC,
                EsGratuit = false,
                Preu = 1.00m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "10:00-18:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 7, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 9,
                IdCreador = 2,
                Latitud = 41.572300	,
                Longitud = 2.015560
            },
            new LlocPublic
            {
                LlocId = 8,
                Nom = "Lavabo Can Roca",
                Adreca = "Barri de Can Roca, Terrassa",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = false,
                TeCanviador = false,
                Unisex = false,
                Horari = "08:00-19:00",
                Estat = Estat.PENDENT_REVISIO,
                DataAlta = new DateTime(2026, 2, 8, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 10,
                IdCreador = 3,
                Latitud = 41.581839,
                Longitud = 2.019467
            },
            new LlocPublic
            {
                LlocId = 9,
                Nom = "Lavabo Parc Vallparadís",
                Adreca = "Parc de Vallparadís, Terrassa",
                Tipus = TipusLloc.PUBLIC,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = true,
                Horari = "07:00-21:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 2, 9, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 4,
                Latitud = 41.564194	,
                Longitud = 2.018329
            },
            new LlocPublic
            {
                LlocId = 10,
                Nom = "Lavabo Estació Terrassa",
                Adreca = "Estació Terrassa Nord",
                Tipus = TipusLloc.ESTACIO,
                EsGratuit = false,
                Preu = 0.50m,
                Accessible = true,
                TeCanviador = false,
                Unisex = false,
                Horari = "06:00-23:00",
                Estat = Estat.TANCAT,
                DataAlta = new DateTime(2026, 2, 10, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 9,
                IdCreador = 5,
                Latitud = 41.569740	,
                Longitud = 2.014274
            }
        );

        // --------------------------------
        // 4. RESSENYES
        // --------------------------------

        mb.Entity<Ressenya>().HasData(
            new Ressenya { IdRessenya = 1, LlocId = 1, UsuariId = 2, Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "Molt net.", Data = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 2, LlocId = 1, UsuariId = 3, Neteja = 5, Olor = 4, Privacitat = 5, Comentari = "Bon estat.", Data = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc) },

            new Ressenya { IdRessenya = 3, LlocId = 1, UsuariId = 4, Neteja = 4, Olor = 3, Privacitat = 4, Comentari = "Correcte.", Data = new DateTime(2026, 3, 3, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 4, LlocId = 1, UsuariId = 5, Neteja = 5, Olor = 5, Privacitat = 4, Comentari = "Molt pràctic.", Data = new DateTime(2026, 3, 4, 10, 0, 0, DateTimeKind.Utc) },

            new Ressenya { IdRessenya = 5, LlocId = 3, UsuariId = 1, Neteja = 3, Olor = 3, Privacitat = 4, Comentari = "Està bé.", Data = new DateTime(2026, 3, 5, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 6, LlocId = 3, UsuariId = 4, Neteja = 4, Olor = 4, Privacitat = 3, Comentari = "Bona ubicació.", Data = new DateTime(2026, 3, 6, 10, 0, 0, DateTimeKind.Utc) },

            new Ressenya { IdRessenya = 7, LlocId = 4, UsuariId = 2, Neteja = 3, Olor = 2, Privacitat = 3, Comentari = "Es podria millorar.", Data = new DateTime(2026, 3, 7, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 8, LlocId = 4, UsuariId = 5, Neteja = 4, Olor = 3, Privacitat = 4, Comentari = "Acceptable.", Data = new DateTime(2026, 3, 8, 10, 0, 0, DateTimeKind.Utc) },

            new Ressenya { IdRessenya = 9, LlocId = 5, UsuariId = 1, Neteja = 5, Olor = 5, Privacitat = 5, Comentari = "Excel·lent.", Data = new DateTime(2026, 3, 9, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 10, LlocId = 5, UsuariId = 3, Neteja = 4, Olor = 4, Privacitat = 5, Comentari = "Molt recomanable.", Data = new DateTime(2026, 3, 10, 10, 0, 0, DateTimeKind.Utc) },

            new Ressenya { IdRessenya = 11, LlocId = 6, UsuariId = 2, Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "Tot correcte.", Data = new DateTime(2026, 3, 11, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 12, LlocId = 7, UsuariId = 3, Neteja = 3, Olor = 3, Privacitat = 4, Comentari = "Bona opció.", Data = new DateTime(2026, 3, 12, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 13, LlocId = 8, UsuariId = 4, Neteja = 2, Olor = 2, Privacitat = 3, Comentari = "Necessita millores.", Data = new DateTime(2026, 3, 13, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 14, LlocId = 9, UsuariId = 5, Neteja = 5, Olor = 4, Privacitat = 5, Comentari = "Molt bona experiència.", Data = new DateTime(2026, 3, 14, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 15, LlocId = 9, UsuariId = 1, Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "Molt correcte.", Data = new DateTime(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc) }
        );
    }
}