using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "image",
                table: "Gift",
                newName: "Image");

            migrationBuilder.AddColumn<int>(
                name: "GiftId",
                table: "Buyer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Buyer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Buyer_GiftId",
                table: "Buyer",
                column: "GiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Buyer_Gift_GiftId",
                table: "Buyer",
                column: "GiftId",
                principalTable: "Gift",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buyer_Gift_GiftId",
                table: "Buyer");

            migrationBuilder.DropIndex(
                name: "IX_Buyer_GiftId",
                table: "Buyer");

            migrationBuilder.DropColumn(
                name: "GiftId",
                table: "Buyer");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Buyer");

            migrationBuilder.RenameColumn(
                name: "Image",
                table: "Gift",
                newName: "image");
        }
    }
}
