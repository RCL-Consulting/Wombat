using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T359_ReminderPerAssessor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityReminders_ActivityId_SentOnDay",
                table: "ActivityReminders");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReminders_ActivityId_AssessorUserId_SentOnDay",
                table: "ActivityReminders",
                columns: new[] { "ActivityId", "AssessorUserId", "SentOnDay" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ActivityReminders_ActivityId_AssessorUserId_SentOnDay",
                table: "ActivityReminders");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReminders_ActivityId_SentOnDay",
                table: "ActivityReminders",
                columns: new[] { "ActivityId", "SentOnDay" },
                unique: true);
        }
    }
}
