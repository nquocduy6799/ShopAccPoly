using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAccPoly.Migrations
{
    /// <inheritdoc />
    public partial class ProtectCredentialsAndPurchaseConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_GameAccountId",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "ProtectedAccountPassword",
                table: "GameAccounts",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProtectedAccountUsername",
                table: "GameAccounts",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "GameAccounts",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "AspNetUsers",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_GameAccountId",
                table: "Orders",
                column: "GameAccountId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_GameAccountId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ProtectedAccountPassword",
                table: "GameAccounts");

            migrationBuilder.DropColumn(
                name: "ProtectedAccountUsername",
                table: "GameAccounts");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "GameAccounts");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_GameAccountId",
                table: "Orders",
                column: "GameAccountId");
        }
    }
}
