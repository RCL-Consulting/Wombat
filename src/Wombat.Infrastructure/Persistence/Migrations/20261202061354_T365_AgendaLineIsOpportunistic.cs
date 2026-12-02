using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T365_AgendaLineIsOpportunistic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOpportunistic",
                table: "CommitteeAgendaLines",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // T365: the lines already planned take the flag their curriculum item carries now; a chair's line (Origin 2)
            // stays false. Scenario data only, so the item's current value is the line's.
            migrationBuilder.Sql(
                """
                UPDATE "CommitteeAgendaLines" AS line
                SET "IsOpportunistic" = item."DecisionIsOpportunistic"
                FROM "CurriculumItems" AS item
                WHERE item."Id" = line."CurriculumItemId" AND line."Origin" = 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOpportunistic",
                table: "CommitteeAgendaLines");
        }
    }
}
