using CinemaService.Controllers;
using CinemaService.Data;
using CinemaService.DTOs;
using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaService.Tests;

public class SeatsControllerTests
{
    private static CinemaDbContext CreateContext()
    {
        DbContextOptions<CinemaDbContext> options =
            new DbContextOptionsBuilder<CinemaDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaDbContext(options);
    }

    //prenotare un posto disponibile e
    //verificare che nel database diventi non disponibile e venga associato al BookingId corretto
    [Fact] 
    public async Task ReserveSeat_WithAvailableSeat_ReservesSeat()
    {
        // Arrange
        await using CinemaDbContext context = CreateContext();

        Show show = new()
        {
            Id = 1,
            MovieTitle = "Test Movie",
            StartTime = DateTime.Now.AddHours(2),
            AuditoriumId = 1
        };

        Seat seat = new()
        {
            Id = 10,
            AuditoriumId = 1,
            Row = "A",
            Number = 5
        };

        ShowSeats showSeat = new()
        {
            ShowId = show.Id,
            SeatId = seat.Id,
            Show = show,
            Seat = seat,
            IsAvailable = true,
            BookingId = null
        };

        context.Shows.Add(show);
        context.Seats.Add(seat);
        context.ShowSeats.Add(showSeat);

        await context.SaveChangesAsync();

        SeatsController controller = new(context);

        Guid bookingId = Guid.NewGuid();

        ReserveSeatRequest request = new()
        {
            BookingId = bookingId
        };

        // Act
        ActionResult result =
            await controller.ReserveSeat(
                show.Id,
                seat.Id,
                request);

        // Assert: check the HTTP response
        Assert.IsType<OkObjectResult>(result);

        // Assert: read the updated seat from the database
        ShowSeats? updatedShowSeat =
            await context.ShowSeats
                .FirstOrDefaultAsync(item =>
                    item.ShowId == show.Id &&
                    item.SeatId == seat.Id);

        Assert.NotNull(updatedShowSeat);
        Assert.False(updatedShowSeat.IsAvailable);
        Assert.Equal(bookingId, updatedShowSeat.BookingId);
    }
}
