using ChangeOil.Common.Services.Configuration;
using ChangeOil.Common.Services.CryptoService;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;
using ChangeOil.Services;
using ChangeOil.Services.Database;
using ChangeOil.Model.Enums;
using ChangeOil.Services.Localization;
using ChangeOil.Services.Geo;
using ChangeOil.Services.Payments;
using ChangeOil.Services.Validators;
using ChangeOil.WebAPI.Filters;
using ChangeOil.WebAPI.Services;
using ChangeOil.WebAPI.Services.AccessManager;
using ChangeOil.WebAPI.Services.Messaging;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Json.Serialization;

// All configuration comes from the .env file in the repository root (or from docker-compose.yml inside a container).
EnvFileLoader.Load();

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuthenticatedUserAccessor, HttpAuthenticatedUserAccessor>();

builder.Services.AddControllers(options => options.Filters.Add<ExceptionFilter>())
    // Statuses are sent as names ("Pending", "Approved"...) instead of numbers.
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Database (Code First, SQL Server)
var connectionString =
    $"Server={configuration.GetRequiredValue("SQL_HOST")},{configuration.GetRequiredValue("SQL_PORT")};" +
    $"Database={configuration.GetRequiredValue("SQL_DATABASE")};" +
    $"User Id=sa;Password={configuration.GetRequiredValue("SQL_SA_PASSWORD")};TrustServerCertificate=True;";
builder.Services.AddDbContext<ChangeOilDbContext>(options => options.UseSqlServer(connectionString));

// Mapster: mapping between entities and models
builder.Services.AddMapster();
TypeAdapterConfig<User, UserResponse>.NewConfig()
    .IgnoreNullValues(true)
    .Map(dest => dest.Role, src => src.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? string.Empty);
TypeAdapterConfig<UserUpdateRequest, User>.NewConfig().IgnoreNullValues(true);
// Translated reference data: "Name" is returned in the language of the request
TypeAdapterConfig<Country, CountryResponse>.NewConfig()
    .Map(dest => dest.Name, src => LocalizedText.Pick(src.NameEn, src.NameBs));
TypeAdapterConfig<FuelType, FuelTypeResponse>.NewConfig()
    .Map(dest => dest.Name, src => LocalizedText.Pick(src.NameEn, src.NameBs));
TypeAdapterConfig<ServiceCategory, ServiceCategoryResponse>.NewConfig()
    .Map(dest => dest.Name, src => LocalizedText.Pick(src.NameEn, src.NameBs));
TypeAdapterConfig<Tag, TagResponse>.NewConfig()
    .Map(dest => dest.Name, src => LocalizedText.Pick(src.NameEn, src.NameBs));
TypeAdapterConfig<City, CityResponse>.NewConfig()
    .Map(dest => dest.CountryName, src => LocalizedText.Pick(src.Country.NameEn, src.Country.NameBs));
TypeAdapterConfig<Vehicle, VehicleResponse>.NewConfig()
    .Map(dest => dest.FuelTypeName, src => LocalizedText.Pick(src.FuelType.NameEn, src.FuelType.NameBs));
TypeAdapterConfig<Appointment, AppointmentResponse>.NewConfig()
    .Map(dest => dest.ClientName, src => src.Client != null ? src.Client.FirstName + " " + src.Client.LastName : src.WalkInCustomerName ?? string.Empty)
    .Map(dest => dest.ClientPhone, src => src.Client != null ? src.Client.PhoneNumber : src.WalkInCustomerPhone)
    .Map(dest => dest.VehicleName, src => src.Vehicle != null ? src.Vehicle.VehicleBrand.Name + " " + src.Vehicle.Model : src.WalkInVehicleDescription ?? string.Empty)
    .Map(dest => dest.LicensePlate, src => src.Vehicle != null ? src.Vehicle.LicensePlate : src.WalkInLicensePlate)
    .Map(dest => dest.ServiceName, src => LocalizedText.Pick(src.ServiceCategory.NameEn, src.ServiceCategory.NameBs));
