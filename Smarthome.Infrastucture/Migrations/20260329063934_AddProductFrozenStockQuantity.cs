using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smarthome.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class AddProductFrozenStockQuantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FrozenStockQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FrozenStockQuantity",
                table: "Products");
        }
    }
}
