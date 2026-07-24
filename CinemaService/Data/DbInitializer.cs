using CinemaService.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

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
                },
                new()
                {
                    Id = 3,
                    MovieTitle = "The Big Lebowski",
                    StartTime = DateTime.Today.AddHours(20),
                    AuditoriumId = 3
                }
            };

            List<Seat> seats = new();

            int seatId = 1;

            for (int rowIndex = 0; rowIndex < 10; rowIndex++)
            {
                string row = ((char)('A' + rowIndex)).ToString();

                for (int seatNumber = 1; seatNumber <= 12; seatNumber++)
                {
                    seats.Add(new Seat
                    {
                        Id = seatId,
                        Row = row,
                        Number = seatNumber
                    });

                    seatId++;
                }
            }

            //modelBuilder.Entity<Seat>().HasData(seats);

            List<ShowSeats> showSeats = new();

            int showSeatId = 1;
            int[] showIds = { 1, 2, 3 };

            foreach (int showId in showIds)
            {
                foreach (Seat seat in seats)
                {
                    showSeats.Add(new ShowSeats
                    {
                        //Id = showSeatId,
                        ShowId = showId,
                        SeatId = seat.Id,
                        IsAvailable = true,
                        BookingId = null
                    });

                    showSeatId++;
                }
            }

            //modelBuilder.Entity<ShowSeat>().HasData(showSeats);

            await context.Shows.AddRangeAsync(shows);
            await context.Seats.AddRangeAsync(seats);
            await context.ShowSeats.AddRangeAsync(showSeats);

            await context.SaveChangesAsync();
        }
    }
}