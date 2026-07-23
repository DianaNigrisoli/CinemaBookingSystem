using BookingService.Data;
using BookingService.Services;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure the BookingDbContext with the connection string from configuration
string connectionString =
    builder.Configuration
        .GetConnectionString("BookingDatabase")
    ?? throw new InvalidOperationException(
        "BookingDatabase connection string was not found.");

builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlite(connectionString));

// Register the CinemaServiceClient with the base address from configuration
string cinemaServiceUrl =
    builder.Configuration["Services:CinemaService"]
    ?? throw new InvalidOperationException(
        "CinemaService URL was not found.");

builder.Services.AddHttpClient<CinemaServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri(cinemaServiceUrl);
    });


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();