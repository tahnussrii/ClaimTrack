using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimTrack.Api.Migrations;

/// <inheritdoc />
public partial class _20261201070201_AddClaimsOfficerAssignment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AssignedOfficerId",
            table: "Claims",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Market",
            table: "Claims",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "ClaimsOfficers",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false),
                Market = table.Column<string>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClaimsOfficers", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Claims_AssignedOfficerId",
            table: "Claims",
            column: "AssignedOfficerId");

        migrationBuilder.AddForeignKey(
            name: "FK_Claims_ClaimsOfficers_AssignedOfficerId",
            table: "Claims",
            column: "AssignedOfficerId",
            principalTable: "ClaimsOfficers",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Claims_ClaimsOfficers_AssignedOfficerId",
            table: "Claims");

        migrationBuilder.DropTable(
            name: "ClaimsOfficers");

        migrationBuilder.DropIndex(
            name: "IX_Claims_AssignedOfficerId",
            table: "Claims");

        migrationBuilder.DropColumn(
            name: "AssignedOfficerId",
            table: "Claims");

        migrationBuilder.DropColumn(
            name: "Market",
            table: "Claims");
    }
}
