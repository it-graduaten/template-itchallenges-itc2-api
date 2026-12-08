using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportclubAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Betalingen_Leden_LidId",
                table: "Betalingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Betalingen_Lidmaatschapsformules_FormuleId",
                table: "Betalingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Leden_Lidmaatschapsformules_FormuleId",
                table: "Leden");

            migrationBuilder.DropForeignKey(
                name: "FK_Teamlidmaatschappen_Leden_LidId",
                table: "Teamlidmaatschappen");

            migrationBuilder.DropForeignKey(
                name: "FK_Teamlidmaatschappen_Teams_TeamId",
                table: "Teamlidmaatschappen");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Sporten_SportId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Coaches_CoachId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Faciliteiten_FaciliteitId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Teams_TeamId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingsdeelnames_Leden_LidId",
                table: "Trainingsdeelnames");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingsdeelnames_Trainingen_TrainingId",
                table: "Trainingsdeelnames");

            migrationBuilder.AddForeignKey(
                name: "FK_Betalingen_Leden_LidId",
                table: "Betalingen",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Betalingen_Lidmaatschapsformules_FormuleId",
                table: "Betalingen",
                column: "FormuleId",
                principalTable: "Lidmaatschapsformules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Leden_Lidmaatschapsformules_FormuleId",
                table: "Leden",
                column: "FormuleId",
                principalTable: "Lidmaatschapsformules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teamlidmaatschappen_Leden_LidId",
                table: "Teamlidmaatschappen",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teamlidmaatschappen_Teams_TeamId",
                table: "Teamlidmaatschappen",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Sporten_SportId",
                table: "Teams",
                column: "SportId",
                principalTable: "Sporten",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Coaches_CoachId",
                table: "Trainingen",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Faciliteiten_FaciliteitId",
                table: "Trainingen",
                column: "FaciliteitId",
                principalTable: "Faciliteiten",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Teams_TeamId",
                table: "Trainingen",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingsdeelnames_Leden_LidId",
                table: "Trainingsdeelnames",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingsdeelnames_Trainingen_TrainingId",
                table: "Trainingsdeelnames",
                column: "TrainingId",
                principalTable: "Trainingen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Betalingen_Leden_LidId",
                table: "Betalingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Betalingen_Lidmaatschapsformules_FormuleId",
                table: "Betalingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Leden_Lidmaatschapsformules_FormuleId",
                table: "Leden");

            migrationBuilder.DropForeignKey(
                name: "FK_Teamlidmaatschappen_Leden_LidId",
                table: "Teamlidmaatschappen");

            migrationBuilder.DropForeignKey(
                name: "FK_Teamlidmaatschappen_Teams_TeamId",
                table: "Teamlidmaatschappen");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Sporten_SportId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Coaches_CoachId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Faciliteiten_FaciliteitId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingen_Teams_TeamId",
                table: "Trainingen");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingsdeelnames_Leden_LidId",
                table: "Trainingsdeelnames");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainingsdeelnames_Trainingen_TrainingId",
                table: "Trainingsdeelnames");

            migrationBuilder.AddForeignKey(
                name: "FK_Betalingen_Leden_LidId",
                table: "Betalingen",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Betalingen_Lidmaatschapsformules_FormuleId",
                table: "Betalingen",
                column: "FormuleId",
                principalTable: "Lidmaatschapsformules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Leden_Lidmaatschapsformules_FormuleId",
                table: "Leden",
                column: "FormuleId",
                principalTable: "Lidmaatschapsformules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teamlidmaatschappen_Leden_LidId",
                table: "Teamlidmaatschappen",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teamlidmaatschappen_Teams_TeamId",
                table: "Teamlidmaatschappen",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Sporten_SportId",
                table: "Teams",
                column: "SportId",
                principalTable: "Sporten",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Coaches_CoachId",
                table: "Trainingen",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Faciliteiten_FaciliteitId",
                table: "Trainingen",
                column: "FaciliteitId",
                principalTable: "Faciliteiten",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingen_Teams_TeamId",
                table: "Trainingen",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingsdeelnames_Leden_LidId",
                table: "Trainingsdeelnames",
                column: "LidId",
                principalTable: "Leden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainingsdeelnames_Trainingen_TrainingId",
                table: "Trainingsdeelnames",
                column: "TrainingId",
                principalTable: "Trainingen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
