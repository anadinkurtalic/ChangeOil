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

            modelBuilder.Entity<Country>().HasIndex(c => c.NameEn).IsUnique();
            modelBuilder.Entity<Country>().HasIndex(c => c.NameBs).IsUnique();

            // A city name only has to be unique within its country.
            modelBuilder.Entity<City>().HasIndex(c => new { c.CountryId, c.Name }).IsUnique();

            // A country that still has cities cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VehicleBrand>().HasIndex(b => b.Name).IsUnique();
            modelBuilder.Entity<FuelType>().HasIndex(f => f.NameEn).IsUnique();
            modelBuilder.Entity<FuelType>().HasIndex(f => f.NameBs).IsUnique();
            modelBuilder.Entity<ServiceCategory>().HasIndex(c => c.NameEn).IsUnique();
            modelBuilder.Entity<ServiceCategory>().HasIndex(c => c.NameBs).IsUnique();
            modelBuilder.Entity<Tag>().HasIndex(t => t.NameEn).IsUnique();
            modelBuilder.Entity<Tag>().HasIndex(t => t.NameBs).IsUnique();

            modelBuilder.Entity<Workshop>()
                .HasOne(w => w.City)
                .WithMany()
                .HasForeignKey(w => w.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkshopTag>().HasKey(wt => new { wt.WorkshopId, wt.TagId });

            modelBuilder.Entity<WorkshopTag>()
                .HasOne(wt => wt.Workshop)
                .WithMany(w => w.WorkshopTags)
                .HasForeignKey(wt => wt.WorkshopId)
                .OnDelete(DeleteBehavior.Cascade);

            // A tag that is still used by a workshop cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<WorkshopTag>()
                .HasOne(wt => wt.Tag)
                .WithMany()
                .HasForeignKey(wt => wt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkshopServiceCategory>().HasKey(ws => new { ws.WorkshopId, ws.ServiceCategoryId });

            modelBuilder.Entity<WorkshopServiceCategory>()
                .HasOne(ws => ws.Workshop)
                .WithMany(w => w.WorkshopServiceCategories)
                .HasForeignKey(ws => ws.WorkshopId)
                .OnDelete(DeleteBehavior.Cascade);

            // A service that is still offered by a workshop cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<WorkshopServiceCategory>()
                .HasOne(ws => ws.ServiceCategory)
                .WithMany()
                .HasForeignKey(ws => ws.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vehicle>().HasIndex(v => v.LicensePlate).IsUnique();

            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Owner)
                .WithMany()
                .HasForeignKey(v => v.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Brands and fuel types that vehicles use cannot be deleted (the services return a clear message first).
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.VehicleBrand)
                .WithMany()
                .HasForeignKey(v => v.VehicleBrandId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.FuelType)
                .WithMany()
                .HasForeignKey(v => v.FuelTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // One active (pending or approved) appointment per workshop and slot, even when two clients book at the same moment.
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.WorkshopId, a.StartsAt })
                .IsUnique()
                .HasFilter("[Status] IN (0, 1)");

            // Appointments are history: workshops, clients, vehicles and services they use cannot be deleted.
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Workshop)
                .WithMany()
                .HasForeignKey(a => a.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Client)
                .WithMany()
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Vehicle)
                .WithMany()
                .HasForeignKey(a => a.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.ServiceCategory)
                .WithMany()
                .HasForeignKey(a => a.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Appointment)
                .WithOne()
                .HasForeignKey<Repair>(r => r.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Part>().HasIndex(p => new { p.WorkshopId, p.Name }).IsUnique();

            modelBuilder.Entity<Part>()
                .HasOne(p => p.Workshop)
                .WithMany()
                .HasForeignKey(p => p.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            // One line per part on a repair; adding the same part again increases the quantity.
            modelBuilder.Entity<RepairPart>().HasIndex(rp => new { rp.RepairId, rp.PartId }).IsUnique();

            modelBuilder.Entity<RepairPart>()
                .HasOne(rp => rp.Repair)
                .WithMany(r => r.Parts)
                .HasForeignKey(rp => rp.RepairId)
                .OnDelete(DeleteBehavior.Cascade);

            // A part used on repairs cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<RepairPart>()
                .HasOne(rp => rp.Part)
                .WithMany()
                .HasForeignKey(rp => rp.PartId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReplacementVehicle>().HasIndex(v => v.LicensePlate).IsUnique();

            modelBuilder.Entity<ReplacementVehicle>()
                .HasOne(v => v.Workshop)
                .WithMany()
                .HasForeignKey(v => v.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReplacementVehicle>()
                .HasOne(v => v.VehicleBrand)
                .WithMany()
                .HasForeignKey(v => v.VehicleBrandId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReplacementVehicle>()
                .HasOne(v => v.FuelType)
                .WithMany()
                .HasForeignKey(v => v.FuelTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // A vehicle with reservations cannot be deleted (the service returns a clear message first).
            modelBuilder.Entity<ReplacementVehicleReservation>()
                .HasOne(r => r.ReplacementVehicle)
                .WithMany(v => v.Reservations)
                .HasForeignKey(r => r.ReplacementVehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReplacementVehicleReservation>()
                .HasOne(r => r.Repair)
                .WithOne(rp => rp.ReplacementVehicleReservation)
                .HasForeignKey<ReplacementVehicleReservation>(r => r.RepairId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>().HasIndex(r => r.RepairId).IsUnique();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Repair)
                .WithOne()
                .HasForeignKey<Review>(r => r.RepairId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Workshop)
                .WithMany(w => w.Reviews)
                .HasForeignKey(r => r.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Client)
                .WithMany()
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Repair)
                .WithOne(r => r.Payment)
                .HasForeignKey<Payment>(p => p.RepairId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Activity>().HasIndex(a => new { a.WorkshopId, a.CreatedAt });

            modelBuilder.Entity<Activity>()
                .HasOne(a => a.Workshop)
                .WithMany()
                .HasForeignKey(a => a.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Workshop)
                .WithMany(w => w.Administrators)
                .HasForeignKey(u => u.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
