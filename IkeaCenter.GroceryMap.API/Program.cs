using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Application.Services;
using IkeaCenter.GroceryMap.Infrastructure.Persistence;
using IkeaCenter.GroceryMap.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

// SQL Server and EF Core
var connectionString = builder.Configuration
    .GetConnectionString("GroceryMapConnection")
    ?? throw new InvalidOperationException(
        "GroceryMapConnection is not configured.");

builder.Services.AddDbContext<GroceryMapDbContext>(
    options => options.UseSqlServer(connectionString));

// Existing Phase 1 repositories
builder.Services.AddSingleton<
    IGroceryRepository, GroceryRepository>();

builder.Services.AddSingleton<
    IShelfRepository, ShelfRepository>();

// Application service
builder.Services.AddScoped<
    IGroceryMapService, GroceryMapService>();

// Health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "IkeaCenter GroceryMap API V1");

        options.RoutePrefix = "swagger";
    });

    app.MapGet("/", () => Results.Redirect("/swagger"))
        .ExcludeFromDescription();
}

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();