using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smarthome.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierDeactivationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeactivatedAt",
                table: "Suppliers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeactivationReason",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeactivatedAt",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "DeactivationReason",
                table: "Suppliers");
        }
    }
}
