using CinemaService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connectionString =
    builder.Configuration
        .GetConnectionString("CinemaDatabase")
    ?? throw new InvalidOperationException(
        "CinemaDatabase connection string was not found.");

builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("CinemaDatabase")));

var app = builder.Build();


if (!app.Environment.IsEnvironment("Testing"))
{ // Se non siamo in ambiente di test, inizializziamo il database con i dati di esempio.
    using (IServiceScope scope = app.Services.CreateScope())
    {
    CinemaDbContext context =
        scope.ServiceProvider
            .GetRequiredService<CinemaDbContext>();

    await DbInitializer.InitializeAsync(context);
    }
}


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

public partial class Program
{
}