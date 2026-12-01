using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wombat.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// T344: an activity carries Postgres's xmin as its concurrency token, so a draft save and a move that read the same row
    /// cannot both commit. The model change only; there is no DDL.
    /// </summary>
    /// <inheritdoc />
    public partial class T344_ActivityConcurrencyToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // EF generated an AddColumn for "xmin" on Activities and it has been REMOVED by hand, deliberately, as T121's
            // and T387's were: xmin is a PostgreSQL system column on every table, so adding it fails ("column name xmin
            // conflicts with a system column name"). ActivityConfiguration maps it as a shadow concurrency token because it
            // already exists; there is no DDL to write. The migration exists so that the snapshot carries the token.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
