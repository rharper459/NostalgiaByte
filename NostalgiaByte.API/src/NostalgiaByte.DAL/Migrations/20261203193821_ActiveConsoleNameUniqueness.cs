using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NostalgiaByte.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ActiveConsoleNameUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GameConsoles_Name",
                table: "GameConsoles");

            migrationBuilder.CreateIndex(
                name: "IX_GameConsoles_Name",
                table: "GameConsoles",
                column: "Name",
                unique: true,
                filter: "[DeletedAtUtc] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GameConsoles_Name",
                table: "GameConsoles");

            migrationBuilder.CreateIndex(
                name: "IX_GameConsoles_Name",
                table: "GameConsoles",
                column: "Name",
                unique: true);
        }
    }
}