TypeAdapterConfig<Repair, RepairResponse>.NewConfig()
    .Map(dest => dest.WorkshopId, src => src.Appointment.WorkshopId)
    .Map(dest => dest.WorkshopName, src => src.Appointment.Workshop.Name)
    .Map(dest => dest.ClientId, src => src.Appointment.ClientId)
    .Map(dest => dest.ClientName, src => src.Appointment.Client != null ? src.Appointment.Client.FirstName + " " + src.Appointment.Client.LastName : src.Appointment.WalkInCustomerName ?? string.Empty)
    .Map(dest => dest.ClientPhone, src => src.Appointment.Client != null ? src.Appointment.Client.PhoneNumber : src.Appointment.WalkInCustomerPhone)
    .Map(dest => dest.VehicleId, src => src.Appointment.VehicleId)
    .Map(dest => dest.VehicleName, src => src.Appointment.Vehicle != null ? src.Appointment.Vehicle.VehicleBrand.Name + " " + src.Appointment.Vehicle.Model : src.Appointment.WalkInVehicleDescription ?? string.Empty)
    .Map(dest => dest.LicensePlate, src => src.Appointment.Vehicle != null ? src.Appointment.Vehicle.LicensePlate : src.Appointment.WalkInLicensePlate)
    .Map(dest => dest.ServiceName, src => LocalizedText.Pick(src.Appointment.ServiceCategory.NameEn, src.Appointment.ServiceCategory.NameBs))
    .Map(dest => dest.Parts, src => src.Parts.OrderBy(rp => rp.Part.Name))
    .Map(dest => dest.PartsPrice, src => src.Parts.Sum(rp => rp.Quantity * rp.UnitPrice))
    .Map(dest => dest.TotalPrice, src => (src.LabourPrice ?? 0) + src.Parts.Sum(rp => rp.Quantity * rp.UnitPrice))
    .Map(dest => dest.ReplacementVehicleId, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.ReplacementVehicleId : (int?)null)
    .Map(dest => dest.ReplacementVehicleName, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.ReplacementVehicle.VehicleBrand.Name + " " + src.ReplacementVehicleReservation.ReplacementVehicle.Model : null)
    .Map(dest => dest.ReplacementVehicleLicensePlate, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.ReplacementVehicle.LicensePlate : null)
    .Map(dest => dest.ReplacementVehicleImageBase64, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.ReplacementVehicle.ImageBase64 : null)
    .Map(dest => dest.ReplacementDateFrom, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.DateFrom : (DateOnly?)null)
    .Map(dest => dest.ReplacementDateTo, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.DateTo : (DateOnly?)null)
    .Map(dest => dest.ReplacementReturnedOn, src => src.ReplacementVehicleReservation != null ? src.ReplacementVehicleReservation.ReturnedOn : null)
    .Map(dest => dest.IsPaid, src => src.Payment != null)
    .Map(dest => dest.PaymentMethod, src => src.Payment != null ? src.Payment.Method : (PaymentMethod?)null)
    .Map(dest => dest.PaidAt, src => src.Payment != null ? src.Payment.PaidAt : (DateTime?)null);
TypeAdapterConfig<Payment, PaymentResponse>.NewConfig()
    .Map(dest => dest.ClientName, src => src.Repair.Appointment.Client != null ? src.Repair.Appointment.Client.FirstName + " " + src.Repair.Appointment.Client.LastName : src.Repair.Appointment.WalkInCustomerName ?? string.Empty)
    .Map(dest => dest.VehicleName, src => src.Repair.Appointment.Vehicle != null ? src.Repair.Appointment.Vehicle.VehicleBrand.Name + " " + src.Repair.Appointment.Vehicle.Model : src.Repair.Appointment.WalkInVehicleDescription ?? string.Empty);
TypeAdapterConfig<Activity, ActivityResponse>.NewConfig()
    .Map(dest => dest.Description, src => ActivityText.Describe(src))
    // Stored in UTC; marked as such so the apps show it in local time.
    .Map(dest => dest.CreatedAt, src => DateTime.SpecifyKind(src.CreatedAt, DateTimeKind.Utc));
