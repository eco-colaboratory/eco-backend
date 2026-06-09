using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRewardTierConfigs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RewardTierConfigs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MinMinutes = table.Column<int>(type: "integer", nullable: false),
                    WateringCanQty = table.Column<int>(type: "integer", nullable: false),
                    FertilizerQty = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RewardTierConfigs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RewardTierConfigs",
                columns: ["Id", "MinMinutes", "WateringCanQty", "FertilizerQty"],
                values: new object[,]
                {
                    { Guid.Parse("a1000000-0000-0000-0000-000000000001"), 25, 2, 0 },
                    { Guid.Parse("a1000000-0000-0000-0000-000000000002"), 50, 2, 1 },
                    { Guid.Parse("a1000000-0000-0000-0000-000000000003"), 75, 3, 2 },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RewardTierConfigs");
        }
    }
}
