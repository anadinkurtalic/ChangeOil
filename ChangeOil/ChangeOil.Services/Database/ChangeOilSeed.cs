using ChangeOil.Model.Access;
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
        }

        private void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new
                {
                    Id = 1,
                    Name = RoleNames.Admin,
                    Description = "Workshop employee with access to the administration (desktop) application",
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
                }
            );
        }

        // The password for both users is "test". Hash and salt were generated with the PBKDF2 algorithm from CryptoService.
        private void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "desktop@changeoil.ba",
                    Username = "desktop",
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
                }
            );
        }

        private void SeedUserRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>().HasData(
                new { Id = 1, UserId = 1, RoleId = 1, DateAssigned = SeedDate },
                new { Id = 2, UserId = 2, RoleId = 2, DateAssigned = SeedDate }
            );
        }

        private void SeedCountries(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "Bosnia and Herzegovina" },
                new Country { Id = 2, Name = "Croatia" },
                new Country { Id = 3, Name = "Serbia" },
                new Country { Id = 4, Name = "Montenegro" },
                new Country { Id = 5, Name = "Slovenia" }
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
                new FuelType { Id = 1, Name = "Petrol" },
                new FuelType { Id = 2, Name = "Diesel" },
                new FuelType { Id = 3, Name = "LPG" },
                new FuelType { Id = 4, Name = "Hybrid" },
                new FuelType { Id = 5, Name = "Plug-in hybrid" },
                new FuelType { Id = 6, Name = "Electric" }
            );
        }

        private void SeedServiceCategories(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ServiceCategory>().HasData(
                new ServiceCategory { Id = 1, Name = "Oil change" },
                new ServiceCategory { Id = 2, Name = "Minor service" },
                new ServiceCategory { Id = 3, Name = "Major service" },
                new ServiceCategory { Id = 4, Name = "Brakes" },
                new ServiceCategory { Id = 5, Name = "Tyres" },
                new ServiceCategory { Id = 6, Name = "Diagnostics" },
                new ServiceCategory { Id = 7, Name = "Air conditioning" },
                new ServiceCategory { Id = 8, Name = "Suspension" },
                new ServiceCategory { Id = 9, Name = "Electrical system" },
                new ServiceCategory { Id = 10, Name = "Bodywork" }
            );
        }

        private void SeedTags(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "Budget" },
                new Tag { Id = 2, Name = "Mid-range" },
                new Tag { Id = 3, Name = "Premium" },
                new Tag { Id = 4, Name = "Quick service" },
                new Tag { Id = 5, Name = "VW Group specialist" },
                new Tag { Id = 6, Name = "German cars" },
                new Tag { Id = 7, Name = "French cars" },
                new Tag { Id = 8, Name = "Japanese and Korean cars" },
                new Tag { Id = 9, Name = "Diesel specialist" },
                new Tag { Id = 10, Name = "Hybrid and electric" }
            );
        }
    }
}
