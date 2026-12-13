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
        }

        private void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new
                {
                    Id = 1,
                    Name = RoleNames.Admin,
                    Description = "Zaposlenik servisa s pristupom administrativnom (desktop) dijelu aplikacije",
                    IsActive = true,
                    CreatedAt = SeedDate
                },
                new
                {
                    Id = 2,
                    Name = RoleNames.Klijent,
                    Description = "Vlasnik vozila koji koristi mobilnu aplikaciju",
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
                    LastName = "Servisa",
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
                    FirstName = "Klijent",
                    LastName = "Testni",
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
    }
}
