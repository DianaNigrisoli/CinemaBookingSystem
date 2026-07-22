using CinemaService.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaService.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            CinemaDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Shows.AnyAsync())
            {
                return;
            }

            var shows = new List<Show>
            {
                new()
                {
                    Id = 1,
                    MovieTitle = "Interstellar",
                    StartTime = DateTime.Today.AddHours(18),
                    AuditoriumId = 1
                },
                new()
                {
                    Id = 2,
                    MovieTitle = "The Lord of the Rings",
                    StartTime = DateTime.Today.AddHours(21),
                    AuditoriumId = 2
                }
            };

            var seats = new List<Seat>
            {
                new()
                {
                    Id = 1,
                    AuditoriumId = 1,
                    Row = "A",
                    Number = 1
                },
                new()
                {
                    Id = 2,
                    AuditoriumId = 1,
                    Row = "A",
                    Number = 2
                },
                new()
                {
                    Id = 3,
                    AuditoriumId = 1,
                    Row = "A",
                    Number = 3
                },
                new()
                {
                    Id = 4,
                    AuditoriumId = 1,
                    Row = "B",
                    Number = 1
                },
                new()
                {
                    Id = 5,
                    AuditoriumId = 1,
                    Row = "B",
                    Number = 2
                },
                new()
                {
                    Id = 6,
                    AuditoriumId = 1,
                    Row = "B",
                    Number = 3
                },
                new()
                {
                    Id = 7,
                    AuditoriumId = 2,
                    Row = "A",
                    Number = 1
                },
                new()
                {
                    Id = 8,
                    AuditoriumId = 2,
                    Row = "A",
                    Number = 2
                },
                new()
                {
                    Id = 9,
                    AuditoriumId = 2,
                    Row = "A",
                    Number = 3
                }
            };

            var showSeats = new List<ShowSeats>
            {
                new()
                {
                    ShowId = 1,
                    SeatId = 1,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 1,
                    SeatId = 2,
                    IsAvailable = false
                },
                new()
                {
                    ShowId = 1,
                    SeatId = 3,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 1,
                    SeatId = 4,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 1,
                    SeatId = 5,
                    IsAvailable = false
                },
                new()
                {
                    ShowId = 1,
                    SeatId = 6,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 2,
                    SeatId = 7,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 2,
                    SeatId = 8,
                    IsAvailable = true
                },
                new()
                {
                    ShowId = 2,
                    SeatId = 9,
                    IsAvailable = false
                }
            };

            await context.Shows.AddRangeAsync(shows);
            await context.Seats.AddRangeAsync(seats);
            await context.ShowSeats.AddRangeAsync(showSeats);

            await context.SaveChangesAsync();
        }
    }
}