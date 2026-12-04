using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T438_InstitutionReviewDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SemesterOneReviewDay",
                table: "Institutions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SemesterOneReviewMonth",
                table: "Institutions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Institutions_SemesterOneReview",
                table: "Institutions",
                sql: "(\"SemesterOneReviewMonth\" IS NULL AND \"SemesterOneReviewDay\" IS NULL) OR (\"SemesterOneReviewMonth\" IS NOT NULL AND \"SemesterOneReviewDay\" IS NOT NULL AND \"SemesterOneReviewMonth\" BETWEEN 4 AND 9 AND \"SemesterOneReviewDay\" >= 1 AND \"SemesterOneReviewDay\" <= CASE WHEN \"SemesterOneReviewMonth\" IN (4, 6, 9) THEN 30 ELSE 31 END)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Institutions_SemesterOneReview",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "SemesterOneReviewDay",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "SemesterOneReviewMonth",
                table: "Institutions");
        }
    }
}
