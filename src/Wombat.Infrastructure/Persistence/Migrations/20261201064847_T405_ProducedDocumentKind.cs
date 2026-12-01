using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T405_ProducedDocumentKind : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArchiveFileName",
                table: "PortfolioExports",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DataRightsRequestId",
                table: "PortfolioExports",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntrustmentDecisionId",
                table: "PortfolioExports",
                type: "integer",
                nullable: true);

            // Every row recorded before T405 is a portfolio export (ProducedDocumentKind.Portfolio = 1), not 0.
            migrationBuilder.AddColumn<int>(
                name: "Kind",
                table: "PortfolioExports",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioExports_ContentHash_Kind",
                table: "PortfolioExports",
                columns: new[] { "ContentHash", "Kind" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PortfolioExports_ContentHash_Kind",
                table: "PortfolioExports");

            migrationBuilder.DropColumn(
                name: "ArchiveFileName",
                table: "PortfolioExports");

            migrationBuilder.DropColumn(
                name: "DataRightsRequestId",
                table: "PortfolioExports");

            migrationBuilder.DropColumn(
                name: "EntrustmentDecisionId",
                table: "PortfolioExports");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "PortfolioExports");
        }
    }
}
