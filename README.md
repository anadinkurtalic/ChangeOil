# ChangeOil

ChangeOil is a platform for booking appointments at car repair shops. Clients find the nearest service, read reviews, book an appointment and follow the repair status in real time. A special feature is replacement vehicle management: if a repair takes longer than 3 days, the client is offered a replacement vehicle from the service's fleet.

Seminar project for the course Software Development II (RS2), Faculty of Information Technologies Mostar.
Student: Anadin Kurtalić, IB230362.

## Architecture

| Part | Technology | Folder |
|---|---|---|
| Main service (REST API) | .NET 10 Web API, EF Core (Code First), SQL Server, JWT | `ChangeOil/ChangeOil.WebAPI` |
| Background service (Worker) | .NET Worker, RabbitMQ consumer, SMTP | `ChangeOil/ChangeOil.Worker` |
| Desktop (administration) | Flutter, Windows | `ChangeOil/UI/changeoil_desktop` |
| Mobile app (client) | Flutter, Android | `ChangeOil/UI/changeoil_mobile` |

The main service publishes messages to RabbitMQ and the Worker processes them in the background (e.g. sending emails). All services (SQL Server, RabbitMQ, API and Worker) are defined in `docker-compose.yml` and share one Docker network.

## Prerequisites

- Docker Desktop
- .NET 10 SDK (only for running locally and for migrations)
- Flutter SDK (latest stable)

## Configuration

All configuration lives in one place: the `.env` file in the repository root. It is used by `docker-compose.yml`, the WebAPI and the Worker.
To send emails, fill in the SMTP account credentials (`SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_SENDER`).
Payments with PayPal use the PayPal sandbox (test money only); its credentials (`PAYPAL_CLIENT_ID`, `PAYPAL_SECRET`) are already in `.env`.

The database is named `230362` (student index number).

## Running the backend

### Everything in Docker

```bash
docker compose up --build
```

Starts SQL Server, RabbitMQ, the API and the Worker. The API applies migrations and seeds the database automatically.
On the first start with an empty database it also generates demo data around the current date (appointments of the last ten weeks
and the next two weeks, repairs, payments, reviews, replacement vehicle reservations), so the dashboard and the calendars always show recent data.

- Scalar documentation: http://localhost:5126/scalar
- Swagger: http://localhost:5126/swagger
- RabbitMQ management: http://localhost:15672 (credentials from `.env`)

### Locally (Visual Studio / VS Code)

```bash
docker compose up -d sqlserver rabbitmq
dotnet run --project ChangeOil/ChangeOil.WebAPI
dotnet run --project ChangeOil/ChangeOil.Worker
```

### Migrations

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> --project ChangeOil/ChangeOil.Services --startup-project ChangeOil/ChangeOil.WebAPI
```

## Running the applications

The backend must be running. The API address is passed only through `--dart-define=BASE_URL=...`.

```bash
# Desktop (Windows)
cd ChangeOil/UI/changeoil_desktop
flutter pub get
flutter run -d windows --dart-define=BASE_URL=http://localhost:5126/

# Mobile (Android emulator)
cd ChangeOil/UI/changeoil_mobile
flutter pub get
flutter run --dart-define=BASE_URL=http://10.0.2.2:5126/
```

## Credentials

The password of every account is `test`.

| Application | Username | Role | Purpose |
|---|---|---|---|
| Desktop | `admin` | Admin | Platform administrator: workshops and their employee accounts, reference data (countries, cities, vehicle brands, fuel types, service categories, tags) |
| Desktop | `workshop` | Workshop | Employee of the workshop "Neretva Auto Service": appointments, repairs, replacement vehicles, clients, reviews |
| Mobile | `mobile` | Client | Vehicle owner (Amar Delić) with repairs in several workshops, an unpaid finished repair, a repair in progress with a replacement vehicle and an upcoming appointment |

Additional workshop accounts (role Workshop, password `test`), one per seeded workshop:
`bijelibrijeg`, `zalik`, `rodoc`, `premiummotors`, `capljina`, `sarajevocity`, `zavidovici`.

Additional client accounts (role Client, password `test`):
`amra`, `kenan`, `ajla`, `tarik`, `dzenana`, `mirza`, `nikola`, `jelena`, `milos`, `dragana`, `josip`, `ivana`, `marija`, `ante`, `nejra`, `damir`.

### PayPal sandbox (test buyer)

To pay a finished repair with PayPal, sign in on the PayPal page with this sandbox account. It only holds test money.

| Email | Password |
|---|---|
| `sb-ezrzk54811457@personal.example.com` | `8Xc2$kwR` |
