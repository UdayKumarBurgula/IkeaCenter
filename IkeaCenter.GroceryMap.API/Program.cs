
using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Application.Services;
using IkeaCenter.GroceryMap.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register repositories
builder.Services.AddSingleton<
    IGroceryRepository, GroceryRepository>();

builder.Services.AddSingleton<
    IShelfRepository, ShelfRepository>();

// Register application services
builder.Services.AddScoped<
    IGroceryMapService, GroceryMapService>();

// Register health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure OpenAPI and Swagger UI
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

    // Redirect root URL to Swagger
    app.MapGet("/", () => Results.Redirect("/swagger"))
       .ExcludeFromDescription();
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();
