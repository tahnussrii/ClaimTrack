using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimTrack.Api.Migrations;

/// <inheritdoc />
public partial class _20261201080310_AddClaimFinancialInformation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "ClaimedAmount",
            table: "Claims",
            type: "TEXT",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<string>(
            name: "CurrencyCode",
            table: "Claims",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ClaimedAmount",
            table: "Claims");

        migrationBuilder.DropColumn(
            name: "CurrencyCode",
            table: "Claims");
    }
}
