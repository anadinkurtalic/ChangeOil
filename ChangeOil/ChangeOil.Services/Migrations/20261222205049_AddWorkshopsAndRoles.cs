using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChangeOil.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkshopsAndRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkshopId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Workshops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OpensAt = table.Column<TimeOnly>(type: "time", nullable: false),
                    ClosesAt = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workshops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workshops_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopTags",
                columns: table => new
                {
                    WorkshopId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopTags", x => new { x.WorkshopId, x.TagId });
                    table.ForeignKey(
                        name: "FK_WorkshopTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkshopTags_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Platform administrator who manages reference data and workshops (desktop application)");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Name" },
                values: new object[] { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Workshop employee who manages appointments, repairs and the replacement fleet of one workshop (desktop application)", true, "Workshop" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "FirstName", "LastName", "Username", "WorkshopId" },
                values: new object[] { "admin@changeoil.ba", "Platform", "Admin", "admin", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "WorkshopId",
                value: null);

            migrationBuilder.InsertData(
                table: "Workshops",
                columns: new[] { "Id", "Address", "CityId", "ClosesAt", "Description", "Email", "IsActive", "Latitude", "Longitude", "Name", "OpensAt", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "Kralja Tvrtka 12", 1, new TimeOnly(17, 0, 0), "Full service for all makes, specialised in the Volkswagen Group.", "info@neretva-auto.ba", true, 43.3446, 17.8079, "Neretva Auto Service", new TimeOnly(8, 0, 0), "+387 36 555 101" },
                    { 2, "Bijeli Brijeg 45", 1, new TimeOnly(16, 0, 0), "Fast oil changes and minor services while you wait.", "contact@bbcarcare.ba", true, 43.3489, 17.797000000000001, "Bijeli Brijeg Car Care", new TimeOnly(7, 30, 0), "+387 36 555 102" },
                    { 3, "Zalik bb", 1, new TimeOnly(18, 0, 0), "Diagnostics and electrical repairs for modern and hybrid vehicles.", "service@zalik-clinic.ba", true, 43.362000000000002, 17.815000000000001, "Zalik Auto Clinic", new TimeOnly(8, 0, 0), "+387 36 555 103" },
                    { 4, "Rodoč 7", 1, new TimeOnly(15, 0, 0), "Diesel engines, suspension and brakes for cars and vans.", "rodoc@truckandcar.ba", true, 43.313000000000002, 17.806999999999999, "Rodoč Truck and Car", new TimeOnly(7, 0, 0), "+387 36 555 104" },
                    { 5, "Fra Didaka Buntića 20", 7, new TimeOnly(16, 30, 0), "Premium service for German cars with genuine parts.", "info@premium-motors.ba", true, 43.383000000000003, 17.594000000000001, "Premium Motors Široki Brijeg", new TimeOnly(8, 0, 0), "+387 39 555 105" },
                    { 6, "Trg kralja Tomislava 3", 8, new TimeOnly(17, 0, 0), "Tyres, brakes and quick checks before a long trip.", "express@capljina-service.ba", true, 43.119, 17.684000000000001, "Čapljina Express Service", new TimeOnly(8, 0, 0), "+387 36 555 106" },
                    { 7, "Zmaja od Bosne 50", 2, new TimeOnly(18, 0, 0), "Major services and air conditioning for French and Asian cars.", "garage@sarajevo-city.ba", true, 43.856299999999997, 18.4131, "Sarajevo City Garage", new TimeOnly(8, 0, 0), "+387 33 555 107" },
                    { 8, "Alije Izetbegovića 15", 13, new TimeOnly(15, 30, 0), "Family workshop for everyday repairs at fair prices.", "info@zavidovici-auto.ba", true, 44.445999999999998, 18.149999999999999, "Zavidovići Auto Centar", new TimeOnly(7, 30, 0), "+387 32 555 108" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "ProfileImageBase64", "UpdatedAt", "Username", "WorkshopId" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "workshop@changeoil.ba", "Emir", true, null, "Kovač", "pKzO5zcLtkIig6KTEEWCiV+yrxY=", "Wp2a0mTIrMISeN4YnO1A0Q==", null, null, null, "workshop", 1 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "bijelibrijeg@changeoil.ba", "Lejla", true, null, "Mehić", "HJhlfhbNwr8vyxJs8yCCH9A4ZmM=", "lMUPeEuPJngc+a8reAWZ1Q==", null, null, null, "bijelibrijeg", 2 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "zalik@changeoil.ba", "Adnan", true, null, "Begić", "E0Id0gfmEmxM6M5p0oacXozTe/Q=", "jUT+f8bAFBwxEa0wus3bDw==", null, null, null, "zalik", 3 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "rodoc@changeoil.ba", "Jasmin", true, null, "Ćorić", "hUa5wGVz2Y4oSXLIFBxGu/ko3iI=", "E8/7nOyN6N3xkyjNSGK35Q==", null, null, null, "rodoc", 4 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "premiummotors@changeoil.ba", "Ivan", true, null, "Marić", "Vkz0N0U6+txRgK50NzxyLOKDHaA=", "MnvKLBGe7RI3hAL9yVGn2g==", null, null, null, "premiummotors", 5 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "capljina@changeoil.ba", "Mario", true, null, "Bošnjak", "/C/WFhPzfJExcaLjECWuEOU8Xmc=", "3K7j7FuCaBtpgSvMtuIZuA==", null, null, null, "capljina", 6 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sarajevocity@changeoil.ba", "Selma", true, null, "Hadžić", "PhmKN9zWHqh23kDU7RjD+d11Rm8=", "illiYTGP3Tun4rtQaYEpGQ==", null, null, null, "sarajevocity", 7 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "zavidovici@changeoil.ba", "Haris", true, null, "Alić", "d+fOEfEz4qHYtkVJ5UThmEXThhk=", "68Df6mYQjMKxNAbWqoWvhw==", null, null, null, "zavidovici", 8 }
                });

            migrationBuilder.InsertData(
                table: "WorkshopTags",
                columns: new[] { "TagId", "WorkshopId" },
                values: new object[,]
                {
                    { 2, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 6, 1 },
                    { 1, 2 },
                    { 4, 2 },
                    { 10, 2 },
                    { 3, 3 },
                    { 8, 3 },
                    { 10, 3 },
                    { 1, 4 },
                    { 6, 4 },
                    { 9, 4 },
                    { 3, 5 },
                    { 5, 5 },
                    { 6, 5 },
                    { 1, 6 },
                    { 4, 6 },
                    { 7, 6 },
                    { 2, 7 },
                    { 7, 7 },
                    { 8, 7 },
                    { 1, 8 },
                    { 7, 8 },
                    { 9, 8 }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "DateAssigned", "RoleId", "UserId" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 4 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 5 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 6 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 7 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 8 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 9 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_WorkshopId",
                table: "Users",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshops_CityId",
                table: "Workshops",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopTags_TagId",
                table: "WorkshopTags",
                column: "TagId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Workshops_WorkshopId",
                table: "Users",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Workshops_WorkshopId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "WorkshopTags");

            migrationBuilder.DropTable(
                name: "Workshops");

            migrationBuilder.DropIndex(
                name: "IX_Users_WorkshopId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Workshop employee with access to the administration (desktop) application");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "FirstName", "LastName", "Username" },
                values: new object[] { "desktop@changeoil.ba", "Admin", "User", "desktop" });
        }
    }
}
