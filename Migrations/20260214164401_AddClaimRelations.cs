using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightCompensationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddClaimRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Claims_Flights_FlightId",
                table: "Claims");

            migrationBuilder.AddForeignKey(
                name: "FK_Claims_Flights_FlightId",
                table: "Claims",
                column: "FlightId",
                principalTable: "Flights",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Claims_Flights_FlightId",
                table: "Claims");

            migrationBuilder.AddForeignKey(
                name: "FK_Claims_Flights_FlightId",
                table: "Claims",
                column: "FlightId",
                principalTable: "Flights",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
