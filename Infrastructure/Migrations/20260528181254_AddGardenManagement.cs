using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGardenManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserGardens_UserId",
                table: "UserGardens");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_InventoryId",
                table: "InventoryItems");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastPesticideAt",
                table: "PlantedFlowers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserGardens_UserId",
                table: "UserGardens",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_InventoryId_ItemId",
                table: "InventoryItems",
                columns: new[] { "InventoryId", "ItemId" },
                unique: true,
                filter: "\"ItemId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserGardens_UserId",
                table: "UserGardens");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_InventoryId_ItemId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "LastPesticideAt",
                table: "PlantedFlowers");

            migrationBuilder.CreateIndex(
                name: "IX_UserGardens_UserId",
                table: "UserGardens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_InventoryId",
                table: "InventoryItems",
                column: "InventoryId");
        }
    }
}
