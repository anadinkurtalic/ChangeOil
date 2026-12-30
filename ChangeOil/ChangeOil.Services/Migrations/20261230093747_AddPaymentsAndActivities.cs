using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentsAndActivities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkshopId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ClientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehicleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RepairId = table.Column<int>(type: "int", nullable: true),
                    AppointmentStartsAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Activities_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Method = table.Column<int>(type: "int", nullable: false),
                    PayPalOrderId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Repairs_RepairId",
                        column: x => x.RepairId,
                        principalTable: "Repairs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Amount", "AppointmentStartsAt", "ClientName", "CreatedAt", "PaymentMethod", "Rating", "RepairId", "Type", "VehicleName", "WorkshopId" },
                values: new object[,]
                {
                    { 1, null, null, null, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2, 2, "Škoda Octavia", 1 },
                    { 2, 116.00m, null, null, new DateTime(2026, 12, 14, 9, 5, 0, 0, DateTimeKind.Unspecified), 0, null, 2, 3, null, 1 },
                    { 3, null, null, "Client U.", new DateTime(2026, 12, 14, 17, 0, 0, 0, DateTimeKind.Unspecified), null, 5, null, 4, null, 1 },
                    { 4, null, new DateTime(2027, 1, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), "Client User", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 0, "Volkswagen Golf 7", 1 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Method", "PaidAt", "PayPalOrderId", "RepairId" },
                values: new object[] { 1, 116.00m, 0, new DateTime(2026, 12, 14, 10, 5, 0, 0, DateTimeKind.Unspecified), null, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_WorkshopId_CreatedAt",
                table: "Activities",
                columns: new[] { "WorkshopId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RepairId",
                table: "Payments",
                column: "RepairId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "Payments");
        }
    }
}