TypeAdapterConfig<ReplacementVehicle, ReplacementVehicleResponse>.NewConfig()
    .Map(dest => dest.FuelTypeName, src => LocalizedText.Pick(src.FuelType.NameEn, src.FuelType.NameBs))
    .Map(dest => dest.IsAvailable, src => ReplacementAvailability.IsAvailableToday(src.Reservations))
    .Map(dest => dest.AvailableFrom, src => ReplacementAvailability.FirstFreeDay(src.Reservations));
TypeAdapterConfig<RepairPart, RepairPartResponse>.NewConfig()
    .Map(dest => dest.PartNumber, src => src.Part.PartNumber)
    .Map(dest => dest.TotalPrice, src => src.Quantity * src.UnitPrice);
TypeAdapterConfig<Workshop, WorkshopResponse>.NewConfig()
    .Map(dest => dest.Tags, src => src.WorkshopTags.Select(wt => wt.Tag).OrderBy(t => LocalizedText.Pick(t.NameEn, t.NameBs)))
    .Map(dest => dest.Services, src => src.WorkshopServiceCategories.Select(ws => ws.ServiceCategory).OrderBy(c => LocalizedText.Pick(c.NameEn, c.NameBs)))
    .Map(dest => dest.AverageRating, src => src.Reviews.Count == 0 ? 0 : Math.Round(src.Reviews.Average(r => r.Rating), 1))
    .Map(dest => dest.ReviewCount, src => src.Reviews.Count);
TypeAdapterConfig<Review, ReviewResponse>.NewConfig()
    .Map(dest => dest.ClientName, src => src.Client.FirstName + " " + (src.Client.LastName.Length > 0 ? src.Client.LastName.Substring(0, 1) + "." : string.Empty))
    .Map(dest => dest.ServiceName, src => LocalizedText.Pick(src.Repair.Appointment.ServiceCategory.NameEn, src.Repair.Appointment.ServiceCategory.NameBs));

// Application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IAccessManager, AccessManager>();
builder.Services.AddScoped<ICryptoService, CryptoService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IVehicleBrandService, VehicleBrandService>();
builder.Services.AddScoped<IFuelTypeService, FuelTypeService>();
builder.Services.AddScoped<IServiceCategoryService, ServiceCategoryService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IWorkshopService, WorkshopService>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IRepairService, RepairService>();
builder.Services.AddScoped<IPartService, PartService>();
builder.Services.AddScoped<IReplacementVehicleService, ReplacementVehicleService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddSingleton(PayPalSettings.FromConfiguration(configuration));
builder.Services.AddHttpClient<IPayPalClient, PayPalClient>();
builder.Services.AddHttpClient<IRoadDistanceClient, OsrmRoadDistanceClient>();

