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

        // Texts that people type into the applications (problems, comments, notes) are in Bosnian, like real data.
        private static readonly Dictionary<int, ServiceProfile> Profiles = new()
        {
            [1] = new(new[] { "Redovna zamjena ulja i filtera ulja.", "Zamjena ulja; upalila se lampica servisa." },
                25, 40, 1, 1, new[] { ("Filter ulja", 1), ("Motorno ulje 5W-30 (1 l)", 4) }),
            [2] = new(new[] { "Mali servis: ulje, filter ulja i filter zraka.", "Mali servis prije dužeg puta." },
                50, 80, 1, 1, new[] { ("Filter ulja", 1), ("Motorno ulje 5W-30 (1 l)", 4), ("Filter zraka", 1) }),
            [3] = new(new[] { "Veliki servis sa zamjenom seta zupčastog kaiša.", "Veliki servis na 120.000 km." },
                180, 260, 1, 2, new[] { ("Filter ulja", 1), ("Motorno ulje 5W-30 (1 l)", 5), ("Filter zraka", 1), ("Set zupčastog kaiša", 1) }),
            [4] = new(new[] { "Kočnice škripe; prednji diskovi i pločice su istrošeni.", "Auto vuče u stranu pri kočenju." },
                60, 100, 1, 3, new[] { ("Prednji kočioni disk", 2), ("Prednje kočione pločice (set)", 1), ("Kočiona tečnost DOT 4 (1 l)", 1) }),
            [5] = new(new[] { "Zamjena na zimske gume i balansiranje.", "Guma gubi zrak; krpljenje i balansiranje." },
                30, 50, 1, 1, Array.Empty<(string, int)>()),
            [6] = new(new[] { "Upalila se lampica motora; kompjuterska dijagnostika.", "Auto teško pali na hladno." },
                30, 60, 1, 1, Array.Empty<(string, int)>()),
            [7] = new(new[] { "Klima ne hladi; punjenje plina i provjera curenja." },
                60, 90, 1, 2, Array.Empty<(string, int)>()),
            [8] = new(new[] { "Lupka prednji ovjes; amortizeri i štangice stabilizatora.", "Istrošeni silen-blokovi na ramenima." },
                120, 250, 4, 5, Array.Empty<(string, int)>()),
            [9] = new(new[] { "Akumulator se prazni preko noći; traženje kvara na elektrici.", "Trepere farovi i instrument tabla." },
                80, 200, 2, 4, Array.Empty<(string, int)>()),
            [10] = new(new[] { "Popravka udubljenja i ogrebotina na zadnjim vratima nakon parkiranja.", "Zamjena i farbanje prednjeg branika." },
                300, 900, 4, 7, Array.Empty<(string, int)>()),
            [11] = new(new[] { "Ugradnja prstenova za centriranje felgi.", "Zamjena seta za reparaciju letve volana.", "Zamjena sijalica na farovima." },
                20, 180, 1, 2, Array.Empty<(string, int)>())
        };

        /// <summary>Clients with an account (password "test"); three of them registered this month.</summary>
        private static readonly (string FirstName, string LastName, string Username)[] DemoClients =
        {
            ("Amra", "Softić", "amra"), ("Kenan", "Zukić", "kenan"), ("Ajla", "Omerović", "ajla"), ("Tarik", "Hodžić", "tarik"),
            ("Dženana", "Ramić", "dzenana"), ("Mirza", "Husić", "mirza"), ("Nikola", "Petrović", "nikola"), ("Jelena", "Savić", "jelena"),
            ("Miloš", "Jovanović", "milos"), ("Dragana", "Simić", "dragana"), ("Josip", "Barbarić", "josip"), ("Ivana", "Jurić", "ivana"),
            ("Marija", "Vidović", "marija"), ("Ante", "Zovko", "ante"), ("Nejra", "Bašić", "nejra"), ("Damir", "Čolić", "damir")
        };

        private static readonly HashSet<string> NewThisMonth = new() { "amra", "nikola", "josip" };

        /// <summary>Clients without an account, whose appointments the workshops enter when they call or come in person.</summary>
        private static readonly string[] WalkInNames =
        {
            "Mirsad Hodžić", "Zehra Kurtović", "Esad Mujić", "Senada Hasanović", "Edin Smajić", "Aida Begović", "Fikret Delalić",
            "Dragan Ilić", "Milica Stanić", "Zoran Kovačević", "Snežana Đurić", "Goran Pavlović",
            "Ivo Perić", "Kata Rajić", "Stjepan Matić", "Mirjana Bošković"
        };

        /// <summary>Notes some clients add when they book.</summary>
        private static readonly string[] BookingNotes =
        {
            "Auto ostavljam ujutro, a preuzimam poslije posla.",
            "Molim vas da me nazovete prije zamjene dijelova.",
            "Čuje se lupkanje s prednje strane.",
            "Ako je moguće, provjerite i pritisak u gumama.",
            "Treba mi račun na firmu."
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
            [5] = new[] { "Brzo i ljubazno, auto je bio gotov na vrijeme.", "Odličan posao i korektna cijena.", "Vrlo profesionalni, preporučujem." },
            [4] = new[] { "Dobar posao, ali je trajalo malo duže nego što je dogovoreno.", "Ljubazno osoblje, cijena je malo visoka." },
            [3] = new[] { "Popravka je u redu, ali niko nije javio kad je auto bio gotov." },
            [2] = new[] { "Trajalo je dva dana duže nego što su obećali." },
            [1] = new[] { "Kvar se vratio nakon sedmicu dana." }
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

            /// <summary>A vehicle comes again only after this many days, so nobody books a service twice in a row.</summary>
            private const int DaysBetweenVisits = 25;

            private readonly ChangeOilDbContext _db;
            private readonly Random _random = new(230362);
            private readonly DateTime _now;
            private readonly DateTime _today;

            private readonly HashSet<(int WorkshopId, DateTime StartsAt)> _bookedSlots = new();
            private readonly HashSet<string> _plates = new();
            private readonly List<ReplacementVehicleReservation> _reservations = new();
            private readonly Dictionary<Vehicle, List<DateTime>> _visits = new();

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
                    var createdAt = _today.AddDays(NewThisMonth.Contains(username) ? -_random.Next(3, 20) : -_random.Next(75, 120)).ToUniversalTime();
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
            /// a replacement vehicle and an upcoming appointment.
            /// </summary>
            private void AddMobileClientHistory()
            {
                var (mobile, vehicles) = _clients[0];
                var golf = vehicles[0];
                var octavia = vehicles[1];

                // Visits of each car are weeks apart, like real ones.
                AddVisit(MainWorkshopId, mobile, octavia, null, 1, At(-60, 9), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 5 });
                AddVisit(MainWorkshopId, mobile, golf, null, 4, At(-50, 8), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.PayPal, Rating = 4 });
                AddVisit(2, mobile, octavia, null, 5, At(-35, 8, 30), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 3 });
                AddVisit(5, mobile, golf, null, 3, At(-25, 10), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, Paid = PaymentMethod.Cash, Rating = 5 });

                // In the workshop now, waiting for parts; the client drives the Fabia meanwhile.
                AddVisit(MainWorkshopId, mobile, golf, null, 8, At(-2, 8), true,
                    new Outcome { RepairStatus = RepairStatus.WaitingForParts, ReplacementVehicle = _fleets[MainWorkshopId][0] });

                // Finished yesterday, waiting for the client to pay (payment screen).
                AddVisit(MainWorkshopId, mobile, octavia, null, 6, At(-1, 9), true,
                    new Outcome { RepairStatus = RepairStatus.Finished, NotPaid = true });

                AddVisit(3, mobile, octavia, null, 7, At(12, 11), true,
                    new Outcome { AppointmentStatus = AppointmentStatus.Pending, Note = "Klima slabo hladi, molim vas provjerite i filter kabine." });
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

                            var (client, vehicle) = PickRegisteredVehicle(startsAt);
                            if (client != null && _random.NextDouble() < 0.6)
                            {
                                AddVisit(workshop.Id, client, vehicle, null, serviceId, startsAt, _random.NextDouble() < 0.75, new Outcome
                                {
                                    Note = _random.NextDouble() < 0.3 ? BookingNotes[_random.Next(BookingNotes.Length)] : null
                                });
                                continue;
                            }

                            var (brandId, model) = Models[_random.Next(Models.Length)];
                            var walkIn = new WalkIn(
                                WalkInNames[_random.Next(WalkInNames.Length)],
                                $"+387 6{_random.Next(1, 4)} {_random.Next(100, 999)} {_random.Next(100, 999)}",
                                $"{BrandName(brandId)} {model}",
                                NewPlate());
                            AddVisit(workshop.Id, null, null, walkIn, serviceId, startsAt, false, new Outcome());
                        }
                    }
                }
            }

            /// <summary>
            /// A vehicle of a demo client that has no other visit within <see cref="DaysBetweenVisits"/> days
            /// (the test client's history is fixed above); nothing when none is found after a few tries.
            /// </summary>
            private (User? Client, Vehicle? Vehicle) PickRegisteredVehicle(DateTime startsAt)
            {
                for (var attempt = 0; attempt < 8; attempt++)
                {
                    var (client, vehicles) = _clients[_random.Next(1, _clients.Count)];
                    var vehicle = vehicles[_random.Next(vehicles.Count)];
                    var visits = _visits.GetValueOrDefault(vehicle);
                    if (visits == null || visits.All(v => Math.Abs((v - startsAt).TotalDays) >= DaysBetweenVisits))
                    {
                        return (client, vehicle);
                    }
                }
                return (null, null);
            }

            private record WalkIn(string Name, string Phone, string Vehicle, string LicensePlate);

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

            private void AddVisit(int workshopId, User? client, Vehicle? vehicle, WalkIn? walkIn,
                int serviceId, DateTime startsAt, bool bookedByClient, Outcome outcome)
            {
                _bookedSlots.Add((workshopId, startsAt));
                if (vehicle != null)
                {
                    if (!_visits.TryGetValue(vehicle, out var visits))
                    {
                        _visits[vehicle] = visits = new List<DateTime>();
                    }
                    visits.Add(startsAt);
                }

                var clientName = client != null ? $"{client.FirstName} {client.LastName}" : walkIn!.Name;
                var vehicleName = vehicle != null ? $"{BrandName(vehicle.VehicleBrandId)} {vehicle.Model}" : walkIn!.Vehicle;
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
                    // "Other" always comes with a description of the work, as the booking rules require.
                    Note = outcome.Note ?? (serviceId == ServiceCategory.OtherId
                        ? Profiles[serviceId].Problems[_random.Next(Profiles[serviceId].Problems.Length)]
                        : null),
                    WalkInCustomerName = walkIn?.Name,
                    WalkInCustomerPhone = walkIn?.Phone,
                    WalkInVehicleDescription = walkIn?.Vehicle,
                    WalkInLicensePlate = walkIn?.LicensePlate,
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

                var reservation = AddReplacementVehicle(repair, startedAt, estimatedMax, outcome.ReplacementVehicle);

                if (status != RepairStatus.Finished)
                {
                    return;
                }

                if (finishedAt > _now)
                {
                    finishedAt = _now.AddHours(-2);
                }
                repair.FinishedAt = finishedAt;

                // The client brought the replacement vehicle back when picking up their own car.
                if (reservation != null && DateOnly.FromDateTime(finishedAt) < reservation.DateTo)
                {
                    reservation.ReturnedOn = DateOnly.FromDateTime(finishedAt);
                }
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
            private ReplacementVehicleReservation? AddReplacementVehicle(Repair repair, DateTime startedAt, int estimatedMax, ReplacementVehicle? fixedVehicle)
            {
                if (fixedVehicle == null && (estimatedMax <= 3 || _random.NextDouble() > 0.6))
                {
                    return null;
                }

                var from = DateOnly.FromDateTime(startedAt);
                var to = from.AddDays(estimatedMax);
                var candidates = fixedVehicle != null
                    ? new List<ReplacementVehicle> { fixedVehicle }
                    : _fleets.GetValueOrDefault(repair.Appointment.WorkshopId) ?? new List<ReplacementVehicle>();

                var vehicle = candidates.FirstOrDefault(v => !_reservations.Any(r =>
                    r.ReplacementVehicle == v && r.DateFrom <= to && r.LastDay >= from));
                if (vehicle == null)
                {
                    return null;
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
                return reservation;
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
