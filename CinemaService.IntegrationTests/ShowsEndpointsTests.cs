using System.Net;

namespace CinemaService.IntegrationTests;

public class ShowsEndpointsTests :
    IClassFixture<CinemaServiceFactory>
{
    private readonly HttpClient _client;

    public ShowsEndpointsTests(
        CinemaServiceFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Test di integrazione per l’endpoint GET /api/shows/{id} con un ID inesistente.
    [Fact] 
    public async Task GetShowById_WithNonExistingId_ReturnsNotFound()
    {
        // Act
        HttpResponseMessage response =
            await _client.GetAsync("/api/shows/999"); // Differenza con unit test: Facciamo una vera richiesta HTTP all’applicazione avviata in memoria.

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }
}