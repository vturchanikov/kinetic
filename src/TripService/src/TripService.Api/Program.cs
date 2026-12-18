using Microsoft.EntityFrameworkCore;
using TripService.Infrastructure.Persistence;
using TripService.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TripDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider.GetRequiredService<TripDbContext>();

    await SeedTripDb.SeedAsync(context, app.Lifetime.ApplicationStopping);
}

app.Run();
