using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services.Database
{
    public partial class ChangeOilDbContext
    {
        // Initial data is inserted through migrations (HasData). All dates are fixed because migrations must be deterministic.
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
            SeedAppointments(modelBuilder);
            SeedRepairs(modelBuilder);
            SeedParts(modelBuilder);
            SeedRepairParts(modelBuilder);
            SeedReplacementVehicles(modelBuilder);
            SeedReplacementVehicleReservations(modelBuilder);
            SeedReviews(modelBuilder);
            SeedPayments(modelBuilder);
            SeedActivities(modelBuilder);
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
                    FirstName = "Client",
                    LastName = "User",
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
                new ServiceCategory { Id = 10, NameEn = "Bodywork", NameBs = "Limarija" }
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

        private void SeedWorkshops(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workshop>().HasData(
                new Workshop
                {
                    Id = 1,
                    Name = "Neretva Auto Service",
                    Description = "Full service for all makes, specialised in the Volkswagen Group.",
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
                    Description = "Fast oil changes and minor services while you wait.",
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
                    Description = "Diagnostics and electrical repairs for modern and hybrid vehicles.",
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
                    Description = "Diesel engines, suspension and brakes for cars and vans.",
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
                    Description = "Premium service for German cars with genuine parts.",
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
                    Description = "Tyres, brakes and quick checks before a long trip.",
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
                    Description = "Major services and air conditioning for French and Asian cars.",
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
                    Description = "Family workshop for everyday repairs at fair prices.",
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
                new WorkshopServiceCategory { WorkshopId = 8, ServiceCategoryId = 6 }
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

        private void SeedAppointments(ModelBuilder modelBuilder)
        {
            // Appointments in Neretva Auto Service (workshop 1, open 08:00-17:00): two of the test client "mobile"
            // and one of a client without an account who called the workshop.
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    Id = 1, WorkshopId = 1, ClientId = 2, VehicleId = 1, ServiceCategoryId = 3,
                    StartsAt = new DateTime(2027, 1, 11, 9, 0, 0), Note = "Timing belt change as well, please.",
                    Status = AppointmentStatus.Pending, CreatedAt = SeedDate
                },
                new Appointment
                {
                    Id = 2, WorkshopId = 1, ClientId = 2, VehicleId = 2, ServiceCategoryId = 1,
                    StartsAt = new DateTime(2027, 1, 12, 10, 0, 0),
                    Status = AppointmentStatus.Approved, CreatedAt = SeedDate
                },
                new Appointment
                {
                    Id = 3, WorkshopId = 1, ServiceCategoryId = 4,
                    StartsAt = new DateTime(2027, 1, 11, 11, 0, 0),
                    WalkInCustomerName = "Mirsad Hodžić", WalkInCustomerPhone = "+387 61 222 333",
                    WalkInVehicleDescription = "Opel Astra, A11-B-111",
                    Status = AppointmentStatus.Approved, CreatedAt = SeedDate
                },
                // The Golf was brought in for its brake appointment, so a repair was opened from it.
                new Appointment
                {
                    Id = 4, WorkshopId = 1, ClientId = 2, VehicleId = 1, ServiceCategoryId = 4,
                    StartsAt = new DateTime(2026, 12, 21, 8, 0, 0), Note = "The brakes squeak.",
                    Status = AppointmentStatus.Completed, CreatedAt = SeedDate
                },
                // An earlier oil change of the Octavia, already finished, paid and reviewed.
                new Appointment
                {
                    Id = 5, WorkshopId = 1, ClientId = 2, VehicleId = 2, ServiceCategoryId = 1,
                    StartsAt = new DateTime(2026, 12, 14, 9, 0, 0),
                    Status = AppointmentStatus.Completed, CreatedAt = SeedDate
                }
            );
        }

        private void SeedParts(ModelBuilder modelBuilder)
        {
            // Price list of Neretva Auto Service (workshop 1).
            modelBuilder.Entity<Part>().HasData(
                new Part { Id = 1, WorkshopId = 1, Name = "Front brake disc", PartNumber = "1K0615301AA", Price = 85.00m, CreatedAt = SeedDate },
                new Part { Id = 2, WorkshopId = 1, Name = "Front brake pads (set)", PartNumber = "1K0698151", Price = 65.00m, CreatedAt = SeedDate },
                new Part { Id = 3, WorkshopId = 1, Name = "Brake fluid DOT 4 (1 l)", Price = 18.50m, CreatedAt = SeedDate },
                new Part { Id = 4, WorkshopId = 1, Name = "Oil filter", PartNumber = "03N115562", Price = 22.00m, CreatedAt = SeedDate },
                new Part { Id = 5, WorkshopId = 1, Name = "Engine oil 5W-30 (1 l)", Price = 16.00m, CreatedAt = SeedDate },
                new Part { Id = 6, WorkshopId = 1, Name = "Air filter", PartNumber = "5Q0129620B", Price = 28.00m, CreatedAt = SeedDate },
                new Part { Id = 7, WorkshopId = 1, Name = "Timing belt kit", PartNumber = "530055032", Price = 240.00m, CreatedAt = SeedDate }
            );
        }

        private void SeedRepairParts(ModelBuilder modelBuilder)
        {
            // Parts used so far on the brake repair of the Golf (repair 1).
            modelBuilder.Entity<RepairPart>().HasData(
                new RepairPart { Id = 1, RepairId = 1, PartId = 2, Quantity = 1, UnitPrice = 65.00m },
                new RepairPart { Id = 2, RepairId = 1, PartId = 3, Quantity = 1, UnitPrice = 18.50m },
                new RepairPart { Id = 3, RepairId = 2, PartId = 4, Quantity = 1, UnitPrice = 22.00m },
                new RepairPart { Id = 4, RepairId = 2, PartId = 5, Quantity = 4, UnitPrice = 16.00m }
            );
        }

        private void SeedReplacementVehicles(ModelBuilder modelBuilder)
        {
            // Fleet of Neretva Auto Service (workshop 1).
            modelBuilder.Entity<ReplacementVehicle>().HasData(
                new ReplacementVehicle { Id = 1, WorkshopId = 1, VehicleBrandId = 2, Model = "Fabia", LicensePlate = "A55-M-101", FuelTypeId = 1, Year = 2020, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 2, WorkshopId = 1, VehicleBrandId = 1, Model = "Polo", LicensePlate = "A55-M-102", FuelTypeId = 2, Year = 2018, CreatedAt = SeedDate },
                new ReplacementVehicle { Id = 3, WorkshopId = 1, VehicleBrandId = 7, Model = "Clio", LicensePlate = "A55-M-103", FuelTypeId = 1, Year = 2021, CreatedAt = SeedDate }
            );
        }

        private void SeedReplacementVehicleReservations(ModelBuilder modelBuilder)
        {
            // The client of the brake repair (repair 1) drives the Fabia until the parts arrive and the car is done.
            modelBuilder.Entity<ReplacementVehicleReservation>().HasData(
                new ReplacementVehicleReservation
                {
                    Id = 1, ReplacementVehicleId = 1, RepairId = 1,
                    DateFrom = new DateOnly(2026, 12, 21), DateTo = new DateOnly(2027, 1, 4), CreatedAt = SeedDate
                }
            );
        }

        private void SeedPayments(ModelBuilder modelBuilder)
        {
            // The oil change of the Octavia (repair 2): 30 KM labour + 22 KM filter + 4 x 16 KM oil, paid in cash.
            modelBuilder.Entity<Payment>().HasData(
                new Payment { Id = 1, RepairId = 2, Amount = 116.00m, Method = PaymentMethod.Cash, PaidAt = new DateTime(2026, 12, 14, 10, 5, 0) }
            );
        }

        private void SeedActivities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Activity>().HasData(
                new Activity { Id = 1, WorkshopId = 1, Type = ActivityType.RepairFinished, RepairId = 2, VehicleName = "Škoda Octavia", CreatedAt = new DateTime(2026, 12, 14, 9, 0, 0) },
                new Activity { Id = 2, WorkshopId = 1, Type = ActivityType.PaymentReceived, RepairId = 2, Amount = 116.00m, PaymentMethod = PaymentMethod.Cash, CreatedAt = new DateTime(2026, 12, 14, 9, 5, 0) },
                new Activity { Id = 3, WorkshopId = 1, Type = ActivityType.ReviewAdded, ClientName = "Client U.", Rating = 5, CreatedAt = new DateTime(2026, 12, 14, 17, 0, 0) },
                new Activity { Id = 4, WorkshopId = 1, Type = ActivityType.AppointmentBooked, ClientName = "Client User", VehicleName = "Volkswagen Golf 7", AppointmentStartsAt = new DateTime(2027, 1, 11, 9, 0, 0), CreatedAt = SeedDate }
            );
        }

        private void SeedReviews(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>().HasData(
                new Review
                {
                    Id = 1, RepairId = 2, WorkshopId = 1, ClientId = 2, Rating = 5,
                    Comment = "Fast and friendly, the car was ready in an hour.",
                    CreatedAt = new DateTime(2026, 12, 14, 18, 0, 0)
                }
            );
        }

        private void SeedRepairs(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Repair>().HasData(
                new Repair
                {
                    Id = 1, AppointmentId = 4,
                    ProblemDescription = "Front brake discs and pads are worn; the brake fluid has to be replaced.",
                    EstimatedDaysMin = 3, EstimatedDaysMax = 4,
                    Status = RepairStatus.WaitingForParts,
                    StartedAt = new DateTime(2026, 12, 21, 8, 30, 0)
                },
                new Repair
                {
                    Id = 2, AppointmentId = 5,
                    ProblemDescription = "Regular oil change with a new oil filter.",
                    EstimatedDaysMin = 1, EstimatedDaysMax = 1,
                    Status = RepairStatus.Finished, LabourPrice = 30.00m,
                    StartedAt = new DateTime(2026, 12, 14, 9, 10, 0),
                    FinishedAt = new DateTime(2026, 12, 14, 10, 0, 0)
                }
            );
        }
    }
}
