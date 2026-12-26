using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddTranslatedReferenceNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Tags",
                newName: "NameEn");

            migrationBuilder.RenameIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                newName: "IX_Tags_NameEn");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ServiceCategories",
                newName: "NameEn");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceCategories_Name",
                table: "ServiceCategories",
                newName: "IX_ServiceCategories_NameEn");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "FuelTypes",
                newName: "NameEn");

            migrationBuilder.RenameIndex(
                name: "IX_FuelTypes_Name",
                table: "FuelTypes",
                newName: "IX_FuelTypes_NameEn");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Countries",
                newName: "NameEn");

            migrationBuilder.RenameIndex(
                name: "IX_Countries_Name",
                table: "Countries",
                newName: "IX_Countries_NameEn");

            migrationBuilder.AddColumn<string>(
                name: "NameBs",
                table: "Tags",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameBs",
                table: "ServiceCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameBs",
                table: "FuelTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameBs",
                table: "Countries",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameBs",
                value: "Bosna i Hercegovina");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameBs",
                value: "Hrvatska");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameBs",
                value: "Srbija");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameBs",
                value: "Crna Gora");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameBs",
                value: "Slovenija");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameBs",
                value: "Benzin");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameBs",
                value: "Dizel");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameBs",
                value: "Autoplin");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameBs",
                value: "Hibrid");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameBs",
                value: "Plug-in hibrid");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameBs",
                value: "Električni");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameBs",
                value: "Zamjena ulja");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameBs",
                value: "Mali servis");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameBs",
                value: "Veliki servis");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameBs",
                value: "Kočnice");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameBs",
                value: "Gume");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameBs",
                value: "Dijagnostika");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameBs",
                value: "Klima uređaj");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameBs",
                value: "Ovjes");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "NameBs",
                value: "Elektrika");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "NameBs",
                value: "Limarija");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameBs",
                value: "Povoljno");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameBs",
                value: "Srednji rang");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameBs",
                value: "Premium");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameBs",
                value: "Brza usluga");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameBs",
                value: "Specijalist za VW grupu");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameBs",
                value: "Njemačka vozila");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameBs",
                value: "Francuska vozila");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameBs",
                value: "Japanska i korejska vozila");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 9,
                column: "NameBs",
                value: "Specijalist za dizel motore");

            migrationBuilder.UpdateData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 10,
                column: "NameBs",
                value: "Hibridna i električna vozila");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_NameBs",
                table: "Tags",
                column: "NameBs",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCategories_NameBs",
                table: "ServiceCategories",
                column: "NameBs",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FuelTypes_NameBs",
                table: "FuelTypes",
                column: "NameBs",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_NameBs",
                table: "Countries",
                column: "NameBs",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tags_NameBs",
                table: "Tags");

            migrationBuilder.DropIndex(
                name: "IX_ServiceCategories_NameBs",
                table: "ServiceCategories");

            migrationBuilder.DropIndex(
                name: "IX_FuelTypes_NameBs",
                table: "FuelTypes");

            migrationBuilder.DropIndex(
                name: "IX_Countries_NameBs",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "NameBs",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "NameBs",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "NameBs",
                table: "FuelTypes");

            migrationBuilder.DropColumn(
                name: "NameBs",
                table: "Countries");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Tags",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_Tags_NameEn",
                table: "Tags",
                newName: "IX_Tags_Name");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "ServiceCategories",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceCategories_NameEn",
                table: "ServiceCategories",
                newName: "IX_ServiceCategories_Name");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "FuelTypes",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_FuelTypes_NameEn",
                table: "FuelTypes",
                newName: "IX_FuelTypes_Name");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Countries",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_Countries_NameEn",
                table: "Countries",
                newName: "IX_Countries_Name");
        }
    }
}
