using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TempPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_Contractors_AcceptedById",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_AcceptedById",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "AcceptedById",
                table: "Jobs");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_AcceptedByContractorId",
                table: "Jobs",
                column: "AcceptedByContractorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_Contractors_AcceptedByContractorId",
                table: "Jobs",
                column: "AcceptedByContractorId",
                principalTable: "Contractors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_Contractors_AcceptedByContractorId",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_AcceptedByContractorId",
                table: "Jobs");

            migrationBuilder.AddColumn<Guid>(
                name: "AcceptedById",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_AcceptedById",
                table: "Jobs",
                column: "AcceptedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_Contractors_AcceptedById",
                table: "Jobs",
                column: "AcceptedById",
                principalTable: "Contractors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
