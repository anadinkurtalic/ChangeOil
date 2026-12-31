using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddOtherServiceCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ServiceCategories",
                columns: new[] { "Id", "NameBs", "NameEn" },
                values: new object[] { 11, "Ostalo", "Other" });

            migrationBuilder.InsertData(
                table: "WorkshopServiceCategories",
                columns: new[] { "ServiceCategoryId", "WorkshopId" },
                values: new object[,]
                {
                    { 11, 1 },
                    { 11, 2 },
                    { 11, 3 },
                    { 11, 4 },
                    { 11, 5 },
                    { 11, 6 },
                    { 11, 7 },
                    { 11, 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 1 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 2 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 3 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 4 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 5 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 6 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 7 });

            migrationBuilder.DeleteData(
                table: "WorkshopServiceCategories",
                keyColumns: new[] { "ServiceCategoryId", "WorkshopId" },
                keyValues: new object[] { 11, 8 });

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
