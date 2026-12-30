using ChangeOil.Model.Access;
using ChangeOil.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services.Database
{
    /// <summary>
    /// Demo data that depends on today's date: more clients and their vehicles, appointments of the last ten weeks and the
    /// next two weeks, repairs with used parts, payments, reviews, replacement vehicle reservations and activities.
    /// It is generated once, on the first start with an empty database, around the current date, so the dashboard,
    /// the booking calendar and the reports always have recent data. The random generator has a fixed seed,
    /// so the data look the same every time they are generated.
    /// </summary>
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(ChangeOilDbContext dbContext)
        {
            if (await dbContext.Appointments.AnyAsync())
            {
                return;
            }

            await new Generator(dbContext, DateTime.Now).RunAsync();
        }

        /// <summary>What a repair of a service usually looks like.</summary>
        private record ServiceProfile(string[] Problems, int LabourMin, int LabourMax, int DaysMin, int DaysMax, (string Part, int Quantity)[] Parts);

        private static readonly Dictionary<int, ServiceProfile> Profiles = new()
        {
            [1] = new(new[] { "Regular oil change with a new oil filter.", "Oil change; the service light is on." },
                25, 40, 1, 1, new[] { ("Oil filter", 1), ("Engine oil 5W-30 (1 l)", 4) }),
            [2] = new(new[] { "Minor service: oil, oil filter and air filter.", "Minor service before a long trip." },
                50, 80, 1, 1, new[] { ("Oil filter", 1), ("Engine oil 5W-30 (1 l)", 4), ("Air filter", 1) }),
            [3] = new(new[] { "Major service with the timing belt kit.", "Major service at 120,000 km." },
                180, 260, 1, 2, new[] { ("Oil filter", 1), ("Engine oil 5W-30 (1 l)", 5), ("Air filter", 1), ("Timing belt kit", 1) }),
            [4] = new(new[] { "The brakes squeak; the front discs and pads are worn.", "The car pulls to one side when braking." },
                60, 100, 1, 3, new[] { ("Front brake disc", 2), ("Front brake pads (set)", 1), ("Brake fluid DOT 4 (1 l)", 1) }),
            [5] = new(new[] { "Change to winter tyres and balancing.", "A tyre loses air; repair and balancing." },
                30, 50, 1, 1, Array.Empty<(string, int)>()),
            [6] = new(new[] { "The engine light is on; computer diagnostics.", "Does not start when cold." },
                30, 60, 1, 1, Array.Empty<(string, int)>()),
            [7] = new(new[] { "The air conditioning does not cool; gas refill and leak test." },
                60, 90, 1, 2, Array.Empty<(string, int)>()),
            [8] = new(new[] { "Knocking from the front suspension; shock absorbers and links.", "Worn control arm bushings." },
                120, 250, 4, 5, Array.Empty<(string, int)>()),
            [9] = new(new[] { "The battery drains overnight; search for the electrical fault.", "The headlights and the dashboard flicker." },
                80, 200, 2, 4, Array.Empty<(string, int)>()),
            [10] = new(new[] { "Dent and scratch repair on the rear door after a parking accident.", "Front bumper replacement and painting." },
                300, 900, 4, 7, Array.Empty<(string, int)>())
        };

        private static readonly (string FirstName, string LastName, string Username)[] DemoClients =
        {
            ("Amra", "Softić", "amra"), ("Kenan", "Zukić", "kenan"), ("Ajla", "Omerović", "ajla"), ("Tarik", "Hodžić", "tarik"),
            ("Dženana", "Ramić", "dzenana"), ("Mirza", "Husić", "mirza"), ("Nejra", "Bašić", "nejra"), ("Damir", "Čolić", "damir")
        };

        private static readonly (string Name, string Phone, string Vehicle)[] WalkInClients =
        {
            ("Mirsad Hodžić", "+387 61 222 333", "Opel Astra, A11-B-111"),
            ("Zehra Kurtović", "+387 62 444 555", "Fiat Punto, M21-E-222"),
            ("Ivo Perić", "+387 63 666 777", "Peugeot 308, K31-T-333"),
            ("Esad Mujić", "+387 61 888 999", "Renault Megane, J41-O-444")
        };

        private static readonly (int BrandId, string Model)[] Models =
        {
            (1, "Golf 7"), (1, "Passat"), (1, "Polo"), (1, "Tiguan"), (2, "Octavia"), (2, "Fabia"), (2, "Superb"), (3, "A4"), (3, "A3"),
            (4, "320d"), (4, "X3"), (5, "C 220"), (6, "Astra"), (6, "Corsa"), (7, "Clio"), (7, "Megane"), (8, "308"), (9, "C3"),
            (10, "Focus"), (11, "Corolla"), (11, "Yaris"), (12, "i30"), (12, "Tucson"), (13, "Ceed"), (13, "Sportage"), (14, "Punto"),
            (15, "Leon"), (16, "Sandero"), (16, "Duster")
        };

        private static readonly Dictionary<int, string[]> ReviewComments = new()
        {
            [5] = new[] { "Fast and friendly, the car was ready on time.", "Excellent work and a fair price.", "Very professional, I recommend them." },
            [4] = new[] { "Good work, but I waited a bit longer than agreed.", "Friendly staff, the price was a little high." },
            [3] = new[] { "The repair was fine, but nobody called me when the car was ready." },
            [2] = new[] { "It took two days longer than promised." },
            [1] = new[] { "The problem came back after a week." }
        };

        /// <summary>Average number of stars clients give each workshop, so the workshops differ in the search and the recommender.</summary>
        private static readonly Dictionary<int, double> WorkshopQuality = new()
        {
            [1] = 4.6, [2] = 4.2, [3] = 4.8, [4] = 3.6, [5] = 4.7, [6] = 4.0, [7] = 4.3, [8] = 3.9
        };

        private sealed class Generator
        {
            private const int MobileClientId = 2;
            private const int MainWorkshopId = 1;

            private readonly ChangeOilDbContext _db;
            private readonly Random _random = new(230362);
            private readonly DateTime _now;
            private readonly DateTime _today;

            private readonly HashSet<(int WorkshopId, DateTime StartsAt)> _bookedSlots = new();
            private readonly HashSet<string> _plates = new();
            private readonly List<ReplacementVehicleReservation> _reservations = new();

            // Activities need the ids of the repairs, so they are created after the first save.
            private readonly List<Func<Activity>> _activities = new();

            private List<Workshop> _workshops = new();
            private Dictionary<int, List<int>> _services = new();
            private Dictionary<int, List<Part>> _parts = new();
            private Dictionary<int, List<ReplacementVehicle>> _fleets = new();
            private Dictionary<int, string> _brands = new();
            private List<(User Client, List<Vehicle> Vehicles)> _clients = new();

            public Generator(ChangeOilDbContext db, DateTime now)
            {
                _db = db;
                _now = now;
                _today = now.Date;
            }

            public async Task RunAsync()
            {
                await LoadReferenceDataAsync();
                await AddDemoClientsAsync();
                AddMobileClientHistory();
                AddRandomAppointments();

                await _db.SaveChangesAsync();

                _db.Activities.AddRange(_activities.Select(create => create()));
                await _db.SaveChangesAsync();
            }

            private async Task LoadReferenceDataAsync()
            {
                _workshops = await _db.Workshops.Where(w => w.IsActive).OrderBy(w => w.Id).ToListAsync();
                _services = (await _db.WorkshopServiceCategories.ToListAsync())
                    .GroupBy(ws => ws.WorkshopId)
                    .ToDictionary(g => g.Key, g => g.Select(ws => ws.ServiceCategoryId).ToList());
                _parts = (await _db.Parts.ToListAsync()).GroupBy(p => p.WorkshopId).ToDictionary(g => g.Key, g => g.ToList());
                _fleets = (await _db.ReplacementVehicles.ToListAsync()).GroupBy(v => v.WorkshopId).ToDictionary(g => g.Key, g => g.ToList());
                _brands = await _db.VehicleBrands.ToDictionaryAsync(b => b.Id, b => b.Name);
                foreach (var plate in await _db.Vehicles.Select(v => v.LicensePlate).ToListAsync())
                {
                    _plates.Add(plate);
                }
            }

            /// <summary>More clients (password "test", like the test accounts), three of them new this month.</summary>
            private async Task AddDemoClientsAsync()
            {
                var password = await _db.Users.Where(u => u.Id == MobileClientId)
                    .Select(u => new { u.PasswordHash, u.PasswordSalt }).FirstAsync();
                var clientRoleId = await _db.Roles.Where(r => r.Name == RoleNames.Client).Select(r => r.Id).FirstAsync();

                var mobile = await _db.Users.FirstAsync(u => u.Id == MobileClientId);
                var mobileVehicles = await _db.Vehicles.Where(v => v.OwnerId == MobileClientId).OrderBy(v => v.Id).ToListAsync();
                _clients.Add((mobile, mobileVehicles));

                for (var i = 0; i < DemoClients.Length; i++)
                {
                    var (firstName, lastName, username) = DemoClients[i];
                    var createdAt = _today.AddDays(i < 3 ? -_random.Next(3, 20) : -_random.Next(75, 120)).ToUniversalTime();
                    var client = new User
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        Username = username,
                        Email = $"{username}@example.com",
                        PhoneNumber = $"+387 6{_random.Next(1, 4)} {_random.Next(100, 999)} {_random.Next(100, 999)}",
                        PasswordHash = password.PasswordHash,
                        PasswordSalt = password.PasswordSalt,
                        IsActive = true,
                        CreatedAt = createdAt
                    };
                    client.UserRoles.Add(new UserRole { RoleId = clientRoleId, DateAssigned = createdAt });
                    _db.Users.Add(client);

                    var vehicles = new List<Vehicle>();
                    for (var v = 0; v < _random.Next(1, 3); v++)
                    {
                        var (brandId, model) = Models[_random.Next(Models.Length)];
                        var vehicle = new Vehicle
                        {
                            Owner = client,
                            VehicleBrandId = brandId,
                            Model = model,
                            LicensePlate = NewPlate(),
                            FuelTypeId = _random.Next(1, 3),
                            Year = _random.Next(2008, _today.Year),
                            CreatedAt = createdAt
                        };
                        _db.Vehicles.Add(vehicle);
                        vehicles.Add(vehicle);
                    }
                    _clients.Add((client, vehicles));
                }
            }

            /// <summary>
            /// The history of the test client "mobile", so every screen of the mobile app has something to show:
            /// reviewed repairs in several workshops, a finished repair that is not paid yet, a repair in progress with
            /// a replacement vehicle and two upcoming appointments.
            /// </summary>
            private void AddMobileClientHistory()
            {
                var (mobile, vehicles) = _clients[0];
                var golf = vehicles[0];
                var octavia = vehicles[1];

                AddVisit(MainWorkshopId, mobile, octavia, null, 1, At(-60, 9), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 5 });
                AddVisit(MainWorkshopId, mobile, golf, null, 4, At(-40, 8), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.PayPal, Rating = 4 });
                AddVisit(5, mobile, golf, null, 3, At(-25, 10), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 5 });
                AddVisit(2, mobile, octavia, null, 5, At(-15, 8, 30), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 3 });

                // Finished yesterday, waiting for the client to pay (payment screen).
                AddVisit(MainWorkshopId, mobile, octavia, null, 6, At(-1, 9), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, NotPaid = true });

                // In the workshop now, waiting for parts; the client drives the Fabia meanwhile.
                AddVisit(MainWorkshopId, mobile, golf, null, 8, At(-2, 8), true,
                    new Outcome { RepairStatus = RepairStatus.WaitingForParts, ReplacementVehicle = _fleets[MainWorkshopId][0] });

                AddVisit(MainWorkshopId, mobile, octavia, null, 2, At(3, 10), true,
                    new Outcome { AppointmentStatus = AppointmentStatus.Pending, Note = "Please check the tyre pressure as well." });
                AddVisit(3, mobile, octavia, null, 7, At(6, 11), true,
                    new Outcome { AppointmentStatus = AppointmentStatus.Approved });
            }

            /// <summary>Appointments of all workshops from ten weeks ago to two weeks ahead; the main workshop is the busiest.</summary>
            private void AddRandomAppointments()
            {
                for (var day = _today.AddDays(-70); day <= _today.AddDays(14); day = day.AddDays(1))
                {
                    if (day.DayOfWeek == DayOfWeek.Sunday)
                    {
                        continue;
                    }

                    foreach (var workshop in _workshops)
                    {
                        var count = workshop.Id == MainWorkshopId ? _random.Next(1, 4) : _random.Next(0, 3);
                        var freeSlots = SlotsOf(workshop, day).Where(s => !_bookedSlots.Contains((workshop.Id, s))).ToList();

                        for (var i = 0; i < count && freeSlots.Count > 0; i++)
                        {
                            var startsAt = freeSlots[_random.Next(freeSlots.Count)];
                            freeSlots.Remove(startsAt);

                            var services = _services[workshop.Id];
                            var serviceId = services[_random.Next(services.Count)];

                            if (workshop.Id == MainWorkshopId && _random.NextDouble() < 0.15)
                            {
                                var walkIn = WalkInClients[_random.Next(WalkInClients.Length)];
                                AddVisit(workshop.Id, null, null, walkIn, serviceId, startsAt, false, new Outcome());
                                continue;
                            }

                            // Demo clients only; the test client's history is fixed above.
                            var (client, vehicles) = _clients[_random.Next(1, _clients.Count)];
                            var vehicle = vehicles[_random.Next(vehicles.Count)];
                            AddVisit(workshop.Id, client, vehicle, null, serviceId, startsAt, _random.NextDouble() < 0.75, new Outcome());
                        }
                    }
                }
            }

            /// <summary>Fixed parts of a visit; whatever is left empty is chosen at random.</summary>
            private sealed class Outcome
            {
                public AppointmentStatus? AppointmentStatus { get; init; }
                public RepairStatus? RepairStatus { get; init; }
                public PaymentMethod? Paid { get; init; }
                public bool NotPaid { get; init; }
                public int? Rating { get; init; }
                public ReplacementVehicle? ReplacementVehicle { get; init; }
                public string? Note { get; init; }
            }

            private void AddVisit(int workshopId, User? client, Vehicle? vehicle, (string Name, string Phone, string Vehicle)? walkIn,
                int serviceId, DateTime startsAt, bool bookedByClient, Outcome outcome)
            {
                _bookedSlots.Add((workshopId, startsAt));

                var clientName = client != null ? $"{client.FirstName} {client.LastName}" : walkIn!.Value.Name;
                var vehicleName = vehicle != null ? $"{BrandName(vehicle.VehicleBrandId)} {vehicle.Model}" : walkIn!.Value.Vehicle;
                var createdAt = startsAt.AddDays(-_random.Next(1, 8)).AddHours(-_random.Next(0, 10));
                if (createdAt > _now)
                {
                    createdAt = _now.AddHours(-1);
                }

                var appointment = new Appointment
                {
                    WorkshopId = workshopId,
                    Client = client,
                    Vehicle = vehicle,
                    ServiceCategoryId = serviceId,
                    StartsAt = startsAt,
                    Note = outcome.Note,
                    WalkInCustomerName = walkIn?.Name,
                    WalkInCustomerPhone = walkIn?.Phone,
                    WalkInVehicleDescription = walkIn?.Vehicle,
                    CreatedAt = createdAt.ToUniversalTime()
                };
                _db.Appointments.Add(appointment);

                if (bookedByClient)
                {
                    _activities.Add(() => new Activity
                    {
                        WorkshopId = workshopId,
                        Type = ActivityType.AppointmentBooked,
                        ClientName = clientName,
                        VehicleName = vehicleName,
                        AppointmentStartsAt = startsAt,
                        CreatedAt = createdAt.ToUniversalTime()
                    });
                }

                var cancelled = outcome.AppointmentStatus == AppointmentStatus.Cancelled
                    || (outcome.AppointmentStatus == null && outcome.RepairStatus == null && bookedByClient && _random.NextDouble() < 0.08);
                if (cancelled)
                {
                    appointment.Status = AppointmentStatus.Cancelled;
                    // Cancelled some hours before the appointment, but after the booking and not in the future.
                    var cancelledAt = Earlier(startsAt.AddHours(-_random.Next(2, 30)), _now.AddMinutes(-30));
                    if (cancelledAt < createdAt)
                    {
                        cancelledAt = createdAt.AddMinutes(30);
                    }
                    _activities.Add(() => new Activity
                    {
                        WorkshopId = workshopId,
                        Type = ActivityType.AppointmentCancelled,
                        ClientName = clientName,
                        AppointmentStartsAt = startsAt,
                        CreatedAt = cancelledAt.ToUniversalTime()
                    });
                    return;
                }

                if (startsAt > _now || outcome.AppointmentStatus != null)
                {
                    // An upcoming appointment: the workshop confirms its own entries and most bookings of the next days.
                    appointment.Status = outcome.AppointmentStatus
                        ?? (!bookedByClient || startsAt < _today.AddDays(3) || _random.NextDouble() < 0.4
                            ? AppointmentStatus.Approved
                            : AppointmentStatus.Pending);
                    return;
                }

                appointment.Status = AppointmentStatus.Completed;
                AddRepair(appointment, client, clientName, vehicleName, outcome);
            }

            private void AddRepair(Appointment appointment, User? client, string clientName, string vehicleName, Outcome outcome)
            {
                var profile = Profiles[appointment.ServiceCategoryId];
                var estimatedMin = _random.Next(profile.DaysMin, profile.DaysMax + 1);
                var estimatedMax = Math.Min(estimatedMin + 1, profile.DaysMax);
                var startedAt = appointment.StartsAt.AddMinutes(10);

                var days = _random.Next(estimatedMin, estimatedMax + 1);
                var finishedAt = days == 1
                    ? startedAt.AddHours(_random.Next(1, 6))
                    : startedAt.Date.AddDays(days - 1).AddHours(_random.Next(13, 17));

                var repair = new Repair
                {
                    Appointment = appointment,
                    ProblemDescription = profile.Problems[_random.Next(profile.Problems.Length)],
                    EstimatedDaysMin = estimatedMin,
                    EstimatedDaysMax = estimatedMax,
                    StartedAt = startedAt
                };
                _db.Repairs.Add(repair);

                var workshopParts = _parts.GetValueOrDefault(appointment.WorkshopId) ?? new List<Part>();
                foreach (var (partName, quantity) in profile.Parts)
                {
                    var part = workshopParts.FirstOrDefault(p => p.Name == partName);
                    if (part != null)
                    {
                        repair.Parts.Add(new RepairPart { Part = part, Quantity = quantity, UnitPrice = part.Price });
                    }
                }

                var status = outcome.RepairStatus
                    ?? (finishedAt <= _now
                        ? RepairStatus.Finished
                        : repair.Parts.Count > 0 && _random.NextDouble() < 0.35 ? RepairStatus.WaitingForParts : RepairStatus.InProgress);
                repair.Status = status;

                AddReplacementVehicle(repair, startedAt, estimatedMax, outcome.ReplacementVehicle);

                if (status != RepairStatus.Finished)
                {
                    return;
                }

                if (finishedAt > _now)
                {
                    finishedAt = _now.AddHours(-2);
                }
                repair.FinishedAt = finishedAt;
                repair.LabourPrice = _random.Next(profile.LabourMin / 5, profile.LabourMax / 5 + 1) * 5;
                var total = repair.LabourPrice.Value + repair.Parts.Sum(p => p.Quantity * p.UnitPrice);

                _activities.Add(() => new Activity
                {
                    WorkshopId = appointment.WorkshopId,
                    Type = ActivityType.RepairFinished,
                    RepairId = repair.Id,
                    VehicleName = vehicleName,
                    CreatedAt = finishedAt.ToUniversalTime()
                });

                PaymentMethod? paid = outcome.Paid;
                if (paid == null && !outcome.NotPaid && finishedAt < _now.AddHours(-3) && _random.NextDouble() >= 0.08)
                {
                    // Clients without an account always pay in cash at the workshop.
                    paid = client == null || _random.NextDouble() < 0.55 ? PaymentMethod.Cash : PaymentMethod.PayPal;
                }
                if (paid != null)
                {
                    var paidAt = Earlier(finishedAt.AddMinutes(_random.Next(10, 120)), _now);
                    _db.Payments.Add(new Payment
                    {
                        Repair = repair,
                        Amount = total,
                        Method = paid.Value,
                        PayPalOrderId = paid == PaymentMethod.PayPal ? $"DEMO{_random.Next(10000000, 99999999)}" : null,
                        PaidAt = paidAt
                    });
                    _activities.Add(() => new Activity
                    {
                        WorkshopId = appointment.WorkshopId,
                        Type = ActivityType.PaymentReceived,
                        RepairId = repair.Id,
                        Amount = total,
                        PaymentMethod = paid,
                        CreatedAt = paidAt.ToUniversalTime()
                    });
                }

                var rating = outcome.Rating ?? (client != null && finishedAt < _now.AddDays(-1) && _random.NextDouble() < 0.55
                    ? RandomRating(appointment.WorkshopId)
                    : (int?)null);
                if (client != null && rating != null)
                {
                    var reviewedAt = Earlier(finishedAt.AddHours(_random.Next(2, 30)), _now);
                    var comments = ReviewComments[rating.Value];
                    var authorName = $"{client.FirstName} {client.LastName[..1]}.";
                    _db.Reviews.Add(new Review
                    {
                        Repair = repair,
                        WorkshopId = appointment.WorkshopId,
                        Client = client,
                        Rating = rating.Value,
                        Comment = _random.NextDouble() < 0.85 ? comments[_random.Next(comments.Length)] : null,
                        CreatedAt = reviewedAt.ToUniversalTime()
                    });
                    _activities.Add(() => new Activity
                    {
                        WorkshopId = appointment.WorkshopId,
                        Type = ActivityType.ReviewAdded,
                        ClientName = authorName,
                        Rating = rating,
                        CreatedAt = reviewedAt.ToUniversalTime()
                    });
                }
            }

            /// <summary>Longer repairs often get a replacement vehicle that is free for the whole estimated time.</summary>
            private void AddReplacementVehicle(Repair repair, DateTime startedAt, int estimatedMax, ReplacementVehicle? fixedVehicle)
            {
                if (fixedVehicle == null && (estimatedMax <= 3 || _random.NextDouble() > 0.6))
                {
                    return;
                }

                var from = DateOnly.FromDateTime(startedAt);
                var to = from.AddDays(estimatedMax);
                var candidates = fixedVehicle != null
                    ? new List<ReplacementVehicle> { fixedVehicle }
                    : _fleets.GetValueOrDefault(repair.Appointment.WorkshopId) ?? new List<ReplacementVehicle>();

                var vehicle = candidates.FirstOrDefault(v => !_reservations.Any(r =>
                    r.ReplacementVehicle == v && r.DateFrom <= to && r.DateTo >= from));
                if (vehicle == null)
                {
                    return;
                }

                var reservation = new ReplacementVehicleReservation
                {
                    ReplacementVehicle = vehicle,
                    Repair = repair,
                    DateFrom = from,
                    DateTo = to,
                    CreatedAt = startedAt.ToUniversalTime()
                };
                _reservations.Add(reservation);
                _db.ReplacementVehicleReservations.Add(reservation);
            }

            private int RandomRating(int workshopId)
            {
                var value = WorkshopQuality.GetValueOrDefault(workshopId, 4.0) + (_random.NextDouble() - 0.5) * 2.2;
                return Math.Clamp((int)Math.Round(value), 1, 5);
            }

            /// <summary>One-hour slots of a working day, like the booking calendar of the API.</summary>
            private static IEnumerable<DateTime> SlotsOf(Workshop workshop, DateTime day)
            {
                for (var time = workshop.OpensAt.ToTimeSpan(); time + TimeSpan.FromHours(1) <= workshop.ClosesAt.ToTimeSpan(); time += TimeSpan.FromHours(1))
                {
                    yield return day + time;
                }
            }

            /// <summary>A day relative to today, moved off Sunday (workshops do not work on Sundays).</summary>
            private DateTime At(int days, int hour, int minute = 0)
            {
                var day = _today.AddDays(days);
                if (day.DayOfWeek == DayOfWeek.Sunday)
                {
                    day = day.AddDays(days < 0 ? -1 : 1);
                }
                return day.AddHours(hour).AddMinutes(minute);
            }

            private static DateTime Earlier(DateTime a, DateTime b) => a < b ? a : b;

            private string BrandName(int brandId) => _brands[brandId];

            private string NewPlate()
            {
                const string letters = "AEJKMOT";
                string plate;
                do
                {
                    plate = $"{letters[_random.Next(letters.Length)]}{_random.Next(10, 100)}-{letters[_random.Next(letters.Length)]}-{_random.Next(100, 1000)}";
                }
                while (!_plates.Add(plate));
                return plate;
            }
        }
    }
}
