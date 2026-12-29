using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddReplacementVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReplacementVehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkshopId = table.Column<int>(type: "int", nullable: false),
                    VehicleBrandId = table.Column<int>(type: "int", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LicensePlate = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    FuelTypeId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    ImageBase64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplacementVehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplacementVehicles_FuelTypes_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalTable: "FuelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplacementVehicles_VehicleBrands_VehicleBrandId",
                        column: x => x.VehicleBrandId,
                        principalTable: "VehicleBrands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplacementVehicles_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReplacementVehicleReservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReplacementVehicleId = table.Column<int>(type: "int", nullable: false),
                    RepairId = table.Column<int>(type: "int", nullable: false),
                    DateFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    DateTo = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplacementVehicleReservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplacementVehicleReservations_Repairs_RepairId",
                        column: x => x.RepairId,
                        principalTable: "Repairs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplacementVehicleReservations_ReplacementVehicles_ReplacementVehicleId",
                        column: x => x.ReplacementVehicleId,
                        principalTable: "ReplacementVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ReplacementVehicles",
                columns: new[] { "Id", "CreatedAt", "FuelTypeId", "ImageBase64", "LicensePlate", "Model", "UpdatedAt", "VehicleBrandId", "WorkshopId", "Year" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "A55-M-101", "Fabia", null, 2, 1, 2020 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, "A55-M-102", "Polo", null, 1, 1, 2018 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "A55-M-103", "Clio", null, 7, 1, 2021 }
                });

            migrationBuilder.InsertData(
                table: "ReplacementVehicleReservations",
                columns: new[] { "Id", "CreatedAt", "DateFrom", "DateTo", "RepairId", "ReplacementVehicleId" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 4), 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicleReservations_RepairId",
                table: "ReplacementVehicleReservations",
                column: "RepairId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicleReservations_ReplacementVehicleId",
                table: "ReplacementVehicleReservations",
                column: "ReplacementVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicles_FuelTypeId",
                table: "ReplacementVehicles",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicles_LicensePlate",
                table: "ReplacementVehicles",
                column: "LicensePlate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicles_VehicleBrandId",
                table: "ReplacementVehicles",
                column: "VehicleBrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplacementVehicles_WorkshopId",
                table: "ReplacementVehicles",
                column: "WorkshopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReplacementVehicleReservations");

            migrationBuilder.DropTable(
                name: "ReplacementVehicles");
        }
    }
}
