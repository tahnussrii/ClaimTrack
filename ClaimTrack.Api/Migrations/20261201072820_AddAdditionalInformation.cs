using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimTrack.Api.Migrations;

/// <inheritdoc />
public partial class _20261201072820_AddAdditionalInformation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AdditionalInformationRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClaimId = table.Column<int>(type: "INTEGER", nullable: false),
                RequestedByOfficerId = table.Column<int>(type: "INTEGER", nullable: false),
                RequestMessage = table.Column<string>(type: "TEXT", nullable: false),
                RequestedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ResponseMessage = table.Column<string>(type: "TEXT", nullable: true),
                RespondedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AdditionalInformationRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_AdditionalInformationRequests_ClaimsOfficers_RequestedByOfficerId",
                    column: x => x.RequestedByOfficerId,
                    principalTable: "ClaimsOfficers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AdditionalInformationRequests_Claims_ClaimId",
                    column: x => x.ClaimId,
                    principalTable: "Claims",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AdditionalInformationRequests_ClaimId",
            table: "AdditionalInformationRequests",
            column: "ClaimId");

        migrationBuilder.CreateIndex(
            name: "IX_AdditionalInformationRequests_RequestedByOfficerId",
            table: "AdditionalInformationRequests",
            column: "RequestedByOfficerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AdditionalInformationRequests");
    }
}
