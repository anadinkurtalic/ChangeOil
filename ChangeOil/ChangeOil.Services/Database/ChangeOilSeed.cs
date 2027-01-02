using ChangeOil.Model.Access;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services.Database
{
    public partial class ChangeOilDbContext
    {
        // Data that does not depend on today's date is inserted through migrations (HasData); its dates are fixed because
        // migrations must be deterministic. Appointments, repairs, payments, reviews and activities are generated around the
        // current date on the first start (DemoDataSeeder).
        private static readonly DateTime SeedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private void CreateSeed(ModelBuilder modelBuilder)
        {
            SeedRoles(modelBuilder);
            SeedUsers(modelBuilder);
            SeedUserRoles(modelBuilder);
            SeedCountries(modelBuilder);
            SeedCities(modelBuilder);
            SeedVehicleBrands(modelBuilder);
            SeedFuelTypes(modelBuilder);
            SeedServiceCategories(modelBuilder);
            SeedTags(modelBuilder);
            SeedWorkshops(modelBuilder);
            SeedWorkshopTags(modelBuilder);
            SeedWorkshopServiceCategories(modelBuilder);
            SeedVehicles(modelBuilder);
            SeedParts(modelBuilder);
            SeedReplacementVehicles(modelBuilder);
        }

        private void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new
                {
                    Id = 1,
                    Name = RoleNames.Admin,
                    Description = "Platform administrator who manages reference data and workshops (desktop application)",
                    IsActive = true,
                    CreatedAt = SeedDate
                },
                new
                {
                    Id = 2,
                    Name = RoleNames.Client,
                    Description = "Vehicle owner who uses the mobile application",
                    IsActive = true,
                    CreatedAt = SeedDate
                },
                new
                {
                    Id = 3,
                    Name = RoleNames.Workshop,
                    Description = "Workshop employee who manages appointments, repairs and the replacement fleet of one workshop (desktop application)",
                    IsActive = true,
                    CreatedAt = SeedDate
                }
            );
        }

        // The password of every seeded user is "test". Hash and salt were generated with the PBKDF2 algorithm from CryptoService.
        private void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new
                {
                    Id = 1,
                    FirstName = "Platform",
                    LastName = "Admin",
                    Email = "admin@changeoil.ba",
                    Username = "admin",
                    PasswordHash = "oYpwuoPoPLLVkOWu/bUIm1po/Uw=",
                    PasswordSalt = "cf3lVMIGdakb1YhPRkrCAg==",
                    IsActive = true,
                    CreatedAt = SeedDate
                },
                new
                {
                    Id = 2,
                    FirstName = "Amar",
                    LastName = "Delić",
                    PhoneNumber = "+387 61 123 456",
                    Email = "mobile@changeoil.ba",
                    Username = "mobile",
                    PasswordHash = "jwr7/1Dv/Re55iSJWC6bvWc28zU=",
                    PasswordSalt = "hcPbNAvwDAWl0g2Ky8Itgw==",
                    IsActive = true,
                    CreatedAt = SeedDate
                },
                new
                {
                    Id = 3,
                    FirstName = "Emir",
                    LastName = "Kovač",
                    Email = "workshop@changeoil.ba",
                    Username = "workshop",
                    PasswordHash = "pKzO5zcLtkIig6KTEEWCiV+yrxY=",
                    PasswordSalt = "Wp2a0mTIrMISeN4YnO1A0Q==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 1
                },
                new
                {
                    Id = 4,
                    FirstName = "Lejla",
                    LastName = "Mehić",
                    Email = "bijelibrijeg@changeoil.ba",
                    Username = "bijelibrijeg",
                    PasswordHash = "HJhlfhbNwr8vyxJs8yCCH9A4ZmM=",
                    PasswordSalt = "lMUPeEuPJngc+a8reAWZ1Q==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 2
                },
                new
                {
                    Id = 5,
                    FirstName = "Adnan",
                    LastName = "Begić",
                    Email = "zalik@changeoil.ba",
                    Username = "zalik",
                    PasswordHash = "E0Id0gfmEmxM6M5p0oacXozTe/Q=",
                    PasswordSalt = "jUT+f8bAFBwxEa0wus3bDw==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 3
                },
                new
                {
                    Id = 6,
                    FirstName = "Jasmin",
                    LastName = "Ćorić",
                    Email = "rodoc@changeoil.ba",
                    Username = "rodoc",
                    PasswordHash = "hUa5wGVz2Y4oSXLIFBxGu/ko3iI=",
                    PasswordSalt = "E8/7nOyN6N3xkyjNSGK35Q==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 4
                },
                new
                {
                    Id = 7,
                    FirstName = "Ivan",
                    LastName = "Marić",
                    Email = "premiummotors@changeoil.ba",
                    Username = "premiummotors",
                    PasswordHash = "Vkz0N0U6+txRgK50NzxyLOKDHaA=",
                    PasswordSalt = "MnvKLBGe7RI3hAL9yVGn2g==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 5
                },
                new
                {
                    Id = 8,
                    FirstName = "Mario",
                    LastName = "Bošnjak",
                    Email = "capljina@changeoil.ba",
                    Username = "capljina",
                    PasswordHash = "/C/WFhPzfJExcaLjECWuEOU8Xmc=",
                    PasswordSalt = "3K7j7FuCaBtpgSvMtuIZuA==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 6
                },
                new
                {
                    Id = 9,
                    FirstName = "Selma",
                    LastName = "Hadžić",
                    Email = "sarajevocity@changeoil.ba",
                    Username = "sarajevocity",
                    PasswordHash = "PhmKN9zWHqh23kDU7RjD+d11Rm8=",
                    PasswordSalt = "illiYTGP3Tun4rtQaYEpGQ==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 7
                },
                new
                {
                    Id = 10,
                    FirstName = "Haris",
                    LastName = "Alić",
                    Email = "zavidovici@changeoil.ba",
                    Username = "zavidovici",
                    PasswordHash = "d+fOEfEz4qHYtkVJ5UThmEXThhk=",
                    PasswordSalt = "68Df6mYQjMKxNAbWqoWvhw==",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    WorkshopId = 8
                }
            );
        }

        private void SeedUserRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>().HasData(
                new { Id = 1, UserId = 1, RoleId = 1, DateAssigned = SeedDate },
                new { Id = 2, UserId = 2, RoleId = 2, DateAssigned = SeedDate },
                new { Id = 3, UserId = 3, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 4, UserId = 4, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 5, UserId = 5, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 6, UserId = 6, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 7, UserId = 7, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 8, UserId = 8, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 9, UserId = 9, RoleId = 3, DateAssigned = SeedDate },
                new { Id = 10, UserId = 10, RoleId = 3, DateAssigned = SeedDate }
            );
        }

        private void SeedCountries(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, NameEn = "Bosnia and Herzegovina", NameBs = "Bosna i Hercegovina" },
                new Country { Id = 2, NameEn = "Croatia", NameBs = "Hrvatska" },
                new Country { Id = 3, NameEn = "Serbia", NameBs = "Srbija" },
                new Country { Id = 4, NameEn = "Montenegro", NameBs = "Crna Gora" },
                new Country { Id = 5, NameEn = "Slovenia", NameBs = "Slovenija" }
            );
        }

        private void SeedCities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "Mostar", CountryId = 1 },
                new City { Id = 2, Name = "Sarajevo", CountryId = 1 },
                new City { Id = 3, Name = "Tuzla", CountryId = 1 },
                new City { Id = 4, Name = "Zenica", CountryId = 1 },
                new City { Id = 5, Name = "Banja Luka", CountryId = 1 },
                new City { Id = 6, Name = "Bihać", CountryId = 1 },
                new City { Id = 7, Name = "Široki Brijeg", CountryId = 1 },
                new City { Id = 8, Name = "Čapljina", CountryId = 1 },
                new City { Id = 9, Name = "Konjic", CountryId = 1 },
                new City { Id = 10, Name = "Stolac", CountryId = 1 },
                new City { Id = 11, Name = "Jablanica", CountryId = 1 },
                new City { Id = 12, Name = "Ljubuški", CountryId = 1 },
                new City { Id = 13, Name = "Zavidovići", CountryId = 1 },
                new City { Id = 14, Name = "Zagreb", CountryId = 2 },
                new City { Id = 15, Name = "Split", CountryId = 2 },
                new City { Id = 16, Name = "Dubrovnik", CountryId = 2 },
                new City { Id = 17, Name = "Metković", CountryId = 2 },
                new City { Id = 18, Name = "Beograd", CountryId = 3 },
                new City { Id = 19, Name = "Novi Sad", CountryId = 3 },
                new City { Id = 20, Name = "Podgorica", CountryId = 4 },
                new City { Id = 21, Name = "Nikšić", CountryId = 4 },
                new City { Id = 22, Name = "Ljubljana", CountryId = 5 },
                new City { Id = 23, Name = "Maribor", CountryId = 5 }
            );
        }

        private void SeedVehicleBrands(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VehicleBrand>().HasData(
                new VehicleBrand { Id = 1, Name = "Volkswagen" },
                new VehicleBrand { Id = 2, Name = "Škoda" },
                new VehicleBrand { Id = 3, Name = "Audi" },
                new VehicleBrand { Id = 4, Name = "BMW" },
                new VehicleBrand { Id = 5, Name = "Mercedes-Benz" },
                new VehicleBrand { Id = 6, Name = "Opel" },
                new VehicleBrand { Id = 7, Name = "Renault" },
                new VehicleBrand { Id = 8, Name = "Peugeot" },
                new VehicleBrand { Id = 9, Name = "Citroën" },
                new VehicleBrand { Id = 10, Name = "Ford" },
                new VehicleBrand { Id = 11, Name = "Toyota" },
                new VehicleBrand { Id = 12, Name = "Hyundai" },
                new VehicleBrand { Id = 13, Name = "Kia" },
                new VehicleBrand { Id = 14, Name = "Fiat" },
                new VehicleBrand { Id = 15, Name = "Seat" },
                new VehicleBrand { Id = 16, Name = "Dacia" }
            );
        }

        private void SeedFuelTypes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FuelType>().HasData(
                new FuelType { Id = 1, NameEn = "Petrol", NameBs = "Benzin" },
                new FuelType { Id = 2, NameEn = "Diesel", NameBs = "Dizel" },
                new FuelType { Id = 3, NameEn = "LPG", NameBs = "Autoplin" },
                new FuelType { Id = 4, NameEn = "Hybrid", NameBs = "Hibrid" },
                new FuelType { Id = 5, NameEn = "Plug-in hybrid", NameBs = "Plug-in hibrid" },
                new FuelType { Id = 6, NameEn = "Electric", NameBs = "Električni" }
            );
        }

        private void SeedServiceCategories(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ServiceCategory>().HasData(
                new ServiceCategory { Id = 1, NameEn = "Oil change", NameBs = "Zamjena ulja" },
                new ServiceCategory { Id = 2, NameEn = "Minor service", NameBs = "Mali servis" },
                new ServiceCategory { Id = 3, NameEn = "Major service", NameBs = "Veliki servis" },
                new ServiceCategory { Id = 4, NameEn = "Brakes", NameBs = "Kočnice" },
                new ServiceCategory { Id = 5, NameEn = "Tyres", NameBs = "Gume" },
                new ServiceCategory { Id = 6, NameEn = "Diagnostics", NameBs = "Dijagnostika" },
                new ServiceCategory { Id = 7, NameEn = "Air conditioning", NameBs = "Klima uređaj" },
                new ServiceCategory { Id = 8, NameEn = "Suspension", NameBs = "Ovjes" },
                new ServiceCategory { Id = 9, NameEn = "Electrical system", NameBs = "Elektrika" },
                new ServiceCategory { Id = 10, NameEn = "Bodywork", NameBs = "Limarija" },
                // For work that fits no other service (e.g. hub centring rings, a steering rack repair kit);
                // the client describes it in the note of the appointment.
                new ServiceCategory { Id = ServiceCategory.OtherId, NameEn = "Other", NameBs = "Ostalo" }
            );
        }

        private void SeedTags(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tag>().HasData(
                new Tag { Id = 1, NameEn = "Budget", NameBs = "Povoljno" },
                new Tag { Id = 2, NameEn = "Mid-range", NameBs = "Srednji rang" },
                new Tag { Id = 3, NameEn = "Premium", NameBs = "Premium" },
                new Tag { Id = 4, NameEn = "Quick service", NameBs = "Brza usluga" },
                new Tag { Id = 5, NameEn = "VW Group specialist", NameBs = "Specijalist za VW grupu" },
                new Tag { Id = 6, NameEn = "German cars", NameBs = "Njemačka vozila" },
                new Tag { Id = 7, NameEn = "French cars", NameBs = "Francuska vozila" },
                new Tag { Id = 8, NameEn = "Japanese and Korean cars", NameBs = "Japanska i korejska vozila" },
                new Tag { Id = 9, NameEn = "Diesel specialist", NameBs = "Specijalist za dizel motore" },
                new Tag { Id = 10, NameEn = "Hybrid and electric", NameBs = "Hibridna i električna vozila" }
            );
        }

        // Descriptions, parts and other texts that people enter in the applications are in Bosnian, like real data.
        private void SeedWorkshops(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workshop>().HasData(
                new Workshop
                {
                    Id = 1,
                    Name = "Neretva Auto Service",
                    Description = "Kompletan servis za sve marke, specijalizirani za vozila VW grupe.",
                    Address = "Kralja Tvrtka 12",
                    CityId = 1,
                    Latitude = 43.3446,
                    Longitude = 17.8079,
                    PhoneNumber = "+387 36 555 101",
                    Email = "info@neretva-auto.ba",
                    OpensAt = new TimeOnly(8, 0),
                    ClosesAt = new TimeOnly(17, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 2,
                    Name = "Bijeli Brijeg Car Care",
                    Description = "Brza zamjena ulja i mali servisi dok čekate.",
                    Address = "Bijeli Brijeg 45",
                    CityId = 1,
                    Latitude = 43.3489,
                    Longitude = 17.797,
                    PhoneNumber = "+387 36 555 102",
                    Email = "contact@bbcarcare.ba",
                    OpensAt = new TimeOnly(7, 30),
                    ClosesAt = new TimeOnly(16, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 3,
                    Name = "Zalik Auto Clinic",
                    Description = "Dijagnostika i popravka elektrike na modernim i hibridnim vozilima.",
                    Address = "Zalik bb",
                    CityId = 1,
                    Latitude = 43.362,
                    Longitude = 17.815,
                    PhoneNumber = "+387 36 555 103",
                    Email = "service@zalik-clinic.ba",
                    OpensAt = new TimeOnly(8, 0),
                    ClosesAt = new TimeOnly(18, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 4,
                    Name = "Rodoč Truck and Car",
                    Description = "Dizel motori, ovjes i kočnice za automobile i kombije.",
                    Address = "Rodoč 7",
                    CityId = 1,
                    Latitude = 43.313,
                    Longitude = 17.807,
                    PhoneNumber = "+387 36 555 104",
                    Email = "rodoc@truckandcar.ba",
                    OpensAt = new TimeOnly(7, 0),
                    ClosesAt = new TimeOnly(15, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 5,
                    Name = "Premium Motors Široki Brijeg",
                    Description = "Premium servis za njemačka vozila s originalnim dijelovima.",
                    Address = "Fra Didaka Buntića 20",
                    CityId = 7,
                    Latitude = 43.383,
                    Longitude = 17.594,
                    PhoneNumber = "+387 39 555 105",
                    Email = "info@premium-motors.ba",
                    OpensAt = new TimeOnly(8, 0),
                    ClosesAt = new TimeOnly(16, 30),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 6,
                    Name = "Čapljina Express Service",
                    Description = "Gume, kočnice i brzi pregledi prije dužeg puta.",
                    Address = "Trg kralja Tomislava 3",
                    CityId = 8,
                    Latitude = 43.119,
                    Longitude = 17.684,
                    PhoneNumber = "+387 36 555 106",
                    Email = "express@capljina-service.ba",
                    OpensAt = new TimeOnly(8, 0),
                    ClosesAt = new TimeOnly(17, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 7,
                    Name = "Sarajevo City Garage",
                    Description = "Veliki servisi i klima uređaji za francuska i azijska vozila.",
                    Address = "Zmaja od Bosne 50",
                    CityId = 2,
                    Latitude = 43.8563,
                    Longitude = 18.4131,
                    PhoneNumber = "+387 33 555 107",
                    Email = "garage@sarajevo-city.ba",
                    OpensAt = new TimeOnly(8, 0),
                    ClosesAt = new TimeOnly(18, 0),
                    IsActive = true
                },
                new Workshop
                {
                    Id = 8,
                    Name = "Zavidovići Auto Centar",
                    Description = "Porodična radionica za svakodnevne popravke po fer cijenama.",
                    Address = "Alije Izetbegovića 15",
                    CityId = 13,
                    Latitude = 44.446,
                    Longitude = 18.15,
                    PhoneNumber = "+387 32 555 108",
                    Email = "info@zavidovici-auto.ba",
                    OpensAt = new TimeOnly(7, 30),
                    ClosesAt = new TimeOnly(15, 30),
                    IsActive = true
                }
            );
        }

        private void SeedWorkshopTags(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkshopTag>().HasData(
                new WorkshopTag { WorkshopId = 1, TagId = 2 },
                new WorkshopTag { WorkshopId = 1, TagId = 5 },
                new WorkshopTag { WorkshopId = 1, TagId = 6 },
                new WorkshopTag { WorkshopId = 1, TagId = 4 },
                new WorkshopTag { WorkshopId = 2, TagId = 1 },
                new WorkshopTag { WorkshopId = 2, TagId = 4 },
                new WorkshopTag { WorkshopId = 2, TagId = 10 },
                new WorkshopTag { WorkshopId = 3, TagId = 3 },
                new WorkshopTag { WorkshopId = 3, TagId = 10 },
                new WorkshopTag { WorkshopId = 3, TagId = 8 },
                new WorkshopTag { WorkshopId = 4, TagId = 1 },
                new WorkshopTag { WorkshopId = 4, TagId = 9 },
                new WorkshopTag { WorkshopId = 4, TagId = 6 },
                new WorkshopTag { WorkshopId = 5, TagId = 3 },
                new WorkshopTag { WorkshopId = 5, TagId = 6 },
                new WorkshopTag { WorkshopId = 5, TagId = 5 },
                new WorkshopTag { WorkshopId = 6, TagId = 1 },
                new WorkshopTag { WorkshopId = 6, TagId = 4 },
                new WorkshopTag { WorkshopId = 6, TagId = 7 },
                new WorkshopTag { WorkshopId = 7, TagId = 2 },
                new WorkshopTag { WorkshopId = 7, TagId = 7 },
                new WorkshopTag { WorkshopId = 7, TagId = 8 },
                new WorkshopTag { WorkshopId = 8, TagId = 1 },
                new WorkshopTag { WorkshopId = 8, TagId = 9 },
                new WorkshopTag { WorkshopId = 8, TagId = 7 }
            );
        }

        private void SeedWorkshopServiceCategories(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkshopServiceCategory>().HasData(
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 6 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 7 },
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 8 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 5 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 9 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 6 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 7 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 9 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 8 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 6 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 7 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 8 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 9 },
                new WorkshopServiceCategory { WorkshopId = 6, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 6, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 6, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 6, ServiceCategoryId = 5 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 5 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 8 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 10 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 1 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 2 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 3 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 4 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 6 },
                // Every workshop also takes work that fits no other service.
                new WorkshopServiceCategory { WorkshopId = 1, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 2, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 3, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 4, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 5, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 6, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 7, ServiceCategoryId = 11 },
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 11 }
            );
        }

        private void SeedVehicles(ModelBuilder modelBuilder)
        {
            // Vehicles of the test client "mobile" (user 2).
            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { Id = 1, OwnerId = 2, VehicleBrandId = 1, Model = "Golf 7", LicensePlate = "A12-B-345", FuelTypeId = 2, Year = 2015, CreatedAt = SeedDate },
                new Vehicle { Id = 2, OwnerId = 2, VehicleBrandId = 2, Model = "Octavia", LicensePlate = "M45-K-678", FuelTypeId = 1, Year = 2019, CreatedAt = SeedDate }
            );
        }

        private void SeedParts(ModelBuilder modelBuilder)
        {
            // Every workshop has the same basic parts, each at its own prices.
            modelBuilder.Entity<Part>().HasData(
                new Part { Id = 1, WorkshopId = 1, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 85.00m, CreatedAt = SeedDate },
                new Part { Id = 2, WorkshopId = 1, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 65.00m, CreatedAt = SeedDate },
                new Part { Id = 3, WorkshopId = 1, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 18.50m, CreatedAt = SeedDate },
                new Part { Id = 4, WorkshopId = 1, Name = "Filter ulja", PartNumber = "03N115562", Price = 22.00m, CreatedAt = SeedDate },
                new Part { Id = 5, WorkshopId = 1, Name = "Motorno ulje 5W-30 (1 l)", Price = 16.00m, CreatedAt = SeedDate },
                new Part { Id = 6, WorkshopId = 1, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 28.00m, CreatedAt = SeedDate },
                new Part { Id = 7, WorkshopId = 1, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 240.00m, CreatedAt = SeedDate },
                new Part { Id = 8, WorkshopId = 2, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 76.50m, CreatedAt = SeedDate },
                new Part { Id = 9, WorkshopId = 2, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 58.50m, CreatedAt = SeedDate },
                new Part { Id = 10, WorkshopId = 2, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 16.50m, CreatedAt = SeedDate },
                new Part { Id = 11, WorkshopId = 2, Name = "Filter ulja", PartNumber = "03N115562", Price = 20.00m, CreatedAt = SeedDate },
                new Part { Id = 12, WorkshopId = 2, Name = "Motorno ulje 5W-30 (1 l)", Price = 14.50m, CreatedAt = SeedDate },
                new Part { Id = 13, WorkshopId = 2, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 25.00m, CreatedAt = SeedDate },
                new Part { Id = 14, WorkshopId = 2, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 216.00m, CreatedAt = SeedDate },
                new Part { Id = 15, WorkshopId = 3, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 97.50m, CreatedAt = SeedDate },
                new Part { Id = 16, WorkshopId = 3, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 75.00m, CreatedAt = SeedDate },
                new Part { Id = 17, WorkshopId = 3, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 21.50m, CreatedAt = SeedDate },
                new Part { Id = 18, WorkshopId = 3, Name = "Filter ulja", PartNumber = "03N115562", Price = 25.50m, CreatedAt = SeedDate },
                new Part { Id = 19, WorkshopId = 3, Name = "Motorno ulje 5W-30 (1 l)", Price = 18.50m, CreatedAt = SeedDate },
                new Part { Id = 20, WorkshopId = 3, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 32.00m, CreatedAt = SeedDate },
                new Part { Id = 21, WorkshopId = 3, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 276.00m, CreatedAt = SeedDate },
                new Part { Id = 22, WorkshopId = 4, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 81.00m, CreatedAt = SeedDate },
                new Part { Id = 23, WorkshopId = 4, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 62.00m, CreatedAt = SeedDate },
                new Part { Id = 24, WorkshopId = 4, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 17.50m, CreatedAt = SeedDate },
                new Part { Id = 25, WorkshopId = 4, Name = "Filter ulja", PartNumber = "03N115562", Price = 21.00m, CreatedAt = SeedDate },
                new Part { Id = 26, WorkshopId = 4, Name = "Motorno ulje 5W-30 (1 l)", Price = 15.00m, CreatedAt = SeedDate },
                new Part { Id = 27, WorkshopId = 4, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 26.50m, CreatedAt = SeedDate },
                new Part { Id = 28, WorkshopId = 4, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 228.00m, CreatedAt = SeedDate },
                new Part { Id = 29, WorkshopId = 5, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 102.00m, CreatedAt = SeedDate },
                new Part { Id = 30, WorkshopId = 5, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 78.00m, CreatedAt = SeedDate },
                new Part { Id = 31, WorkshopId = 5, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 22.00m, CreatedAt = SeedDate },
                new Part { Id = 32, WorkshopId = 5, Name = "Filter ulja", PartNumber = "03N115562", Price = 26.50m, CreatedAt = SeedDate },
                new Part { Id = 33, WorkshopId = 5, Name = "Motorno ulje 5W-30 (1 l)", Price = 19.00m, CreatedAt = SeedDate },
                new Part { Id = 34, WorkshopId = 5, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 33.50m, CreatedAt = SeedDate },
                new Part { Id = 35, WorkshopId = 5, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 288.00m, CreatedAt = SeedDate },
                new Part { Id = 36, WorkshopId = 6, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 76.50m, CreatedAt = SeedDate },
                new Part { Id = 37, WorkshopId = 6, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 58.50m, CreatedAt = SeedDate },
                new Part { Id = 38, WorkshopId = 6, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 16.50m, CreatedAt = SeedDate },
                new Part { Id = 39, WorkshopId = 6, Name = "Filter ulja", PartNumber = "03N115562", Price = 20.00m, CreatedAt = SeedDate },
                new Part { Id = 40, WorkshopId = 6, Name = "Motorno ulje 5W-30 (1 l)", Price = 14.50m, CreatedAt = SeedDate },
                new Part { Id = 41, WorkshopId = 6, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 25.00m, CreatedAt = SeedDate },
                new Part { Id = 42, WorkshopId = 6, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 216.00m, CreatedAt = SeedDate },
                new Part { Id = 43, WorkshopId = 7, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 89.00m, CreatedAt = SeedDate },
                new Part { Id = 44, WorkshopId = 7, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 68.00m, CreatedAt = SeedDate },
                new Part { Id = 45, WorkshopId = 7, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 19.50m, CreatedAt = SeedDate },
                new Part { Id = 46, WorkshopId = 7, Name = "Filter ulja", PartNumber = "03N115562", Price = 23.00m, CreatedAt = SeedDate },
                new Part { Id = 47, WorkshopId = 7, Name = "Motorno ulje 5W-30 (1 l)", Price = 17.00m, CreatedAt = SeedDate },
                new Part { Id = 48, WorkshopId = 7, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 29.50m, CreatedAt = SeedDate },
                new Part { Id = 49, WorkshopId = 7, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 252.00m, CreatedAt = SeedDate },
                new Part { Id = 50, WorkshopId = 8, Name = "Prednji kočioni disk", PartNumber = "1K0615301AA", Price = 78.00m, CreatedAt = SeedDate },
                new Part { Id = 51, WorkshopId = 8, Name = "Prednje kočione pločice (set)", PartNumber = "1K0698151", Price = 60.00m, CreatedAt = SeedDate },
                new Part { Id = 52, WorkshopId = 8, Name = "Kočiona tečnost DOT 4 (1 l)", Price = 17.00m, CreatedAt = SeedDate },
                new Part { Id = 53, WorkshopId = 8, Name = "Filter ulja", PartNumber = "03N115562", Price = 20.00m, CreatedAt = SeedDate },
                new Part { Id = 54, WorkshopId = 8, Name = "Motorno ulje 5W-30 (1 l)", Price = 14.50m, CreatedAt = SeedDate },
                new Part { Id = 55, WorkshopId = 8, Name = "Filter zraka", PartNumber = "5Q0129620B", Price = 26.00m, CreatedAt = SeedDate },
                new Part { Id = 56, WorkshopId = 8, Name = "Set zupčastog kaiša", PartNumber = "530055032", Price = 221.00m, CreatedAt = SeedDate }
            );
        }

        private void SeedReplacementVehicles(ModelBuilder modelBuilder)
        {
            // Fleets of the workshops that lend replacement vehicles.
            modelBuilder.Entity<ReplacementVehicle>().HasData(
                new ReplacementVehicle { Id = 1, WorkshopId = 1, VehicleBrandId = 2, Model = "Fabia", LicensePlate = "A55-M-101", FuelTypeId = 1, Year = 2020, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 2, WorkshopId = 1, VehicleBrandId = 1, Model = "Polo", LicensePlate = "A55-M-102", FuelTypeId = 2, Year = 2018, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 3, WorkshopId = 1, VehicleBrandId = 7, Model = "Clio", LicensePlate = "A55-M-103", FuelTypeId = 1, Year = 2021, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 4, WorkshopId = 2, VehicleBrandId = 16, Model = "Sandero", LicensePlate = "A55-M-104", FuelTypeId = 1, Year = 2019, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 5, WorkshopId = 4, VehicleBrandId = 16, Model = "Duster", LicensePlate = "A55-M-105", FuelTypeId = 2, Year = 2021, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 6, WorkshopId = 5, VehicleBrandId = 2, Model = "Octavia", LicensePlate = "K22-T-106", FuelTypeId = 2, Year = 2020, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 7, WorkshopId = 7, VehicleBrandId = 11, Model = "Yaris", LicensePlate = "E33-J-107", FuelTypeId = 4, Year = 2022, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 8, WorkshopId = 7, VehicleBrandId = 7, Model = "Clio", LicensePlate = "E33-J-108", FuelTypeId = 2, Year = 2017, CreatedAt = SeedDate }
            );
        }
    }
}
