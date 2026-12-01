using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// T179: an activity type's instrument is staged with its draft (<c>ActivityTypes.StagingWbaToolKey</c>) and versioned
    /// (<c>ActivityTypeVersions.WbaToolKey</c>), so a saved draft changes no classification and no gate verdict, and a
    /// publish changes them only for activities pinned to the new version.
    /// </summary>
    /// <inheritdoc />
    public partial class T179_StagedVersionedWbaToolKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WbaToolKey",
                table: "ActivityTypeVersions",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StagingWbaToolKey",
                table: "ActivityTypes",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            // Every version takes its type's key. Until T179 the key was the type's alone, so the type's current key is
            // the only one any of its versions has been judged and labelled by since the save that set it; there is no
            // older value to recover. Nothing is live (CLAUDE.md), so the scenario rows simply read it from here on.
            migrationBuilder.Sql(
                "UPDATE \"ActivityTypeVersions\" AS v SET \"WbaToolKey\" = t.\"WbaToolKey\" " +
                "FROM \"ActivityTypes\" AS t WHERE v.\"ActivityTypeId\" = t.\"Id\";");

            // A draft in flight stages the key the type has now, which is what its save wrote: publishing it keeps it.
            migrationBuilder.Sql(
                "UPDATE \"ActivityTypes\" SET \"StagingWbaToolKey\" = \"WbaToolKey\" " +
                "WHERE \"StagingSchemaJson\" IS NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WbaToolKey",
                table: "ActivityTypeVersions");

            migrationBuilder.DropColumn(
                name: "StagingWbaToolKey",
                table: "ActivityTypes");
        }
    }
}
