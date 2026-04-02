using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smarthome.Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class MakeBookingFieldsNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationBookings_InstallationSlots_SlotId",
                table: "InstallationBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_InstallationBookings_TechnicianProfiles_TechnicianId",
                table: "InstallationBookings");

            migrationBuilder.AlterColumn<int>(
                name: "TechnicianId",
                table: "InstallationBookings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SlotId",
                table: "InstallationBookings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationBookings_InstallationSlots_SlotId",
                table: "InstallationBookings",
                column: "SlotId",
                principalTable: "InstallationSlots",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationBookings_TechnicianProfiles_TechnicianId",
                table: "InstallationBookings",
                column: "TechnicianId",
                principalTable: "TechnicianProfiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationBookings_InstallationSlots_SlotId",
                table: "InstallationBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_InstallationBookings_TechnicianProfiles_TechnicianId",
                table: "InstallationBookings");

            migrationBuilder.AlterColumn<int>(
                name: "TechnicianId",
                table: "InstallationBookings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SlotId",
                table: "InstallationBookings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationBookings_InstallationSlots_SlotId",
                table: "InstallationBookings",
                column: "SlotId",
                principalTable: "InstallationSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationBookings_TechnicianProfiles_TechnicianId",
                table: "InstallationBookings",
                column: "TechnicianId",
                principalTable: "TechnicianProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
