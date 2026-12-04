using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class T153_MsfCampaignInstitution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Every campaign is run by the institution its trainee trained at when it was raised (T153, D63). Until now
            // it carried none, and who ran it was read off the trainee's preferred profile today, so a campaign moved with
            // a trainee who changed institution. The column is added empty and stamped from the trainee's profiles: the
            // profile in force on the South African day the campaign was created (started on or before it, and ended on
            // or after it; an inactive profile with no recorded end was in force on no day), the active one first, then
            // the latest start, then the newest; failing that, the preferred profile (the active one, else the newest),
            // which is who ran the campaign until this migration. The scaffolded default of 0 is gone: it would
            // fail the foreign key without naming the campaign. A campaign whose trainee holds no profile at all cannot
            // be placed, so this stops and names it rather than guess (T182's rule).
            migrationBuilder.AddColumn<int>(
                name: "InstitutionId",
                table: "MsfCampaigns",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "MsfCampaigns" AS campaign
                SET "InstitutionId" = (
                    SELECT placed."InstitutionId"
                    FROM (
                        SELECT
                            profile."InstitutionId",
                            profile."IsActive",
                            profile."ProgrammeStartDate",
                            profile."Id",
                            profile."ProgrammeStartDate" <= (campaign."CreatedOn" AT TIME ZONE 'Africa/Johannesburg')::date
                            AND CASE
                                    WHEN COALESCE(profile."CompletedOn", profile."DeactivatedOn") IS NOT NULL
                                        THEN COALESCE(profile."CompletedOn", profile."DeactivatedOn")
                                             >= (campaign."CreatedOn" AT TIME ZONE 'Africa/Johannesburg')::date
                                    ELSE profile."IsActive"
                                END AS "InForce"
                        FROM "TraineeProfiles" AS profile
                        WHERE profile."UserId" = campaign."SubjectUserId") AS placed
                    ORDER BY
                        placed."InForce" DESC,
                        placed."IsActive" DESC,
                        CASE WHEN placed."InForce" THEN placed."ProgrammeStartDate" END DESC NULLS LAST,
                        placed."Id" DESC
                    LIMIT 1);
                """);

            migrationBuilder.Sql(
                """
                DO $$
                DECLARE unstamped text;
                BEGIN
                    SELECT string_agg("Id"::text, ', ' ORDER BY "Id") INTO unstamped
                    FROM "MsfCampaigns" WHERE "InstitutionId" IS NULL;
                    IF unstamped IS NOT NULL THEN
                        RAISE EXCEPTION 'T153: MSF campaign(s) % are about a trainee with no trainee profile, so the institution that runs them cannot be read. Set "MsfCampaigns"."InstitutionId" on each, or delete them, before this migration runs.', unstamped;
                    END IF;
                END $$;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "InstitutionId",
                table: "MsfCampaigns",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsfCampaigns_InstitutionId_State",
                table: "MsfCampaigns",
                columns: new[] { "InstitutionId", "State" });

            migrationBuilder.AddForeignKey(
                name: "FK_MsfCampaigns_Institutions_InstitutionId",
                table: "MsfCampaigns",
                column: "InstitutionId",
                principalTable: "Institutions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MsfCampaigns_Institutions_InstitutionId",
                table: "MsfCampaigns");

            migrationBuilder.DropIndex(
                name: "IX_MsfCampaigns_InstitutionId_State",
                table: "MsfCampaigns");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                table: "MsfCampaigns");
        }
    }
}
