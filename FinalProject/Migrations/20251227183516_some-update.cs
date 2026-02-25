using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class someupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buyer_Gift_GiftId",
                table: "Buyer");

            migrationBuilder.DropForeignKey(
                name: "FK_Gift_Buyer_WinnerId",
                table: "Gift");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Buyer_BuyerId",
                table: "Ticket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Buyer",
                table: "Buyer");

            migrationBuilder.RenameTable(
                name: "Buyer",
                newName: "User");

            migrationBuilder.RenameIndex(
                name: "IX_Buyer_GiftId",
                table: "User",
                newName: "IX_User_GiftId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Gift_User_WinnerId",
                table: "Gift",
                column: "WinnerId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_User_BuyerId",
                table: "Ticket",
                column: "BuyerId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Gift_GiftId",
                table: "User",
                column: "GiftId",
                principalTable: "Gift",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gift_User_WinnerId",
                table: "Gift");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_User_BuyerId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Gift_GiftId",
                table: "User");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "Buyer");

            migrationBuilder.RenameIndex(
                name: "IX_User_GiftId",
                table: "Buyer",
                newName: "IX_Buyer_GiftId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Buyer",
                table: "Buyer",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Buyer_Gift_GiftId",
                table: "Buyer",
                column: "GiftId",
                principalTable: "Gift",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Gift_Buyer_WinnerId",
                table: "Gift",
                column: "WinnerId",
                principalTable: "Buyer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Buyer_BuyerId",
                table: "Ticket",
                column: "BuyerId",
                principalTable: "Buyer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
