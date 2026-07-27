using CinemaService.Controllers;
using CinemaService.Data;
using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaService.Tests;

public class ShowsControllerTests
{
    private static CinemaDbContext CreateContext()
    {
        DbContextOptions<CinemaDbContext> options =
            new DbContextOptionsBuilder<CinemaDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaDbContext(options);
    }

    //verificare che GetShowById restituisca NotFound quando lo spettacolo non esiste
    [Fact]
    public async Task GetShowById_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange: create an isolated in-memory database
        await using CinemaDbContext context = CreateContext();

        ShowsController controller = new(context);

        int nonExistingShowId = 999;

        // Act
        ActionResult<Show> result =
            await controller.GetShowById(nonExistingShowId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}