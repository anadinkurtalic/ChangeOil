using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services.Database
{
    public partial class ChangeOilDbContext : DbContext
    {
        public ChangeOilDbContext(DbContextOptions<ChangeOilDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<VehicleBrand> VehicleBrands { get; set; }
        public DbSet<FuelType> FuelTypes { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Workshop> Workshops { get; set; }
        public DbSet<WorkshopTag> WorkshopTags { get; set; }
        public DbSet<WorkshopServiceCategory> WorkshopServiceCategories { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<RepairPart> RepairParts { get; set; }
        public DbSet<ReplacementVehicle> ReplacementVehicles { get; set; }
        public DbSet<ReplacementVehicleReservation> ReplacementVehicleReservations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Activity> Activities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            CreateConfiguration(modelBuilder);

            CreateSeed(modelBuilder);
        }
    }
}
