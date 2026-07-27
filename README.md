# CinemaBookingSystem

A small ASP.NET (.NET 10) solution composed of two microservices:

- `CinemaService` — manages movie shows, seats, and individual seat reservations.
- `BookingService` — manages customer bookings and coordinates seat reservations with `CinemaService`.

## Main Projects

- `CinemaService/` (API, SQLite database `cinema.db`, data seeding through `DbInitializer`)
- `BookingService/` (API, SQLite database `booking.db`, HTTP client communicating with `CinemaService`)

## Prerequisites

- .NET 10 SDK
- Visual Studio (or the `dotnet` CLI)
- (Optional) Entity Framework Core CLI for migrations:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Configuration

Connection strings and service URLs are defined in:

- `BookingService/appsettings.json`
  - `ConnectionStrings: BookingDatabase`
  - `Services:CinemaService`
- `CinemaService/appsettings.json`
  - `ConnectionStrings: CinemaDatabase`

By default, `BookingService` is configured to communicate with `http://localhost:5199/`.

## Running the Application Locally

### Option 1 – Visual Studio

Open the `CinemaBookingSystem.slnx` solution in Visual Studio and configure both projects as **Multiple Startup Projects**, then start the application.

### Option 2 – Command Line (PowerShell)

#### CinemaService

```bash
cd CinemaService
dotnet ef database update
dotnet run
```

#### BookingService

```bash
cd BookingService
dotnet ef database update
dotnet run
```

Alternatively, after configuring the startup projects in Visual Studio, simply press **Start Debugging**.

## Database and Migrations

Both projects use SQLite databases (`cinema.db` and `booking.db`).

To create and apply migrations:

```bash
dotnet ef migrations add <MigrationName> --project <ProjectPath>
dotnet ef database update --project <ProjectPath>
```

## Main Endpoints

### CinemaService

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/shows/{showId}/seats` | Returns all seats for a show, including availability. |
| GET | `/api/shows/{showId}/available-seats` | Returns only the available seats. |
| GET | `/api/shows/{showId}/seats/{seatId}/availability` | Checks whether a specific seat is available. |
| POST | `/api/shows/{showId}/seats/{seatId}/reserve` | Reserves a seat (request body: `BookingId`). |
| DELETE | `/api/shows/{showId}/seats/{seatId}/reservation?bookingId={bookingId}` | Releases a seat reservation. |
| POST | `/api/shows/{showId}/reserve-available-seats` | Reserves a specified number of available seats. |

### BookingService

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/bookings` | Returns all bookings. |
| POST | `/api/bookings` | Creates a new booking and reserves the requested seats through `CinemaService`. |
| DELETE | `/api/bookings/{bookingId}` | Deletes a booking and releases all associated seat reservations. |

## Example Requests

- Example HTTP requests are available in:
```
BookingService/BookingService.http
```

- Before creating bookings, make sure that `BookingService` is configured with the correct `CinemaService` URL.

## Testing

The solution includes both **unit tests** and **integration tests** implemented using **xUnit**.

### Unit Tests

Unit tests focus on validating the business logic of individual controllers and services in isolation. Entity Framework Core **InMemory** is used to avoid relying on a real database.

Currently implemented tests include:

#### BookingService
- `CreateBooking_WithEmptyClientName_ReturnsBadRequest`
- `CreateBooking_WithNoSelections_ReturnsBadRequest`

These tests verify that invalid booking requests are correctly rejected before any interaction with `CinemaService`.

#### CinemaService
- `GetShowById_WithNonExistingId_ReturnsNotFound`
-  `ReserveSeat_WithAvailableSeat_ReservesSeat`

These tests verify both request validation and the correct reservation workflow.

### Integration Tests

Integration tests verify the complete ASP.NET Core request pipeline.

Currently implemented integration tests include:

#### CinemaService
- `ShowsEndpointsTests`
  - Verifies the behavior of the Shows API endpoints.
- `SeatsEndpointsTests`
  - Verifies the behavior of the Seats API endpoints, including seat reservation workflows.

The integration tests use `WebApplicationFactory<Program>` together with an Entity Framework Core **InMemory** database to execute the application in a test environment without requiring the SQLite database.


Run all tests with:

```bash
dotnet test
```


## Repository

Remote repository:

https://github.com/DianaNigrisoli/CinemaBookingSystem
