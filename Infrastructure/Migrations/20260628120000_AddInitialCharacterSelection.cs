using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AppDbContext))]
    [Migration("20260628120000_AddInitialCharacterSelection")]
    public partial class AddInitialCharacterSelection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasSelectedInitialCharacter",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql("""
                UPDATE "Users"
                SET "OwnedCharacterIndices" = '[]',
                    "HasSelectedInitialCharacter" = false
                WHERE "CreatedAt" >= TIMESTAMPTZ '2026-06-28 00:00:00+00'
                  AND COALESCE("OwnedCharacterIndices", '') IN ('', '[0]');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasSelectedInitialCharacter",
                table: "Users");
        }
    }
}
