using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddRepairs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Repairs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    ProblemDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EstimatedDaysMin = table.Column<int>(type: "int", nullable: false),
                    EstimatedDaysMax = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    LabourPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repairs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Repairs_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "ClientId", "CreatedAt", "Note", "ServiceCategoryId", "StartsAt", "Status", "UpdatedAt", "VehicleId", "WalkInCustomerName", "WalkInCustomerPhone", "WalkInVehicleDescription", "WorkshopId" },
                values: new object[] { 4, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The brakes squeak.", 4, new DateTime(2026, 12, 21, 8, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 1, null, null, null, 1 });

            migrationBuilder.InsertData(
                table: "Repairs",
                columns: new[] { "Id", "AppointmentId", "EstimatedDaysMax", "EstimatedDaysMin", "FinishedAt", "LabourPrice", "ProblemDescription", "StartedAt", "Status", "UpdatedAt" },
                values: new object[] { 1, 4, 4, 3, null, null, "Front brake discs and pads are worn; the brake fluid has to be replaced.", new DateTime(2026, 12, 21, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, null });

            migrationBuilder.CreateIndex(
                name: "IX_Repairs_AppointmentId",
                table: "Repairs",
                column: "AppointmentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Repairs");

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
