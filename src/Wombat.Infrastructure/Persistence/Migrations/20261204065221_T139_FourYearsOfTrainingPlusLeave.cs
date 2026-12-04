using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// T139: a programme is 48 months of training, pushed out by recorded leave (the College's answer, EPA-PROGRAMME § 3F,
    /// the follow-up's question 3). Drops <c>CurriculumItems.WindowMonths</c>, whose one reader made a four-year registrar's
    /// completion one year away; adds <c>TraineeLeaves</c>; and writes every profile's expected completion by the rule, the
    /// day before its start's date 48 months on (no profile holds leave yet). Nothing is live, so the dates typed before are
    /// not kept: the rule is the only writer now.
    /// </summary>
    public partial class T139_FourYearsOfTrainingPlusLeave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WindowMonths",
                table: "CurriculumItems");

            migrationBuilder.CreateTable(
                name: "TraineeLeaves",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TraineeProfileId = table.Column<int>(type: "integer", nullable: false),
                    FromDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ToDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraineeLeaves", x => x.Id);
                    table.CheckConstraint("CK_TraineeLeaves_Kind", "\"Kind\" IN (0, 1)");
                    table.CheckConstraint("CK_TraineeLeaves_ToNotBeforeFrom", "\"ToDate\" >= \"FromDate\"");
                    table.ForeignKey(
                        name: "FK_TraineeLeaves_TraineeProfiles_TraineeProfileId",
                        column: x => x.TraineeProfileId,
                        principalTable: "TraineeProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TraineeLeaves_TraineeProfileId_FromDate",
                table: "TraineeLeaves",
                columns: new[] { "TraineeProfileId", "FromDate" });

            // ProgrammeLength.ExpectedCompletion with no leave. Postgres keeps the day of the month across 48 months, and
            // clamps a 29 February that has none to the 28th, as DateOnly.AddMonths does.
            migrationBuilder.Sql(
                """
                UPDATE "TraineeProfiles"
                SET "ExpectedCompletionDate" = ("ProgrammeStartDate" + INTERVAL '48 months' - INTERVAL '1 day')::date;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TraineeLeaves");

            migrationBuilder.AddColumn<int>(
                name: "WindowMonths",
                table: "CurriculumItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
