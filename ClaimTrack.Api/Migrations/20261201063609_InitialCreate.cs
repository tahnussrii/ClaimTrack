using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimTrack.Api.Migrations;

/// <inheritdoc />
public partial class _20261201063609_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Claims",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClaimNumber = table.Column<string>(type: "TEXT", nullable: false),
                ClaimantName = table.Column<string>(type: "TEXT", nullable: false),
                ClaimantEmail = table.Column<string>(type: "TEXT", nullable: false),
                IncidentDescription = table.Column<string>(type: "TEXT", nullable: false),
                IncidentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Claims", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Claims");
    }
}
