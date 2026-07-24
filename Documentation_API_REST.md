# Cinema Booking System - REST API Documentation

## Overview

The application consists of two REST microservices:

- **CinemaService**: manages shows and seat availability.
- **BookingService**: manages customer bookings.

The two services communicate through HTTP using `HttpClient`.

---

# CinemaService

**Base URL**

```text
http://localhost:5199
```

---

## Get all seats for a show

Returns all seats associated with a specific show.

| Method | Endpoint |
|---------|----------|
| GET | `/api/shows/{showId}/seats` |

### Example

```http
GET /api/shows/3/seats
```

### Response

Returns the complete list of seats for the specified show.

---

## Get available seats

Returns only the seats that are currently available.

| Method | Endpoint |
|---------|----------|
| GET | `/api/shows/{showId}/available-seats` |

### Example

```http
GET /api/shows/3/available-seats
```

---

## Check seat availability

Checks whether a specific seat is available for a show.

| Method | Endpoint |
|---------|----------|
| GET | `/api/shows/{showId}/seats/{seatId}/availability` |

### Example

```http
GET /api/shows/3/seats/20/availability
```

---

## Reserve a specific seat

Reserves a selected seat for a booking.

| Method | Endpoint |
|---------|----------|
| POST | `/api/shows/{showId}/seats/{seatId}/reserve` |

### Request Body

```json
{
  "bookingId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
}
```

---

## Reserve the first available seats

Automatically reserves the requested number of available seats.

| Method | Endpoint |
|---------|----------|
| POST | `/api/shows/{showId}/reserve-available-seats` |

### Request Body

```json
{
  "bookingId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "numberOfSeats": 2
}
```

### Successful Response

```json
{
  "bookingId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "showId": 3,
  "seats": [
    {
      "seatId": 20,
      "row": "B",
      "number": 5
    },
    {
      "seatId": 21,
      "row": "B",
      "number": 6
    }
  ]
}
```

---

## Release a reserved seat

Releases a previously reserved seat.

| Method | Endpoint |
|---------|----------|
| DELETE | `/api/shows/{showId}/seats/{seatId}/reservation?bookingId={bookingId}` |

### Example

```http
DELETE /api/shows/3/seats/20/reservation?bookingId=xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
```

---

# BookingService

**Base URL**

```text
http://localhost:5230
```

---

## Get all bookings

Returns all existing bookings.

| Method | Endpoint |
|---------|----------|
| GET | `/api/bookings` |

### Example

```http
GET /api/bookings
```

---

## Get booking by ID

Returns the details of a specific booking.

| Method | Endpoint |
|---------|----------|
| GET | `/api/bookings/{bookingId}` |

### Example

```http
GET /api/bookings/44719042-0bfe-4262-a623-42dfed547d3b
```

---

## Create a booking

Creates a new booking.

| Method | Endpoint |
|---------|----------|
| POST | `/api/bookings` |

---

### Manual seat selection

Allows the client to explicitly choose the desired seats.

#### Request Body

```json
{
  "clientName": "Mario Rossi",
  "selections": [
    {
      "showId": 2,
      "seatIds": [10, 11]
    }
  ]
}
```

---

### Automatic seat assignment

Automatically assigns the requested number of available seats.

#### Request Body

```json
{
  "clientName": "Mario Rossi",
  "selections": [
    {
      "showId": 2,
      "numberOfSeats": 3
    }
  ]
}
```

---

### Booking multiple shows

Allows booking seats for multiple shows within a single request.

#### Request Body

```json
{
  "clientName": "Mario Rossi",
  "selections": [
    {
      "showId": 1,
      "seatIds": [5, 6]
    },
    {
      "showId": 3,
      "numberOfSeats": 2
    }
  ]
}
```

---

## Delete a booking

Deletes an existing booking and releases all associated seats.

| Method | Endpoint |
|---------|----------|
| DELETE | `/api/bookings/{bookingId}` |

### Example

```http
DELETE /api/bookings/44719042-0bfe-4262-a623-42dfed547d3b
```

---

# Assignment Requirements Coverage

| Requirement | Implemented API |
|------------|-----------------|
| Book seats without specifying seat IDs | `POST /api/bookings` using `numberOfSeats` |
| Book selected seats | `POST /api/bookings` using `seatIds` |
| Check seat availability | `GET /api/shows/{showId}/available-seats` and `GET /api/shows/{showId}/seats/{seatId}/availability` |
| Book multiple shows and multiple seats | `POST /api/bookings` with multiple selections |
| Cancel bookings | `DELETE /api/bookings/{bookingId}` |

Sample file with various request examples: `BookingService/BookingService.http`

---

# Technologies Used


- **ASP.NET Core Web API**: Used to develop the RESTful APIs for both microservices, exposing endpoints for booking management and seat availability.
- **Entity Framework Core (ORM)**: Used as the Object-Relational Mapper to interact with the SQLite database through C# entities and LINQ queries, without writing raw SQL.
- **SQLite**: Used as the relational database for persisting bookings, shows, seats, and reservations.
- **REST Architecture**: The application follows REST principles, exposing resources through HTTP endpoints using standard methods (`GET`, `POST`, `DELETE`) and JSON payloads.
- **HttpClient**: Used by the `BookingService` to communicate with the `CinemaService`, enabling inter-service seat reservation and release.
- **Dependency Injection**: Used to inject `BookingContext` and `CinemaServiceClient` into the controllers through constructor injection, while services were registered in `Program.cs` using the built-in ASP.NET Core dependency injection container.
- **LINQ**: Used to query and manipulate data through expressive C# syntax, enabling filtering, ordering, projection, and retrieval of entities from the database.
- **Asynchronous Programming (`async` / `await`)**: Used throughout the application to perform database operations and HTTP requests asynchronously, improving scalability and responsiveness.

