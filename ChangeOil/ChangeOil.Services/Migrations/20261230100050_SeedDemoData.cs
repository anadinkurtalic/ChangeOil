using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RepairParts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicleReservations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Repairs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Repairs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.InsertData(
                table: "Parts",
                columns: new[] { "Id", "CreatedAt", "Name", "PartNumber", "Price", "UpdatedAt", "WorkshopId" },
                values: new object[,]
                {
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 76.50m, null, 2 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 58.50m, null, 2 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 16.50m, null, 2 },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 20.00m, null, 2 },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 14.50m, null, 2 },
                    { 13, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 25.00m, null, 2 },
                    { 14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 216.00m, null, 2 },
                    { 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 97.50m, null, 3 },
                    { 16, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 75.00m, null, 3 },
                    { 17, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 21.50m, null, 3 },
                    { 18, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 25.50m, null, 3 },
                    { 19, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 18.50m, null, 3 },
                    { 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 32.00m, null, 3 },
                    { 21, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 276.00m, null, 3 },
                    { 22, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 81.00m, null, 4 },
                    { 23, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 62.00m, null, 4 },
                    { 24, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 17.50m, null, 4 },
                    { 25, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 21.00m, null, 4 },
                    { 26, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 15.00m, null, 4 },
                    { 27, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 26.50m, null, 4 },
                    { 28, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 228.00m, null, 4 },
                    { 29, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 102.00m, null, 5 },
                    { 30, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 78.00m, null, 5 },
                    { 31, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 22.00m, null, 5 },
                    { 32, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 26.50m, null, 5 },
                    { 33, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 19.00m, null, 5 },
                    { 34, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 33.50m, null, 5 },
                    { 35, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 288.00m, null, 5 },
                    { 36, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 76.50m, null, 6 },
                    { 37, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 58.50m, null, 6 },
                    { 38, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 16.50m, null, 6 },
                    { 39, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 20.00m, null, 6 },
                    { 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 14.50m, null, 6 },
                    { 41, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 25.00m, null, 6 },
                    { 42, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 216.00m, null, 6 },
                    { 43, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 89.00m, null, 7 },
                    { 44, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 68.00m, null, 7 },
                    { 45, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 19.50m, null, 7 },
                    { 46, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 23.00m, null, 7 },
                    { 47, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 17.00m, null, 7 },
                    { 48, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 29.50m, null, 7 },
                    { 49, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 252.00m, null, 7 },
                    { 50, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake disc", "1K0615301AA", 78.00m, null, 8 },
                    { 51, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Front brake pads (set)", "1K0698151", 60.00m, null, 8 },
                    { 52, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brake fluid DOT 4 (1 l)", null, 17.00m, null, 8 },
                    { 53, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oil filter", "03N115562", 20.00m, null, 8 },
                    { 54, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Engine oil 5W-30 (1 l)", null, 14.50m, null, 8 },
                    { 55, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Air filter", "5Q0129620B", 26.00m, null, 8 },
                    { 56, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt kit", "530055032", 221.00m, null, 8 }
                });

            migrationBuilder.InsertData(
                table: "ReplacementVehicles",
                columns: new[] { "Id", "CreatedAt", "FuelTypeId", "ImageBase64", "LicensePlate", "Model", "UpdatedAt", "VehicleBrandId", "WorkshopId", "Year" },
                values: new object[,]
                {
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, "A55-M-104", "Sandero", null, 16, 2, 2019 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, "A55-M-105", "Duster", null, 16, 4, 2021 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, "K22-T-106", "Octavia", null, 2, 5, 2020 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, "E33-J-107", "Yaris", null, 11, 7, 2022 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, "E33-J-108", "Clio", null, 7, 7, 2017 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FirstName", "LastName", "PhoneNumber" },
                values: new object[] { "Amar", "Delić", "+387 61 123 456" });

            migrationBuilder.InsertData(
                table: "WorkshopServiceCategories",
                columns: new[] { "ServiceCategoryId", "WorkshopId" },
                values: new object[] { 8, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ReplacementVehicles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 8, 1 });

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
                table: "Appointments",
                columns: new[] { "Id", "ClientId", "CreatedAt", "Note", "ServiceCategoryId", "StartsAt", "Status", "UpdatedAt", "VehicleId", "WalkInCustomerName", "WalkInCustomerPhone", "WalkInVehicleDescription", "WorkshopId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timing belt change as well, please.", 3, new DateTime(2027, 1, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), 0, null, 1, null, null, null, 1 },
                    { 2, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, new DateTime(2027, 1, 12, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 2, null, null, null, 1 },
                    { 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, new DateTime(2027, 1, 11, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "Mirsad Hodžić", "+387 61 222 333", "Opel Astra, A11-B-111", 1 },
                    { 4, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The brakes squeak.", 4, new DateTime(2026, 12, 21, 8, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 1, null, null, null, 1 },
                    { 5, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, null, null, null, 1 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FirstName", "LastName", "PhoneNumber" },
                values: new object[] { "Client", "User", null });

            migrationBuilder.InsertData(
                table: "Repairs",
                columns: new[] { "Id", "AppointmentId", "EstimatedDaysMax", "EstimatedDaysMin", "FinishedAt", "LabourPrice", "ProblemDescription", "StartedAt", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 4, 4, 3, null, null, "Front brake discs and pads are worn; the brake fluid has to be replaced.", new DateTime(2026, 12, 21, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, 5, 1, 1, new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), 30.00m, "Regular oil change with a new oil filter.", new DateTime(2026, 12, 14, 9, 10, 0, 0, DateTimeKind.Unspecified), 2, null }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Method", "PaidAt", "PayPalOrderId", "RepairId" },
                values: new object[] { 1, 116.00m, 0, new DateTime(2026, 12, 14, 10, 5, 0, 0, DateTimeKind.Unspecified), null, 2 });

            migrationBuilder.InsertData(
                table: "RepairParts",
                columns: new[] { "Id", "PartId", "Quantity", "RepairId", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 2, 1, 1, 65.00m },
                    { 2, 3, 1, 1, 18.50m },
                    { 3, 4, 1, 2, 22.00m },
                    { 4, 5, 4, 2, 16.00m }
                });

            migrationBuilder.InsertData(
                table: "ReplacementVehicleReservations",
                columns: new[] { "Id", "CreatedAt", "DateFrom", "DateTo", "RepairId", "ReplacementVehicleId" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 21), new DateOnly(2027, 1, 4), 1, 1 });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ClientId", "Comment", "CreatedAt", "Rating", "RepairId", "UpdatedAt", "WorkshopId" },
                values: new object[] { 1, 2, "Fast and friendly, the car was ready in an hour.", new DateTime(2026, 12, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, null, 1 });
        }
    }
}
