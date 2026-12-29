using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairId = table.Column<int>(type: "int", nullable: false),
                    WorkshopId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Repairs_RepairId",
                        column: x => x.RepairId,
                        principalTable: "Repairs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "ClientId", "CreatedAt", "Note", "ServiceCategoryId", "StartsAt", "Status", "UpdatedAt", "VehicleId", "WalkInCustomerName", "WalkInCustomerPhone", "WalkInVehicleDescription", "WorkshopId" },
                values: new object[] { 5, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, null, null, null, 1 });

            migrationBuilder.InsertData(
                table: "Repairs",
                columns: new[] { "Id", "AppointmentId", "EstimatedDaysMax", "EstimatedDaysMin", "FinishedAt", "LabourPrice", "ProblemDescription", "StartedAt", "Status", "UpdatedAt" },
                values: new object[] { 2, 5, 1, 1, new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), 30.00m, "Regular oil change with a new oil filter.", new DateTime(2026, 12, 14, 9, 10, 0, 0, DateTimeKind.Unspecified), 2, null });

            migrationBuilder.InsertData(
                table: "RepairParts",
                columns: new[] { "Id", "PartId", "Quantity", "RepairId", "UnitPrice" },
                values: new object[,]
                {
                    { 3, 4, 1, 2, 22.00m },
                    { 4, 5, 4, 2, 16.00m }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ClientId", "Comment", "CreatedAt", "Rating", "RepairId", "UpdatedAt", "WorkshopId" },
                values: new object[] { 1, 2, "Fast and friendly, the car was ready in an hour.", new DateTime(2026, 12, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ClientId",
                table: "Reviews",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_RepairId",
                table: "Reviews",
                column: "RepairId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_WorkshopId",
                table: "Reviews",
                column: "WorkshopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Repairs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
