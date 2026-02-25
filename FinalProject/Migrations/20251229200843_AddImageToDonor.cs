using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddImageToDonor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_Gift_GiftId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_GiftId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "GiftId",
                table: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GiftId",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_GiftId",
                table: "User",
                column: "GiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_Gift_GiftId",
                table: "User",
                column: "GiftId",
                principalTable: "Gift",
                principalColumn: "Id");
        }
    }
}
