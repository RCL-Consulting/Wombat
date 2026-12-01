using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// T272: an MSF question's scale is a foreign key to EntrustmentScales, ON DELETE RESTRICT, so a scale a question is
    /// answered on cannot be deleted, and a question cannot name a scale that does not exist.
    /// </summary>
    /// <inheritdoc />
    public partial class T272_MsfQuestionScaleForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // A question naming a scale that is gone could not take the key. Nothing the product creates names one
            // (MsfRatingScale), so none should; one that does is answered on the default points from here, as a question
            // naming no scale is, which is what its respondents' page already fell back to.
            migrationBuilder.Sql(
                "UPDATE \"MsfQuestions\" SET \"ScaleId\" = NULL WHERE \"ScaleId\" IS NOT NULL " +
                "AND NOT EXISTS (SELECT 1 FROM \"EntrustmentScales\" AS s WHERE s.\"Id\" = \"MsfQuestions\".\"ScaleId\");");

            migrationBuilder.CreateIndex(
                name: "IX_MsfQuestions_ScaleId",
                table: "MsfQuestions",
                column: "ScaleId");

            migrationBuilder.AddForeignKey(
                name: "FK_MsfQuestions_EntrustmentScales_ScaleId",
                table: "MsfQuestions",
                column: "ScaleId",
                principalTable: "EntrustmentScales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MsfQuestions_EntrustmentScales_ScaleId",
                table: "MsfQuestions");

            migrationBuilder.DropIndex(
                name: "IX_MsfQuestions_ScaleId",
                table: "MsfQuestions");
        }
    }
}