// Validators
builder.Services.AddScoped<IValidator<UserInsertRequest>, UserInsertValidator>();
builder.Services.AddScoped<IValidator<ReportSendRequest>, ReportSendValidator>();
builder.Services.AddScoped<IValidator<UserUpdateRequest>, UserUpdateValidator>();
builder.Services.AddScoped<IValidator<CountryInsertRequest>, CountryInsertValidator>();
builder.Services.AddScoped<IValidator<CountryUpdateRequest>, CountryUpdateValidator>();
builder.Services.AddScoped<IValidator<CityInsertRequest>, CityInsertValidator>();
builder.Services.AddScoped<IValidator<CityUpdateRequest>, CityUpdateValidator>();
builder.Services.AddScoped<IValidator<VehicleBrandInsertRequest>, VehicleBrandInsertValidator>();
builder.Services.AddScoped<IValidator<VehicleBrandUpdateRequest>, VehicleBrandUpdateValidator>();
builder.Services.AddScoped<IValidator<FuelTypeInsertRequest>, FuelTypeInsertValidator>();
builder.Services.AddScoped<IValidator<FuelTypeUpdateRequest>, FuelTypeUpdateValidator>();
builder.Services.AddScoped<IValidator<ServiceCategoryInsertRequest>, ServiceCategoryInsertValidator>();
builder.Services.AddScoped<IValidator<ServiceCategoryUpdateRequest>, ServiceCategoryUpdateValidator>();
builder.Services.AddScoped<IValidator<TagInsertRequest>, TagInsertValidator>();
builder.Services.AddScoped<IValidator<TagUpdateRequest>, TagUpdateValidator>();
builder.Services.AddScoped<IValidator<WorkshopInsertRequest>, WorkshopInsertValidator>();
builder.Services.AddScoped<IValidator<WorkshopUpdateRequest>, WorkshopUpdateValidator>();
builder.Services.AddScoped<IValidator<VehicleInsertRequest>, VehicleInsertValidator>();
builder.Services.AddScoped<IValidator<VehicleUpdateRequest>, VehicleUpdateValidator>();
builder.Services.AddScoped<IValidator<AppointmentInsertRequest>, AppointmentInsertValidator>();
builder.Services.AddScoped<IValidator<AppointmentUpdateRequest>, AppointmentUpdateValidator>();
builder.Services.AddScoped<IValidator<RepairInsertRequest>, RepairInsertValidator>();
builder.Services.AddScoped<IValidator<RepairUpdateRequest>, RepairUpdateValidator>();
builder.Services.AddScoped<IValidator<RepairFinishRequest>, RepairFinishValidator>();
builder.Services.AddScoped<IValidator<RepairPartInsertRequest>, RepairPartInsertValidator>();
builder.Services.AddScoped<IValidator<PartInsertRequest>, PartInsertValidator>();
builder.Services.AddScoped<IValidator<PartUpdateRequest>, PartUpdateValidator>();
builder.Services.AddScoped<IValidator<ReplacementVehicleInsertRequest>, ReplacementVehicleInsertValidator>();
builder.Services.AddScoped<IValidator<ReplacementVehicleUpdateRequest>, ReplacementVehicleUpdateValidator>();
builder.Services.AddScoped<IValidator<ReplacementVehicleReservationRequest>, ReplacementVehicleReservationValidator>();
builder.Services.AddScoped<IValidator<ReviewInsertRequest>, ReviewInsertValidator>();
builder.Services.AddScoped<IValidator<ReviewUpdateRequest>, ReviewUpdateValidator>();

// RabbitMQ: the main service publishes messages and the Worker processes them in the background
builder.Services.AddSingleton(RabbitMqSettings.FromConfiguration(configuration));
builder.Services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();

// Authentication and authorization (JWT)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = configuration.GetRequiredValue("JWT_ISSUER"),
        ValidAudience = configuration.GetRequiredValue("JWT_AUDIENCE"),
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetRequiredValue("JWT_SECRET_KEY"))),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();

// Swagger documentation (Scalar renders the same document)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ChangeOil API",
        Description = "API of the platform for booking car repair shop appointments, tracking repairs and replacement vehicles."
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Name = "JWT Authentication",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    options.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

// PDF reports (QuestPDF): free Community license for individuals and small organisations.
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var app = builder.Build();

await ApplyMigrationsAsync(app);

app.UseSwagger();
app.UseSwaggerUI();
app.MapScalarApiReference(options => options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json"));

// No HTTPS redirection: the API is used over HTTP during development and submission.

// The applications send the selected language in the Accept-Language header (English is the default).
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures("en", LocalizedText.Bosnian)
    .AddSupportedUICultures("en", LocalizedText.Bosnian));

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Applies migrations (and generates the demo data on the first start) on startup. SQL Server in Docker needs a few seconds to become available,
// so the attempt is retried before giving up.
static async Task ApplyMigrationsAsync(WebApplication app)
{
    const int maxAttempts = 10;

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ChangeOilDbContext>();

    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await dbContext.Database.MigrateAsync();
            await DemoDataSeeder.SeedAsync(dbContext);
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning(ex, "The database is not available yet (attempt {Attempt}/{MaxAttempts}). Retrying in 5 seconds.", attempt, maxAttempts);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }
}
