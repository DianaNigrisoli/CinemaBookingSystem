using CinemaService.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CinemaService.IntegrationTests;

public class CinemaServiceFactory : WebApplicationFactory<Program>
{
    private readonly InMemoryDatabaseRoot _databaseRoot = new();

    private readonly string _databaseName =
        $"CinemaIntegrationTests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<CinemaDbContext>();

            services.RemoveAll<
                DbContextOptions<CinemaDbContext>>();

            services.RemoveAll<
                IDbContextOptionsConfiguration<CinemaDbContext>>();

            services.AddDbContext<CinemaDbContext>(options =>
            {
                options.UseInMemoryDatabase(
                    _databaseName,
                    _databaseRoot);
            });
        });
    }
}