using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smarthome.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderItemId",
                table: "ProductComment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductComment_OrderItemId",
                table: "ProductComment",
                column: "OrderItemId",
                unique: true,
                filter: "[OrderItemId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductComment_OrderItems_OrderItemId",
                table: "ProductComment",
                column: "OrderItemId",
                principalTable: "OrderItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductComment_OrderItems_OrderItemId",
                table: "ProductComment");

            migrationBuilder.DropIndex(
                name: "IX_ProductComment_OrderItemId",
                table: "ProductComment");

            migrationBuilder.DropColumn(
                name: "OrderItemId",
                table: "ProductComment");
        }
    }
}
