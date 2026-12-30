using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddWalkInLicensePlate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WalkInLicensePlate",
                table: "Appointments",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 10,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 12,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 13,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 14,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 16,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 18,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 19,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 20,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 21,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 22,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 23,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 24,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 25,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 26,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 27,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 28,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 29,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 30,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 31,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 32,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 33,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 34,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 35,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 36,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 37,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 38,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 39,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 41,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 42,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 43,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 44,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 45,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 46,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 47,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 48,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 49,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 50,
                column: "Name",
                value: "Prednji kočioni disk");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 51,
                column: "Name",
                value: "Prednje kočione pločice (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 52,
                column: "Name",
                value: "Kočiona tečnost DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 53,
                column: "Name",
                value: "Filter ulja");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 54,
                column: "Name",
                value: "Motorno ulje 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 55,
                column: "Name",
                value: "Filter zraka");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 56,
                column: "Name",
                value: "Set zupčastog kaiša");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Kompletan servis za sve marke, specijalizirani za vozila VW grupe.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Brza zamjena ulja i mali servisi dok čekate.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Dijagnostika i popravka elektrike na modernim i hibridnim vozilima.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Dizel motori, ovjes i kočnice za automobile i kombije.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Premium servis za njemačka vozila s originalnim dijelovima.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Gume, kočnice i brzi pregledi prije dužeg puta.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Veliki servisi i klima uređaji za francuska i azijska vozila.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Porodična radionica za svakodnevne popravke po fer cijenama.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WalkInLicensePlate",
                table: "Appointments");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 10,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 12,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 13,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 14,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 16,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 18,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 19,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 20,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 21,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 22,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 23,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 24,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 25,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 26,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 27,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 28,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 29,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 30,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 31,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 32,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 33,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 34,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 35,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 36,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 37,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 38,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 39,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 41,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 42,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 43,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 44,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 45,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 46,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 47,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 48,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 49,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 50,
                column: "Name",
                value: "Front brake disc");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 51,
                column: "Name",
                value: "Front brake pads (set)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 52,
                column: "Name",
                value: "Brake fluid DOT 4 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 53,
                column: "Name",
                value: "Oil filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 54,
                column: "Name",
                value: "Engine oil 5W-30 (1 l)");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 55,
                column: "Name",
                value: "Air filter");

            migrationBuilder.UpdateData(
                table: "Parts",
                keyColumn: "Id",
                keyValue: 56,
                column: "Name",
                value: "Timing belt kit");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Full service for all makes, specialised in the Volkswagen Group.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Fast oil changes and minor services while you wait.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Diagnostics and electrical repairs for modern and hybrid vehicles.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Diesel engines, suspension and brakes for cars and vans.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Premium service for German cars with genuine parts.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Tyres, brakes and quick checks before a long trip.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Major services and air conditioning for French and Asian cars.");

            migrationBuilder.UpdateData(
                table: "Workshops",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Family workshop for everyday repairs at fair prices.");
        }
    }
}
