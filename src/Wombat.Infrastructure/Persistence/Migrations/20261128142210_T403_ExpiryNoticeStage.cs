using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T403_ExpiryNoticeStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastExpiryReminderSentOn",
                table: "EntrustmentDecisions");

            migrationBuilder.AddColumn<int>(
                name: "ExpiryNoticeSent",
                table: "EntrustmentDecisions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryNoticeSent",
                table: "EntrustmentDecisions");

            migrationBuilder.AddColumn<DateOnly>(
                name: "LastExpiryReminderSentOn",
                table: "EntrustmentDecisions",
                type: "date",
                nullable: true);
        }
    }
}
