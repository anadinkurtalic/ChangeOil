using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddReplacementVehicleReturn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "ReturnedOn",
                table: "ReplacementVehicleReservations",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnedOn",
                table: "ReplacementVehicleReservations");
        }
    }
}
