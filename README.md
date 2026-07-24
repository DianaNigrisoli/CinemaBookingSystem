# CinemaBookingSystem

Piccola soluzione ASP.NET (.NET 10) composta da due microservizi:
- `CinemaService` — gestisce sale, posti e prenotazioni dei singoli posti.
- `BookingService` — gestisce i booking dei clienti e coordina le prenotazioni con `CinemaService`.

Progetti principali:
- `CinemaService/` (API, database SQLite `cinema.db`, inizializzazione dati in `DbInitializer`)
- `BookingService/` (API, database SQLite `booking.db`, client HTTP verso `CinemaService`)

Prerequisiti
- .NET 10 SDK
- Visual Studio (o `dotnet` CLI)
- (Opzionale) Entity Framework Core CLI per migrazioni: `dotnet tool install --global dotnet-ef`

Configurazione
- Le stringhe di connessione e gli URL dei servizi sono in:
  - `BookingService/appsettings.json` (`ConnectionStrings: BookingDatabase`, `Services:CinemaService`)
  - `CinemaService/appsettings.json` (`ConnectionStrings: CinemaDatabase`)
- Esempio: `BookingService` punta a `http://localhost:5199/` (modificabile).

Esecuzione (locale)
1. Aprire la soluzione `CinemaBookingSystem.slnx` in Visual Studio e avviare i progetti (apportare i progetti come startup multipli) oppure:
2. Da shell PowerShell:
   - CinemaService:
     - cd `CinemaService`
     - (opzionale) `dotnet ef database update`
     - `dotnet run`
   - BookingService:
     - cd `BookingService`
     - (opzionale) `dotnet ef database update`
     - `dotnet run`
3. In Visual Studio è possibile premere __Start Debugging__ dopo aver impostato i progetti di avvio.

Database e migrazioni
- I progetti usano SQLite (`cinema.db`, `booking.db`).
- Per applicare migrazioni:
  - `dotnet ef migrations add <Name> --project <ProjectPath>`
  - `dotnet ef database update --project <ProjectPath>`

Endpoint principali
- CinemaService
  - GET `/api/shows/{showId}/seats` — lista posti per show (con disponibilità)
  - GET `/api/shows/{showId}/available-seats` — posti disponibili
  - GET `/api/shows/{showId}/seats/{seatId}/availability`- disponibilità di un posto 
  - POST `/api/shows/{showId}/seats/{seatId}/reserve` — riserva un posto (body: `BookingId`)
  - DELETE `/api/shows/{showId}/seats/{seatId}/reservation?bookingId={bookingId}` — rilascia prenotazione
  - POST `/api/shows/{showId}/reserve-available-seats` — riserva N posti disponibili
- BookingService
  - GET `/api/bookings` — lista booking
  - POST `/api/bookings` — crea booking (richiama `CinemaService` per riservare i posti)
  - DELETE `/api/bookings/{bookingId}` per cancellare un booking e rilasciare i posti

Esempi di richieste
- File di esempio con vari esempi: `BookingService/BookingService.http`.
- Assicurarsi che `BookingService` punti all'URL di `CinemaService` prima di creare booking che riservano posti.

Contatti
- Repository remoto: `https://github.com/DianaNigrisoli/CinemaBookingSystem`
