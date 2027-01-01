using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountantEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountantEmail",
                table: "Workshops",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 1,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 2,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 3,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 4,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 5,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 6,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 7,
                column: "AccountantEmail",
                value: null);

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 8,
                column: "AccountantEmail",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountantEmail",
                table: "Workshops");
        }
    }
}
