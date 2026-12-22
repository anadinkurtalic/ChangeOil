using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services.Database
{
    public partial class ChangeOilDbContext
    {
        private void CreateConfiguration(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Country>().HasIndex(c => c.Name).IsUnique();

            // A city name only has to be unique within its country.
            modelBuilder.Entity<City>().HasIndex(c => new { c.CountryId, c.Name }).IsUnique();

            // A country that still has cities cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VehicleBrand>().HasIndex(b => b.Name).IsUnique();
            modelBuilder.Entity<FuelType>().HasIndex(f => f.Name).IsUnique();
            modelBuilder.Entity<ServiceCategory>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Tag>().HasIndex(t => t.Name).IsUnique();
        }
    }
}
