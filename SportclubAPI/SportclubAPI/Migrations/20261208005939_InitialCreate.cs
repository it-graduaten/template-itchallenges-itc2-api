using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportclubAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Coaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coaches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Faciliteiten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    Locatie = table.Column<string>(type: "text", nullable: false),
                    Capaciteit = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faciliteiten", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lidmaatschapsformules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    Prijs = table.Column<decimal>(type: "numeric", nullable: false),
                    DuurInMaanden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lidmaatschapsformules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sporten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    Beschrijving = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sporten", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    FormuleId = table.Column<int>(type: "integer", nullable: false),
                    GeldigVanaf = table.Column<DateOnly>(type: "date", nullable: false),
                    GeldigTot = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Leden_Lidmaatschapsformules_FormuleId",
                        column: x => x.FormuleId,
                        principalTable: "Lidmaatschapsformules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    SportId = table.Column<int>(type: "integer", nullable: false),
                    CoachId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teams_Coaches_CoachId",
                        column: x => x.CoachId,
                        principalTable: "Coaches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teams_Sporten_SportId",
                        column: x => x.SportId,
                        principalTable: "Sporten",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Betalingen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LidId = table.Column<int>(type: "integer", nullable: false),
                    FormuleId = table.Column<int>(type: "integer", nullable: false),
                    Bedrag = table.Column<decimal>(type: "numeric", nullable: false),
                    BetaaldOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Referentie = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Betalingen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Betalingen_Leden_LidId",
                        column: x => x.LidId,
                        principalTable: "Leden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Betalingen_Lidmaatschapsformules_FormuleId",
                        column: x => x.FormuleId,
                        principalTable: "Lidmaatschapsformules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teamlidmaatschappen",
                columns: table => new
                {
                    LidId = table.Column<int>(type: "integer", nullable: false),
                    TeamId = table.Column<int>(type: "integer", nullable: false),
                    LidSinds = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teamlidmaatschappen", x => new { x.LidId, x.TeamId });
                    table.ForeignKey(
                        name: "FK_Teamlidmaatschappen_Leden_LidId",
                        column: x => x.LidId,
                        principalTable: "Leden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teamlidmaatschappen_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trainingen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeamId = table.Column<int>(type: "integer", nullable: false),
                    CoachId = table.Column<int>(type: "integer", nullable: false),
                    FaciliteitId = table.Column<int>(type: "integer", nullable: false),
                    Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Einde = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Capaciteit = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainingen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainingen_Coaches_CoachId",
                        column: x => x.CoachId,
                        principalTable: "Coaches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Trainingen_Faciliteiten_FaciliteitId",
                        column: x => x.FaciliteitId,
                        principalTable: "Faciliteiten",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Trainingen_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trainingsdeelnames",
                columns: table => new
                {
                    TrainingId = table.Column<int>(type: "integer", nullable: false),
                    LidId = table.Column<int>(type: "integer", nullable: false),
                    IngeschrevenOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Inschrijfstatus = table.Column<int>(type: "integer", nullable: false),
                    Aanwezigheidsstatus = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainingsdeelnames", x => new { x.TrainingId, x.LidId });
                    table.ForeignKey(
                        name: "FK_Trainingsdeelnames_Leden_LidId",
                        column: x => x.LidId,
                        principalTable: "Leden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Trainingsdeelnames_Trainingen_TrainingId",
                        column: x => x.TrainingId,
                        principalTable: "Trainingen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Coaches",
                columns: new[] { "Id", "Email", "Naam" },
                values: new object[,]
                {
                    { 1, "iris.vandijk@example.com", "Iris van Dijk" },
                    { 2, "thomas.bakker@example.com", "Thomas Bakker" },
                    { 3, "fatima.elamrani@example.com", "Fatima El Amrani" }
                });

            migrationBuilder.InsertData(
                table: "Faciliteiten",
                columns: new[] { "Id", "Capaciteit", "Locatie", "Naam" },
                values: new object[,]
                {
                    { 1, 24, "Sportcomplex Noord, basketbalveld 1", "Sporthal Noord - veld 1" },
                    { 2, 16, "Sportcomplex Noord, zaal 2", "Sporthal Noord - zaal 2" },
                    { 3, 20, "Sportcomplex Zuid, volleybalveld A", "Sporthal Zuid - veld A" }
                });

            migrationBuilder.InsertData(
                table: "Lidmaatschapsformules",
                columns: new[] { "Id", "DuurInMaanden", "Naam", "Prijs" },
                values: new object[,]
                {
                    { 1, 12, "Jeugd jaarlidmaatschap", 240.00m },
                    { 2, 12, "Senior jaarlidmaatschap", 360.00m }
                });

            migrationBuilder.InsertData(
                table: "Sporten",
                columns: new[] { "Id", "Beschrijving", "Naam" },
                values: new object[,]
                {
                    { 1, "Jeugd- en seniorenteams trainen en spelen competitie.", "Basketbal" },
                    { 2, "Seniorenteams trainen en spelen competitie.", "Volleybal" }
                });

            migrationBuilder.InsertData(
                table: "Leden",
                columns: new[] { "Id", "Email", "FormuleId", "GeldigTot", "GeldigVanaf", "Naam" },
                values: new object[,]
                {
                    { 1, "noor.devries@example.com", 1, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "Noor de Vries" },
                    { 2, "daan.jansen@example.com", 1, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "Daan Jansen" },
                    { 3, "milan.bakker@example.com", 1, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "Milan Bakker" },
                    { 4, "sara.willems@example.com", 2, new DateOnly(2027, 7, 31), new DateOnly(2026, 8, 1), "Sara Willems" },
                    { 5, "lotte.peeters@example.com", 2, new DateOnly(2027, 7, 31), new DateOnly(2026, 8, 1), "Lotte Peeters" },
                    { 6, "amira.haddad@example.com", 2, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "Amira Haddad" },
                    { 7, "emma.visser@example.com", 2, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "Emma Visser" }
                });

            migrationBuilder.InsertData(
                table: "Teams",
                columns: new[] { "Id", "CoachId", "Naam", "SportId" },
                values: new object[,]
                {
                    { 1, 1, "Dames A", 1 },
                    { 2, 2, "Jongens U18", 1 },
                    { 3, 3, "Dames 1", 2 }
                });

            migrationBuilder.InsertData(
                table: "Betalingen",
                columns: new[] { "Id", "Bedrag", "BetaaldOp", "FormuleId", "LidId", "Referentie" },
                values: new object[,]
                {
                    { 1, 240.00m, new DateTime(2026, 8, 14, 8, 42, 0, 0, DateTimeKind.Utc), 1, 1, "SC-2026-0001" },
                    { 2, 240.00m, new DateTime(2026, 8, 14, 9, 5, 0, 0, DateTimeKind.Utc), 1, 2, "SC-2026-0002" },
                    { 3, 240.00m, new DateTime(2026, 8, 18, 17, 50, 0, 0, DateTimeKind.Utc), 1, 3, "SC-2026-0003" },
                    { 4, 360.00m, new DateTime(2026, 7, 20, 13, 15, 0, 0, DateTimeKind.Utc), 2, 4, "SC-2026-0004" },
                    { 5, 360.00m, new DateTime(2026, 7, 22, 18, 12, 0, 0, DateTimeKind.Utc), 2, 5, "SC-2026-0005" },
                    { 6, 360.00m, new DateTime(2026, 8, 19, 20, 24, 0, 0, DateTimeKind.Utc), 2, 6, "SC-2026-0006" },
                    { 7, 360.00m, new DateTime(2026, 8, 21, 10, 10, 0, 0, DateTimeKind.Utc), 2, 7, "SC-2026-0007" }
                });

            migrationBuilder.InsertData(
                table: "Teamlidmaatschappen",
                columns: new[] { "LidId", "TeamId", "LidSinds" },
                values: new object[,]
                {
                    { 1, 2, new DateOnly(2026, 9, 1) },
                    { 2, 2, new DateOnly(2026, 9, 1) },
                    { 3, 2, new DateOnly(2026, 9, 1) },
                    { 4, 1, new DateOnly(2026, 8, 1) },
                    { 4, 3, new DateOnly(2026, 9, 15) },
                    { 5, 1, new DateOnly(2026, 8, 1) },
                    { 6, 3, new DateOnly(2026, 9, 1) },
                    { 7, 3, new DateOnly(2026, 9, 1) }
                });

            migrationBuilder.InsertData(
                table: "Trainingen",
                columns: new[] { "Id", "Capaciteit", "CoachId", "Einde", "FaciliteitId", "Start", "Status", "TeamId" },
                values: new object[,]
                {
                    { 1, 14, 1, new DateTime(2026, 12, 2, 19, 30, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 12, 2, 18, 0, 0, 0, DateTimeKind.Utc), 0, 1 },
                    { 2, 2, 2, new DateTime(2026, 12, 9, 17, 30, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 12, 9, 16, 0, 0, 0, DateTimeKind.Utc), 0, 2 },
                    { 3, 16, 3, new DateTime(2026, 12, 10, 19, 30, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 12, 10, 18, 0, 0, 0, DateTimeKind.Utc), 0, 3 },
                    { 4, 14, 2, new DateTime(2026, 12, 11, 19, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 12, 11, 17, 30, 0, 0, DateTimeKind.Utc), 1, 1 }
                });

            migrationBuilder.InsertData(
                table: "Trainingsdeelnames",
                columns: new[] { "LidId", "TrainingId", "Aanwezigheidsstatus", "IngeschrevenOp", "Inschrijfstatus" },
                values: new object[,]
                {
                    { 4, 1, 1, new DateTime(2026, 11, 26, 9, 2, 0, 0, DateTimeKind.Utc), 0 },
                    { 5, 1, 2, new DateTime(2026, 11, 26, 9, 14, 0, 0, DateTimeKind.Utc), 0 },
                    { 1, 2, 0, new DateTime(2026, 12, 2, 14, 12, 0, 0, DateTimeKind.Utc), 0 },
                    { 2, 2, 0, new DateTime(2026, 12, 2, 14, 28, 0, 0, DateTimeKind.Utc), 0 },
                    { 3, 2, 0, new DateTime(2026, 12, 3, 17, 3, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 3, 0, new DateTime(2026, 12, 4, 10, 6, 0, 0, DateTimeKind.Utc), 0 },
                    { 6, 3, 0, new DateTime(2026, 12, 4, 10, 18, 0, 0, DateTimeKind.Utc), 0 },
                    { 7, 3, 0, new DateTime(2026, 12, 4, 10, 31, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Betalingen_FormuleId",
                table: "Betalingen",
                column: "FormuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Betalingen_LidId",
                table: "Betalingen",
                column: "LidId");

            migrationBuilder.CreateIndex(
                name: "IX_Betalingen_Referentie",
                table: "Betalingen",
                column: "Referentie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Leden_FormuleId",
                table: "Leden",
                column: "FormuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Teamlidmaatschappen_TeamId",
                table: "Teamlidmaatschappen",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_CoachId",
                table: "Teams",
                column: "CoachId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_SportId",
                table: "Teams",
                column: "SportId");

            migrationBuilder.CreateIndex(
                name: "IX_Trainingen_CoachId",
                table: "Trainingen",
                column: "CoachId");

            migrationBuilder.CreateIndex(
                name: "IX_Trainingen_FaciliteitId",
                table: "Trainingen",
                column: "FaciliteitId");

            migrationBuilder.CreateIndex(
                name: "IX_Trainingen_TeamId",
                table: "Trainingen",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Trainingsdeelnames_LidId",
                table: "Trainingsdeelnames",
                column: "LidId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Betalingen");

            migrationBuilder.DropTable(
                name: "Teamlidmaatschappen");

            migrationBuilder.DropTable(
                name: "Trainingsdeelnames");

            migrationBuilder.DropTable(
                name: "Leden");

            migrationBuilder.DropTable(
                name: "Trainingen");

            migrationBuilder.DropTable(
                name: "Lidmaatschapsformules");

            migrationBuilder.DropTable(
                name: "Faciliteiten");

            migrationBuilder.DropTable(
                name: "Teams");

            migrationBuilder.DropTable(
                name: "Coaches");

            migrationBuilder.DropTable(
                name: "Sporten");
        }
    }
}
