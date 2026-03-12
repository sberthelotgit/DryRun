using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DryRun.Migrations
{
    /// <inheritdoc />
    public partial class AutoId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_dryRuns",
                table: "dryRuns");

            migrationBuilder.RenameTable(
                name: "dryRuns",
                newName: "runs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_runs",
                table: "runs",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_runs",
                table: "runs");

            migrationBuilder.RenameTable(
                name: "runs",
                newName: "dryRuns");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dryRuns",
                table: "dryRuns",
                column: "Id");
        }
    }
}
