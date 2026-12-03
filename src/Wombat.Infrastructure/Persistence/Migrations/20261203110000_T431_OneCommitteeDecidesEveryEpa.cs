using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// T431: one committee decides every EPA. The College's answer to Q13 (2026-12-03): "Each university will set up their
    /// own CCC – this includes neonatal. The neonatal EPAs will be evaluated by the same CCC." The decision-body vocabulary
    /// (the neonatal CCC), the curriculum items' tag on EPAs 4 and 5 and the panels' tag go, with their foreign keys and
    /// the one-panel-per-body index. Destructive: nothing is live. Down restores the shape only, not the neonatal row or
    /// any tag.
    /// </summary>
    public partial class T431_OneCommitteeDecidesEveryEpa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CurriculumItems_DecisionBodies_DecisionBodyKey",
                table: "CurriculumItems");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionPanels_DecisionBodies_DecisionBodyKey",
                table: "DecisionPanels");

            migrationBuilder.DropTable(
                name: "DecisionBodies");

            migrationBuilder.DropIndex(
                name: "IX_DecisionPanels_DecisionBodyKey",
                table: "DecisionPanels");

            migrationBuilder.DropIndex(
                name: "IX_DecisionPanels_InstitutionId_SpecialityId_DecisionBodyKey",
                table: "DecisionPanels");

            migrationBuilder.DropIndex(
                name: "IX_CurriculumItems_DecisionBodyKey",
                table: "CurriculumItems");

            migrationBuilder.DropColumn(
                name: "DecisionBodyKey",
                table: "DecisionPanels");

            migrationBuilder.DropColumn(
                name: "DecisionBodyKey",
                table: "CurriculumItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DecisionBodyKey",
                table: "DecisionPanels",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionBodyKey",
                table: "CurriculumItems",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DecisionBodies",
                columns: table => new
                {
                    Key = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionBodies", x => x.Key);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DecisionPanels_DecisionBodyKey",
                table: "DecisionPanels",
                column: "DecisionBodyKey");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionPanels_InstitutionId_SpecialityId_DecisionBodyKey",
                table: "DecisionPanels",
                columns: new[] { "InstitutionId", "SpecialityId", "DecisionBodyKey" },
                unique: true,
                filter: "\"DecisionBodyKey\" IS NOT NULL")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_CurriculumItems_DecisionBodyKey",
                table: "CurriculumItems",
                column: "DecisionBodyKey");

            migrationBuilder.AddForeignKey(
                name: "FK_CurriculumItems_DecisionBodies_DecisionBodyKey",
                table: "CurriculumItems",
                column: "DecisionBodyKey",
                principalTable: "DecisionBodies",
                principalColumn: "Key",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionPanels_DecisionBodies_DecisionBodyKey",
                table: "DecisionPanels",
                column: "DecisionBodyKey",
                principalTable: "DecisionBodies",
                principalColumn: "Key",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
