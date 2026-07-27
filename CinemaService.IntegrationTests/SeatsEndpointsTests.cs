using System.Net;
using System.Net.Http.Json;
using CinemaService.Data;
using CinemaService.DTOs;
using CinemaService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaService.IntegrationTests;

public class SeatsEndpointsTests :
    IClassFixture<CinemaServiceFactory>
{
    private readonly CinemaServiceFactory _factory;
    private readonly HttpClient _client;

    public SeatsEndpointsTests(
        CinemaServiceFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }


    // Test di integrazione per l’endpoint POST /api/shows/{showId}/seats/{seatId}/reserve con un posto disponibile.
    [Fact]
    public async Task ReserveSeat_WithAvailableSeat_ReservesSeat()
    {
        // Arrange
        Guid bookingId = Guid.NewGuid();

        await SeedAvailableSeatAsync();

        ReserveSeatRequest request = new()
        {
            BookingId = bookingId
        };

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync(
                "/api/shows/1/seats/10/reserve",
                request);

        //string responseBody = await response.Content.ReadAsStringAsync();

        //Console.WriteLine(responseBody);

        // Assert HTTP response
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert database state
        using IServiceScope scope =
            _factory.Services.CreateScope();

        CinemaDbContext context =
            scope.ServiceProvider
                .GetRequiredService<CinemaDbContext>();

        ShowSeats? updatedShowSeat =
            await context.ShowSeats
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.ShowId == 1 &&
                    item.SeatId == 10);

        Assert.NotNull(updatedShowSeat);
        Assert.False(updatedShowSeat.IsAvailable);
        Assert.Equal(
            bookingId,
            updatedShowSeat.BookingId);
    }

    // Metodo di supporto per popolare il database con un posto disponibile per il test.
    private async Task SeedAvailableSeatAsync()
    {
        using IServiceScope scope =
            _factory.Services.CreateScope();

        CinemaDbContext context =
            scope.ServiceProvider
                .GetRequiredService<CinemaDbContext>();

        // Clear data to keep the test isolated.
        context.ShowSeats.RemoveRange(context.ShowSeats);
        context.Seats.RemoveRange(context.Seats);
        context.Shows.RemoveRange(context.Shows);

        await context.SaveChangesAsync();

        Show show = new()
        {
            Id = 1,
            MovieTitle = "Integration Test Movie",
            StartTime = DateTime.UtcNow.AddHours(2),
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
    }
}
