using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightCompensationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddFlights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Flights_DelayReasons_OfficialDelayReasonId",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "OfficialDelayMinutes",
                table: "Flights");

            migrationBuilder.RenameColumn(
                name: "OfficialDelayReasonId",
                table: "Flights",
                newName: "DelayReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_Flights_OfficialDelayReasonId",
                table: "Flights",
                newName: "IX_Flights_DelayReasonId");

            migrationBuilder.AddColumn<int>(
                name: "DelayMinutes",
                table: "Flights",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Flights_DelayReasons_DelayReasonId",
                table: "Flights",
                column: "DelayReasonId",
                principalTable: "DelayReasons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Flights_DelayReasons_DelayReasonId",
                table: "Flights");

            migrationBuilder.DropColumn(
                name: "DelayMinutes",
                table: "Flights");

            migrationBuilder.RenameColumn(
                name: "DelayReasonId",
                table: "Flights",
                newName: "OfficialDelayReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_Flights_DelayReasonId",
                table: "Flights",
                newName: "IX_Flights_OfficialDelayReasonId");

            migrationBuilder.AddColumn<int>(
                name: "OfficialDelayMinutes",
                table: "Flights",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Flights_DelayReasons_OfficialDelayReasonId",
                table: "Flights",
                column: "OfficialDelayReasonId",
                principalTable: "DelayReasons",
                principalColumn: "Id");
        }
    }
}
