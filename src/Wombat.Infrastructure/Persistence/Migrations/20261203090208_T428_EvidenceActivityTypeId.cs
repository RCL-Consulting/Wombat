using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T428_EvidenceActivityTypeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActivityTypeId",
                table: "CommitteeEvidenceItems",
                type: "integer",
                nullable: true);

            // An activity's type never changes, so a line that still names an existing activity takes that activity's
            // type: a fact, not a guess. A line whose activity is gone (erased) stays null and groups by its frozen name,
            // as every line did before T428.
            migrationBuilder.Sql("""
                UPDATE "CommitteeEvidenceItems" AS evidence
                SET "ActivityTypeId" = activity."ActivityTypeId"
                FROM "Activities" AS activity
                WHERE evidence."ActivityId" = activity."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityTypeId",
                table: "CommitteeEvidenceItems");
        }
    }
}
