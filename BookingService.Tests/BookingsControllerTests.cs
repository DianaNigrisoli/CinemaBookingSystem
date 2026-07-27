using BookingService.Controllers;
using BookingService.Data;
using BookingService.DTOs;
using BookingService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Tests;

public class BookingsControllerTests
{
    // verificare che CreateBooking restituisca BadRequest quando ClientName è vuoto
    [Fact]
    public async Task CreateBooking_WithEmptyClientName_ReturnsBadRequest()
    {
        // Arrange: create an isolated in-memory database
        DbContextOptions<BookingDbContext> options =
            new DbContextOptionsBuilder<BookingDbContext>()
                .UseInMemoryDatabase(
                    databaseName: Guid.NewGuid().ToString())
                .Options;

        await using BookingDbContext context = new(options);

        /*
         * CinemaServiceClient is not used in this test because
         * CreateBooking returns before trying to reserve seats.
         */
        CinemaServiceClient cinemaServiceClient = null!;

        BookingsController controller = new(
            context,
            cinemaServiceClient);

        CreateBookingRequest request = new()
        {
            ClientName = "",
            Selections = new()
        };

        // Act
        ActionResult<BookingService.Models.Booking> result =
            await controller.CreateBooking(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }



    // verifichiamo che una richiesta con un cliente valido ma senza selezioni restituisca BadRequest
    [Fact]
    public async Task CreateBooking_WithNoSelections_ReturnsBadRequest()
    {
        // Arrange
        DbContextOptions<BookingDbContext> options =
            new DbContextOptionsBuilder<BookingDbContext>()
                .UseInMemoryDatabase(
                    databaseName: Guid.NewGuid().ToString())
                .Options;

        await using BookingDbContext context = new(options);

        CinemaServiceClient cinemaServiceClient = null!;

        BookingsController controller = new(
            context,
            cinemaServiceClient);

        CreateBookingRequest request = new()
        {
            ClientName = "Diana",
            Selections = new()
        };

        // Act
        ActionResult<BookingService.Models.Booking> result =
            await controller.CreateBooking(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
