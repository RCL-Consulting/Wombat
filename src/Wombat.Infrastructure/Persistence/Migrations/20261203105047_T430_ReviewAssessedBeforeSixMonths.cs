using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T430_ReviewAssessedBeforeSixMonths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AssessedBeforeSixMonths",
                table: "CommitteeReviews",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SixMonthsEndOn",
                table: "CommitteeReviews",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssessedBeforeSixMonths",
                table: "CommitteeReviews");

            migrationBuilder.DropColumn(
                name: "SixMonthsEndOn",
                table: "CommitteeReviews");
        }
    }
}
