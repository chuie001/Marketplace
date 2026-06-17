using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Marketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_Contractors_AcceptedByContractorId",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_AcceptedByContractorId",
                table: "Jobs");

            migrationBuilder.DeleteData(
                table: "Contractors",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Contractors",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Contractors",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "Contractors",
                columns: new[] { "Id", "Name", "Rating" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), "ABC Construction", 4.8m },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "XYZ Builders", 4.5m },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Prime Contractors", 4.9m }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "John", "Smith" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Jane", "Doe" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Michael", "Johnson" }
                });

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
    }
}
