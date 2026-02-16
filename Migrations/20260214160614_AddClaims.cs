using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightCompensationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Claims_DelayReasons_ReportedDelayReasonId",
                table: "Claims");

            migrationBuilder.AddColumn<string>(
                name: "DecisionMessage",
                table: "Claims",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEligible",
                table: "Claims",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_Claims_DelayReasons_ReportedDelayReasonId",
                table: "Claims",
                column: "ReportedDelayReasonId",
                principalTable: "DelayReasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Claims_DelayReasons_ReportedDelayReasonId",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "DecisionMessage",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "IsEligible",
                table: "Claims");

            migrationBuilder.AddForeignKey(
                name: "FK_Claims_DelayReasons_ReportedDelayReasonId",
                table: "Claims",
                column: "ReportedDelayReasonId",
                principalTable: "DelayReasons",
                principalColumn: "Id");
        }
    }
}
