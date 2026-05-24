using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAccPoly.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueGameAccountCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_GameAccounts_Title",
                table: "GameAccounts",
                column: "Title",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GameAccounts_Title",
                table: "GameAccounts");
        }
    }
}
