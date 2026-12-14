using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CMaps.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuaris",
                columns: table => new
                {
                    IdUsuari = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomUsuari = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DataRegistre = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Karma = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuaris", x => x.IdUsuari);
                });

            migrationBuilder.CreateTable(
                name: "Zones",
                columns: table => new
                {
                    IdZona = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Tipus = table.Column<string>(type: "TEXT", nullable: false),
                    IdZonaPare = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.IdZona);
                    table.ForeignKey(
                        name: "FK_Zones_Zones_IdZonaPare",
                        column: x => x.IdZonaPare,
                        principalTable: "Zones",
                        principalColumn: "IdZona",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Llocs",
                columns: table => new
                {
                    LlocId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Adreca = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Tipus = table.Column<string>(type: "TEXT", nullable: false),
                    EsGratuit = table.Column<bool>(type: "INTEGER", nullable: false),
                    Preu = table.Column<decimal>(type: "TEXT", precision: 4, scale: 2, nullable: true),
                    Accessible = table.Column<bool>(type: "INTEGER", nullable: false),
                    TeCanviador = table.Column<bool>(type: "INTEGER", nullable: false),
                    Unisex = table.Column<bool>(type: "INTEGER", nullable: false),
                    Horari = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Estat = table.Column<string>(type: "TEXT", nullable: false),
                    DataAlta = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Latitud = table.Column<double>(type: "REAL", nullable: false),
                    Longitud = table.Column<double>(type: "REAL", nullable: false),
                    ZonaId = table.Column<int>(type: "INTEGER", nullable: false),
                    IdCreador = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Llocs", x => x.LlocId);
                    table.ForeignKey(
                        name: "FK_Llocs_Usuaris_IdCreador",
                        column: x => x.IdCreador,
                        principalTable: "Usuaris",
                        principalColumn: "IdUsuari",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Llocs_Zones_ZonaId",
                        column: x => x.ZonaId,
                        principalTable: "Zones",
                        principalColumn: "IdZona",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ressenyes",
                columns: table => new
                {
                    IdRessenya = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LlocId = table.Column<int>(type: "INTEGER", nullable: false),
                    UsuariId = table.Column<int>(type: "INTEGER", nullable: false),
                    Neteja = table.Column<int>(type: "INTEGER", nullable: false),
                    Olor = table.Column<int>(type: "INTEGER", nullable: false),
                    Privacitat = table.Column<int>(type: "INTEGER", nullable: false),
                    Comentari = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ressenyes", x => x.IdRessenya);
                    table.ForeignKey(
                        name: "FK_Ressenyes_Llocs_LlocId",
                        column: x => x.LlocId,
                        principalTable: "Llocs",
                        principalColumn: "LlocId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ressenyes_Usuaris_UsuariId",
                        column: x => x.UsuariId,
                        principalTable: "Usuaris",
                        principalColumn: "IdUsuari",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Usuaris",
                columns: new[] { "IdUsuari", "DataRegistre", "Email", "Karma", "NomUsuari" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Utc), "anna@example.com", 6, "anna" },
                    { 2, new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Utc), "marc@example.com", 6, "marc" },
                    { 3, new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Utc), "laia@example.com", 6, "laia" },
                    { 4, new DateTime(2026, 1, 4, 10, 0, 0, 0, DateTimeKind.Utc), "pau@example.com", 6, "pau" },
                    { 5, new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Utc), "aina@example.com", 6, "aina" }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "IdZona", "IdZonaPare", "Nom", "Tipus" },
                values: new object[,]
                {
                    { 1, null, "Catalunya", "PAIS" },
                    { 2, 1, "Vallès Occidental", "COMARCA" },
                    { 3, 2, "Sabadell", "MUNICIPI" },
                    { 4, 2, "Terrassa", "MUNICIPI" },
                    { 5, 3, "Centre", "BARRI" },
                    { 6, 3, "Creu Alta", "BARRI" },
                    { 7, 3, "Gràcia", "BARRI" },
                    { 8, 4, "Centre", "BARRI" },
                    { 9, 4, "Sant Pere", "BARRI" },
                    { 10, 4, "Can Roca", "BARRI" }
                });

            migrationBuilder.InsertData(
                table: "Llocs",
                columns: new[] { "LlocId", "Accessible", "Adreca", "DataAlta", "EsGratuit", "Estat", "Horari", "IdCreador", "Latitud", "Longitud", "Nom", "Preu", "TeCanviador", "Tipus", "Unisex", "ZonaId" },
                values: new object[,]
                {
                    { 1, true, "Plaça Sant Roc, Sabadell", new DateTime(2026, 2, 1, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "09:00-20:00", 1, 41.5486, 2.1074000000000002, "Lavabo Centre Sabadell", 0m, true, "LAVABO", false, 5 },
                    { 2, true, "Parc de Catalunya, Sabadell", new DateTime(2026, 2, 2, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "08:00-21:00", 2, 41.542499999999997, 2.1088, "Lavabo Parc Catalunya", 0m, true, "PUBLIC", true, 6 },
                    { 3, true, "Estació Sabadell Centre", new DateTime(2026, 2, 3, 10, 0, 0, 0, DateTimeKind.Utc), false, "ACTIU", "06:00-23:00", 3, 41.535800000000002, 2.1112000000000002, "Lavabo Estació Sabadell", 0.50m, false, "ESTACIO", false, 5 },
                    { 4, false, "Avinguda de l'Onze de Setembre, Sabadell", new DateTime(2026, 2, 4, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "09:00-19:00", 4, 41.555, 2.1070000000000002, "Lavabo Creu Alta", 0m, false, "LAVABO", false, 6 },
                    { 5, true, "Barri de Gràcia, Sabadell", new DateTime(2026, 2, 5, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "08:00-20:00", 5, 41.531999999999996, 2.1230000000000002, "Lavabo Gràcia", 0m, true, "PUBLIC", true, 7 },
                    { 6, true, "Raval de Montserrat, Terrassa", new DateTime(2026, 2, 6, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "09:00-20:00", 1, 41.563000000000002, 2.0099999999999998, "Lavabo Centre Terrassa", 0m, true, "LAVABO", false, 8 },
                    { 7, true, "Barri de Sant Pere, Terrassa", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Utc), false, "ACTIU", "10:00-18:00", 2, 41.57, 2.0179999999999998, "Lavabo Sant Pere", 1.00m, false, "PUBLIC", true, 9 },
                    { 8, false, "Barri de Can Roca, Terrassa", new DateTime(2026, 2, 8, 10, 0, 0, 0, DateTimeKind.Utc), true, "PENDENT_REVISIO", "08:00-19:00", 3, 41.579999999999998, 2.0049999999999999, "Lavabo Can Roca", 0m, false, "LAVABO", false, 10 },
                    { 9, true, "Parc de Vallparadís, Terrassa", new DateTime(2026, 2, 9, 10, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "07:00-21:00", 4, 41.558, 2.0249999999999999, "Lavabo Parc Vallparadís", 0m, true, "PUBLIC", true, 8 },
                    { 10, true, "Estació Terrassa Nord", new DateTime(2026, 2, 10, 10, 0, 0, 0, DateTimeKind.Utc), false, "ACTIU", "06:00-23:00", 5, 41.567999999999998, 2.0089999999999999, "Lavabo Estació Terrassa", 0.50m, false, "ESTACIO", false, 9 }
                });

            migrationBuilder.InsertData(
                table: "Ressenyes",
                columns: new[] { "IdRessenya", "Comentari", "Data", "LlocId", "Neteja", "Olor", "Privacitat", "UsuariId" },
                values: new object[,]
                {
                    { 1, "Molt net.", new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1, 4, 4, 4, 2 },
                    { 2, "Bon estat.", new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), 1, 5, 4, 5, 3 },
                    { 3, "Correcte.", new DateTime(2026, 3, 3, 10, 0, 0, 0, DateTimeKind.Utc), 2, 4, 3, 4, 4 },
                    { 4, "Molt pràctic.", new DateTime(2026, 3, 4, 10, 0, 0, 0, DateTimeKind.Utc), 2, 5, 5, 4, 5 },
                    { 5, "Està bé.", new DateTime(2026, 3, 5, 10, 0, 0, 0, DateTimeKind.Utc), 3, 3, 3, 4, 1 },
                    { 6, "Bona ubicació.", new DateTime(2026, 3, 6, 10, 0, 0, 0, DateTimeKind.Utc), 3, 4, 4, 3, 4 },
                    { 7, "Es podria millorar.", new DateTime(2026, 3, 7, 10, 0, 0, 0, DateTimeKind.Utc), 4, 3, 2, 3, 2 },
                    { 8, "Acceptable.", new DateTime(2026, 3, 8, 10, 0, 0, 0, DateTimeKind.Utc), 4, 4, 3, 4, 5 },
                    { 9, "Excel·lent.", new DateTime(2026, 3, 9, 10, 0, 0, 0, DateTimeKind.Utc), 5, 5, 5, 5, 1 },
                    { 10, "Molt recomanable.", new DateTime(2026, 3, 10, 10, 0, 0, 0, DateTimeKind.Utc), 5, 4, 4, 5, 3 },
                    { 11, "Tot correcte.", new DateTime(2026, 3, 11, 10, 0, 0, 0, DateTimeKind.Utc), 6, 4, 4, 4, 2 },
                    { 12, "Bona opció.", new DateTime(2026, 3, 12, 10, 0, 0, 0, DateTimeKind.Utc), 7, 3, 3, 4, 3 },
                    { 13, "Necessita millores.", new DateTime(2026, 3, 13, 10, 0, 0, 0, DateTimeKind.Utc), 8, 2, 2, 3, 4 },
                    { 14, "Molt bona experiència.", new DateTime(2026, 3, 14, 10, 0, 0, 0, DateTimeKind.Utc), 9, 5, 4, 5, 5 },
                    { 15, "Molt correcte.", new DateTime(2026, 3, 15, 10, 0, 0, 0, DateTimeKind.Utc), 10, 4, 4, 4, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Llocs_IdCreador",
                table: "Llocs",
                column: "IdCreador");

            migrationBuilder.CreateIndex(
                name: "IX_Llocs_Latitud_Longitud",
                table: "Llocs",
                columns: new[] { "Latitud", "Longitud" });

            migrationBuilder.CreateIndex(
                name: "IX_Llocs_ZonaId",
                table: "Llocs",
                column: "ZonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Ressenyes_LlocId_UsuariId",
                table: "Ressenyes",
                columns: new[] { "LlocId", "UsuariId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ressenyes_UsuariId",
                table: "Ressenyes",
                column: "UsuariId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuaris_Email",
                table: "Usuaris",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuaris_NomUsuari",
                table: "Usuaris",
                column: "NomUsuari",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zones_IdZonaPare",
                table: "Zones",
                column: "IdZonaPare");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ressenyes");

            migrationBuilder.DropTable(
                name: "Llocs");

            migrationBuilder.DropTable(
                name: "Usuaris");

            migrationBuilder.DropTable(
                name: "Zones");
        }
    }
}
