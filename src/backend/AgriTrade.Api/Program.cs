using AgriTrade.Api.Domain;
using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

builder.Services.AddDbContext<AgriTradeDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("LocalFrontend");
app.UseAuthorization();

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "live",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapGet("/health/ready", async (AgriTradeDbContext db, CancellationToken cancellationToken) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }

        db.FoundationHealthRecords.Add(new FoundationHealthRecord("ready"));
        await db.SaveChangesAsync(cancellationToken);

        return Results.Ok(new
        {
            status = "ready",
            database = "connected",
            timestampUtc = DateTimeOffset.UtcNow
        });
    }
    catch (Exception exception)
    {
        app.Logger.LogError(exception, "Database readiness check failed");
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapControllers();

app.Run();
