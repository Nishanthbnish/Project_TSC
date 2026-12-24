using System.Threading.RateLimiting;
using AgriTrade.Api.Domain;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using AgriTrade.Api.Development;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Storage;
using AgriTrade.Api.Verification.Application;
using AgriTrade.Api.Catalog.Application;
using AgriTrade.Api.Inventory.Application;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Marketplace.Application;
using AgriTrade.Api.Shared.Authorization;

var builder = WebApplication.CreateBuilder(args);
DemonstrationEligibilityGuard.Validate(builder.Configuration, builder.Environment);

// Add services to the container.
// Views support registers the filter behind [ValidateAntiForgeryToken]; AddControllers alone does not.
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

builder.Services.AddDbContext<AgriTradeDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 12;
    options.Password.RequiredUniqueChars = 4;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
})
.AddEntityFrameworkStores<AgriTradeDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
    options.OnRefreshingPrincipal = SessionAssurance.PreserveMfaClaims;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "AgriTrade.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = builder.Environment.IsDevelopment()
        ? SameSiteMode.Lax
        : SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.LoginPath = "/api/v1/auth/login";
    options.LogoutPath = "/api/v1/auth/logout";
    options.AccessDeniedPath = "/api/v1/auth/forbidden";
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "AgriTrade.AntiForgery";
    options.Cookie.HttpOnly = false;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("identity-sensitive", context =>
    {
        var principalId = context.User.Identity?.IsAuthenticated == true
            ? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            : null;
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var endpoint = context.Request.Path.Value?.ToLowerInvariant() ?? "unknown";
        var partitionKey = $"{endpoint}:{principalId ?? ip}";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });

    options.AddPolicy("marketplace-search", context => RateLimitPartition.GetFixedWindowLimiter(
        context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

if (builder.Environment.IsDevelopment())
{
    var keyDirectory = Path.Combine(builder.Environment.ContentRootPath, ".local-data-protection-keys");
    Directory.CreateDirectory(keyDirectory);
    builder.Services.AddDataProtection().SetApplicationName("AgriTradeNexus").PersistKeysToFileSystem(new DirectoryInfo(keyDirectory));
}
else
{
    var productionKeyDirectoryPath = builder.Configuration["DataProtection:KeyDirectory"];
    if (string.IsNullOrWhiteSpace(productionKeyDirectoryPath))
        throw new InvalidOperationException("DataProtection:KeyDirectory must be configured outside the source tree in production.");

    var keyDirectory = new DirectoryInfo(productionKeyDirectoryPath);
    Directory.CreateDirectory(keyDirectory.FullName);

    builder.Services.AddDataProtection()
        .SetApplicationName("AgriTradeNexus")
        .SetDefaultKeyLifetime(TimeSpan.FromDays(14))
        .PersistKeysToFileSystem(keyDirectory);
}

builder.Services.AddSingleton<IEmailDeliveryAdapter, DevelopmentEmailDeliveryAdapter>();
builder.Services.AddSingleton<IDocumentStorage, LocalDocumentStorage>();
builder.Services.AddScoped<IMalwareScanner, DevelopmentMalwareScanner>();
builder.Services.AddScoped<TradingEligibilityService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<ListingService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<LotQualityService>();
builder.Services.AddScoped<ListingSupplyService>();
builder.Services.AddScoped<MarketplaceSearchService>();
builder.Services.AddScoped<SavedItemsService>();

var app = builder.Build();

if (args is ["seed-demo" or "remove-demo"])
{
    await using var scope = app.Services.CreateAsyncScope();
    Console.WriteLine(args[0] == "seed-demo" ? await DemoData.SeedAsync(scope.ServiceProvider) : await DemoData.RemoveAsync(scope.ServiceProvider));
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("LocalFrontend");
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.UseAntiforgery();

app.MapGet("/api/v1/auth/csrf", (HttpContext context, IAntiforgery antiforgery) =>
{
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new { headerName = "X-XSRF-TOKEN", requestToken = tokens.RequestToken });
});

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
