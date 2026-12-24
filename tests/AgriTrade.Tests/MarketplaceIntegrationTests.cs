using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Application;
using AgriTrade.Api.Inventory.Contracts;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Marketplace.Contracts;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification;
using AgriTrade.Api.Verification.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AgriTrade.Tests;

/// <summary>
/// Runs the API against a throwaway PostgreSQL database that is created and dropped by the fixture.
/// Override the server connection with AGRITRADE_TEST_PG (password is otherwise taken from pgpass).
/// </summary>
public sealed class MarketplaceFixture : IAsyncLifetime
{
    public static readonly Guid Kg = Guid.Parse("20000000-0000-4000-8000-000000000001");
    public static readonly Guid MetricTon = Guid.Parse("20000000-0000-4000-8000-000000000003");
    public const string Password = "Fictional-Passw0rd!";

    private readonly string databaseName = $"agritrade_it_{Guid.NewGuid():N}";
    private readonly string server = Environment.GetEnvironmentVariable("AGRITRADE_TEST_PG") ?? "Host=localhost;Port=5432;Username=postgres;SSL Mode=Disable";

    public WebApplicationFactory<Program> Factory { get; private set; } = null!;
    public Guid SupplierOrg { get; private set; }
    public Guid DemoOrg { get; private set; }
    public Guid SuspendedOrg { get; private set; }
    public Guid OwnerId { get; private set; }
    public Guid PlainMemberId { get; private set; }
    public Guid OutsiderId { get; private set; }
    public Guid VariantId { get; private set; }
    public Dictionary<string, Guid> Listings { get; } = [];

    public async Task InitializeAsync()
    {
        await ExecuteOnServerAsync($"CREATE DATABASE {databaseName}");
        var connection = new NpgsqlConnectionStringBuilder(server) { Database = databaseName }.ConnectionString;
        // Environment variables override user secrets, which point at the developer database.
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connection);
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
        Environment.SetEnvironmentVariable("Marketplace__AllowDemonstrationEligibility", "false");
        Factory = new WebApplicationFactory<Program>();

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AgriTradeDbContext>();
        if (db.Database.GetDbConnection().Database != databaseName)
            throw new InvalidOperationException("Refusing to run: the API is not connected to the throwaway test database.");
        await db.Database.MigrateAsync();
        await SeedAsync(scope.ServiceProvider, db);
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null) await Factory.DisposeAsync();
        NpgsqlConnection.ClearAllPools();
        await ExecuteOnServerAsync($"DROP DATABASE IF EXISTS {databaseName} WITH (FORCE)");
    }

    private async Task ExecuteOnServerAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(server) { Database = "postgres" }.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task SeedAsync(IServiceProvider services, AgriTradeDbContext db)
    {
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        async Task<Guid> UserAsync(string email)
        {
            var user = new ApplicationUser { Id = Guid.CreateVersion7(), UserName = email, Email = email, EmailConfirmed = true, FirstName = "Test", LastName = "User" };
            var result = await users.CreateAsync(user, Password);
            Assert.True(result.Succeeded, string.Join(";", result.Errors.Select(error => error.Description)));
            return user.Id;
        }

        OwnerId = await UserAsync("owner@example.test");
        PlainMemberId = await UserAsync("member@example.test");
        OutsiderId = await UserAsync("outsider@example.test");

        var category = await db.ProductCategories.OrderBy(item => item.Code).FirstAsync();
        var product = new MasterProduct { Reference = "PRD-T1", CanonicalName = "Fictional Turmeric", NormalizedName = "FICTIONAL TURMERIC", CategoryId = category.Id, LifecycleStatus = "Active", IsActive = true };
        var variant = new ProductVariant { Product = product, Reference = "VAR-T1", Name = "Finger", Status = "Active" };
        db.ProductAliases.Add(new ProductAlias { Product = product, Alias = "Haldi", NormalizedAlias = "HALDI" });
        db.ProductVariants.Add(variant);
        VariantId = variant.Id;

        SupplierOrg = AddOrganization(db, "Eligible Spices", demonstration: false, OwnerId);
        DemoOrg = AddOrganization(db, "Demo Only Traders", demonstration: true, OwnerId);
        SuspendedOrg = AddOrganization(db, "Suspended Exports", demonstration: false, OwnerId);
        db.VerificationApplications.Add(new VerificationApplication { Reference = "VER-T-SUSP", OrganizationId = SuspendedOrg, SubmittedByUserId = OwnerId, Status = "Suspended", DecisionAtUtc = DateTimeOffset.UtcNow.AddMinutes(1) });
        db.OrganizationMembers.Add(new OrganizationMember { OrganizationId = SupplierOrg, UserId = PlainMemberId });

        AddListing(db, "PublicA", SupplierOrg, "Turmeric Alpha", "Public", "Public", 100m, moq: 10, leadTime: 5, age: 1);
        AddListing(db, "PublicB", SupplierOrg, "Premium Turmeric Beta", "Public", "Public", 80m, moq: 10, leadTime: 5, age: 1);
        AddListing(db, "PublicC", SupplierOrg, "Turmeric Gamma", "Public", "Public", 80m, moq: 500, leadTime: 2, age: 2);
        AddListing(db, "Quoted", SupplierOrg, "Turmeric Quoted", "Public", "Quotation", 1m, moq: 20, leadTime: 9, age: 3);
        AddListing(db, "MemberPrice", SupplierOrg, "Turmeric Member Price", "Public", "Authenticated", 2m, moq: 30, leadTime: 9, age: 4);
        AddListing(db, "SignedIn", SupplierOrg, "Turmeric Signed In", "Authenticated", "Public", 90m, moq: 40, leadTime: 9, age: 5);
        AddListing(db, "Private", SupplierOrg, "Turmeric Private", "Private", "Public", 70m, moq: 1, leadTime: 1, age: 6);
        AddListing(db, "Draft", SupplierOrg, "Turmeric Draft", "Public", "Public", 70m, moq: 1, leadTime: 1, age: 7, status: "Draft");
        AddListing(db, "Demo", DemoOrg, "Turmeric Demo", "Public", "Public", 60m, moq: 1, leadTime: 1, age: 8);
        AddListing(db, "Suspended", SuspendedOrg, "Turmeric Suspended", "Public", "Public", 60m, moq: 1, leadTime: 1, age: 9);
        await db.SaveChangesAsync();
    }

    internal static Guid AddOrganization(AgriTradeDbContext db, string name, bool demonstration, Guid OwnerId)
    {
        var organization = new Organization
        {
            Reference = $"ORG-{Guid.NewGuid():N}"[..16], LegalName = name + " Private Limited", TradingName = name, OrganizationType = "Company", Country = "IN",
            BusinessEmail = "secret@example.test", BusinessPhone = "+910000000000", Gstin = "SECRET-GSTIN", Pan = "SECRET-PAN"
        };
        db.Organizations.Add(organization);
        db.OrganizationMembers.Add(new OrganizationMember { OrganizationId = organization.Id, UserId = OwnerId, IsOwner = true });
        db.OrganizationBusinessRoles.Add(new OrganizationBusinessRole { OrganizationId = organization.Id, Role = "Supplier", Status = "Approved" });

        var requirement = new VerificationRequirement { Code = $"REQ-{Guid.NewGuid():N}"[..20], Name = "Fictional requirement", IsDemonstration = demonstration };
        var version = new VerificationRequirementVersion { Requirement = requirement, VersionNumber = 1 };
        var application = new VerificationApplication { Reference = $"VER-{Guid.NewGuid():N}"[..20], OrganizationId = organization.Id, SubmittedByUserId = OwnerId, Status = "Approved", DecisionAtUtc = DateTimeOffset.UtcNow };
        var applicationRequirement = new VerificationApplicationRequirement { Application = application, RequirementVersion = version, Blocking = true };
        var document = new BusinessDocument { OrganizationId = organization.Id, AssociatedEntityId = organization.Id, StorageKey = Guid.NewGuid().ToString("N"), ScanStatus = "DevelopmentPassed", VerificationStatus = "Approved", UploadedByUserId = OwnerId };
        db.Documents.Add(document);
        db.VerificationEvidence.Add(new VerificationEvidence { Application = application, ApplicationRequirement = applicationRequirement, Document = document, Status = "Approved" });
        return organization.Id;
    }

    private void AddListing(AgriTradeDbContext db, string key, Guid organizationId, string title, string visibility, string priceVisibility, decimal price,
        decimal moq, int leadTime, int age, string status = "Active")
    {
        var listing = new SupplierListing
        {
            Reference = $"LST-T-{key.ToUpperInvariant()}", OrganizationId = organizationId, ProductVariantId = VariantId, Title = title, OriginCountry = "IN",
            MinimumOrderQuantity = moq, UnitOfMeasureId = Kg, SupplyCapacity = 1000, DispatchLeadTimeDays = leadTime, ListingVisibility = visibility,
            ListingMode = "MadeToOrder", Status = status, PublishedAtUtc = status == "Active" ? new DateTimeOffset(2026, 1, 20, 0, 0, 0, TimeSpan.Zero).AddDays(-age) : null,
            CreatedByUserId = OwnerId
        };
        db.SupplierListings.Add(listing);
        db.ListingPriceTiers.Add(new ListingPriceTier { ListingId = listing.Id, CurrencyCode = "INR", UnitPrice = price, MinimumQuantity = moq, PriceVisibility = priceVisibility, EffectiveFrom = new DateOnly(2026, 1, 1) });
        Listings[key] = listing.Id;
    }

    public async Task<HttpClient> SignedInClientAsync(string email)
    {
        var client = Factory.CreateClient();
        await RefreshAntiforgeryAsync(client);
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest { Email = email, Password = Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await RefreshAntiforgeryAsync(client);
        return client;
    }

    private static async Task RefreshAntiforgeryAsync(HttpClient client)
    {
        var token = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/csrf");
        client.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
        client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", token.GetProperty("requestToken").GetString());
    }
}

[Collection("postgres")]
public sealed class MarketplaceIntegrationTests(MarketplaceFixture fixture) : IClassFixture<MarketplaceFixture>
{
    private static readonly string[] PublicKeys = ["PublicA", "PublicB", "PublicC", "Quoted", "MemberPrice"];

    private static async Task<ListingSearchResponse> SearchAsync(HttpClient client, string query = "")
    {
        var response = await client.GetAsync($"/api/v1/marketplace/listings?{query}");
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<ListingSearchResponse>())!;
    }

    private IEnumerable<Guid> Ids(params string[] keys) => keys.Select(key => fixture.Listings[key]).Order();

    [Fact]
    public async Task VisibilityDependsOnSignInAndSupplierEligibility()
    {
        var anonymous = await SearchAsync(fixture.Factory.CreateClient());
        Assert.Equal(Ids(PublicKeys), anonymous.Items.Select(item => item.Id).Order());

        var signedIn = await SearchAsync(await fixture.SignedInClientAsync("outsider@example.test"));
        Assert.Equal(Ids([.. PublicKeys, "SignedIn"]), signedIn.Items.Select(item => item.Id).Order());

        var hidden = await fixture.Factory.CreateClient().GetAsync($"/api/v1/marketplace/listings/{fixture.Listings["Private"]}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("application/problem+json", hidden.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task HiddenPricesAreNeverReturnedOrSearchable()
    {
        var client = fixture.Factory.CreateClient();
        var all = await SearchAsync(client);
        Assert.Empty(all.Items.Single(item => item.Id == fixture.Listings["Quoted"]).Prices);
        Assert.Empty(all.Items.Single(item => item.Id == fixture.Listings["MemberPrice"]).Prices);

        var cheap = await SearchAsync(client, $"currency=INR&unitId={MarketplaceFixture.Kg}&maxPrice=10");
        Assert.Empty(cheap.Items);

        var signedIn = await SearchAsync(await fixture.SignedInClientAsync("outsider@example.test"), $"currency=INR&unitId={MarketplaceFixture.Kg}&maxPrice=10");
        Assert.Equal(fixture.Listings["MemberPrice"], Assert.Single(signedIn.Items).Id);
    }

    [Theory]
    [InlineData("sort=newest", 5)]
    [InlineData("sort=relevance&q=turmeric", 5)]
    [InlineData("sort=leadTime", 5)]
    [InlineData("sort=moq&unitId=20000000-0000-4000-8000-000000000001", 5)]
    [InlineData("sort=priceAsc&currency=INR&unitId=20000000-0000-4000-8000-000000000001", 3)]
    [InlineData("sort=priceDesc&currency=INR&unitId=20000000-0000-4000-8000-000000000001", 3)]
    public async Task KeysetPagesCoverEveryResultOnceInOrder(string query, int expected)
    {
        var client = fixture.Factory.CreateClient();
        var whole = await SearchAsync(client, query);
        var paged = new List<Guid>();
        string? cursor = null;
        do
        {
            var page = await SearchAsync(client, $"{query}&pageSize=2" + (cursor is null ? "" : $"&cursor={cursor}"));
            paged.AddRange(page.Items.Select(item => item.Id));
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        Assert.Equal(expected, paged.Count);
        Assert.Equal(whole.Items.Select(item => item.Id), paged);
    }

    [Theory]
    [InlineData("pageSize=51")]
    [InlineData("cursor=not-a-cursor")]
    [InlineData("sort=priceAsc")]
    [InlineData("sort=popularity")]
    [InlineData("maxMoq=5")]
    public async Task InvalidSearchInputIsRejectedWithProblemDetails(string query)
    {
        var response = await fixture.Factory.CreateClient().GetAsync($"/api/v1/marketplace/listings?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task TextSearchFiltersUnitsFacetsAndWildcards()
    {
        var client = fixture.Factory.CreateClient();

        Assert.Equal(5, (await SearchAsync(client, "q=haldi")).Items.Count);
        Assert.Empty((await SearchAsync(client, "q=%25")).Items);
        Assert.Equal(fixture.Listings["PublicC"], Assert.Single((await SearchAsync(client, "q=lst-t-publicc")).Items).Id);
        Assert.Equal(4, (await SearchAsync(client, $"maxMoq=0.1&unitId={MarketplaceFixture.MetricTon}")).Items.Count);

        var faceted = await SearchAsync(client, "includeFacets=true");
        Assert.Equal(5, Assert.Single(faceted.Facets!.Categories).Count);
        Assert.Equal(5, Assert.Single(faceted.Facets.Origins).Count);
    }

    [Fact]
    public async Task SupplierDirectoryExposesNoPrivateOrganizationData()
    {
        var client = fixture.Factory.CreateClient();
        var json = await client.GetStringAsync("/api/v1/marketplace/suppliers");

        Assert.Contains("Eligible Spices", json);
        Assert.DoesNotContain("Demo Only", json);
        Assert.DoesNotContain("Suspended Exports", json);
        Assert.DoesNotContain("SECRET", json);
        Assert.DoesNotContain("secret@", json);
        Assert.DoesNotContain("+91000", json);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/v1/marketplace/suppliers/{fixture.DemoOrg}")).StatusCode);
    }

    [Fact]
    public async Task GlobalSearchKeepsInternalReferencesInsideTheOrganization()
    {
        var anonymous = fixture.Factory.CreateClient();
        var hits = await anonymous.GetFromJsonAsync<GlobalSearchResponse>("/api/v1/marketplace/search?q=turmeric");
        Assert.Contains(hits!.Items, item => item.Type == "Listing");
        Assert.Contains(hits.Items, item => item.Type == "Product");

        Assert.Empty((await anonymous.GetFromJsonAsync<GlobalSearchResponse>("/api/v1/marketplace/search?q=VER-T-SUSP"))!.Items);
        var outsider = await fixture.SignedInClientAsync("outsider@example.test");
        Assert.Empty((await outsider.GetFromJsonAsync<GlobalSearchResponse>("/api/v1/marketplace/search?q=VER-T-SUSP"))!.Items);
        var owner = await fixture.SignedInClientAsync("owner@example.test");
        Assert.Single((await owner.GetFromJsonAsync<GlobalSearchResponse>("/api/v1/marketplace/search?q=VER-T-SUSP"))!.Items);
    }

    [Fact]
    public async Task CompareIsBoundedAndReportsUnavailableListings()
    {
        var client = fixture.Factory.CreateClient();
        var result = await client.GetFromJsonAsync<CompareResponse>($"/api/v1/marketplace/compare?id={fixture.Listings["PublicA"]}&id={fixture.Listings["Private"]}");

        Assert.Single(result!.Items);
        Assert.Equal(1, result.UnavailableCount);
        var tooMany = string.Join("&", PublicKeys.Append("SignedIn").Select(key => $"id={fixture.Listings[key]}"));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync($"/api/v1/marketplace/compare?{tooMany}")).StatusCode);
    }

    [Fact]
    public async Task SavedItemsArePrivateProtectedAndRevalidated()
    {
        var anonymous = fixture.Factory.CreateClient();
        Assert.NotEqual(HttpStatusCode.OK, (await anonymous.GetAsync("/api/v1/marketplace/saved/listings")).StatusCode);

        var owner = await fixture.SignedInClientAsync("owner@example.test");
        var other = await fixture.SignedInClientAsync("outsider@example.test");
        var path = $"/api/v1/marketplace/saved/listings/{fixture.Listings["PublicA"]}";

        var withoutToken = new HttpRequestMessage(HttpMethod.Put, path);
        var token = owner.DefaultRequestHeaders.GetValues("X-XSRF-TOKEN").Single();
        owner.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
        Assert.Equal(HttpStatusCode.BadRequest, (await owner.SendAsync(withoutToken)).StatusCode);
        owner.DefaultRequestHeaders.Add("X-XSRF-TOKEN", token);

        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsync(path, null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsync(path, null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.PutAsync($"/api/v1/marketplace/saved/listings/{fixture.Listings["Private"]}", null)).StatusCode);
        Assert.Single((await owner.GetFromJsonAsync<List<SavedListingView>>("/api/v1/marketplace/saved/listings"))!);
        Assert.Empty((await other.GetFromJsonAsync<List<SavedListingView>>("/api/v1/marketplace/saved/listings"))!);

        var created = await owner.PostAsJsonAsync("/api/v1/marketplace/saved/shortlists", new { name = "Spices" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var shortlist = (await created.Content.ReadFromJsonAsync<ShortlistView>())!;
        Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsJsonAsync("/api/v1/marketplace/saved/shortlists", new { name = "Spices" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PutAsync($"/api/v1/marketplace/saved/shortlists/{shortlist.Id}/listings/{fixture.Listings["PublicA"]}", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.DeleteAsync($"/api/v1/marketplace/saved/shortlists/{shortlist.Id}")).StatusCode);

        var search = await owner.PostAsJsonAsync("/api/v1/marketplace/saved/searches", new { name = "Haldi", criteria = new { q = "haldi" } });
        Assert.Equal(HttpStatusCode.Created, search.StatusCode);
        Assert.Equal("haldi", Assert.Single((await owner.GetFromJsonAsync<List<SavedSearchView>>("/api/v1/marketplace/saved/searches"))!).Criteria.Q);
        Assert.Empty((await other.GetFromJsonAsync<List<SavedSearchView>>("/api/v1/marketplace/saved/searches"))!);

        using var scope = fixture.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AgriTradeDbContext>();
        var listingId = fixture.Listings["PublicA"];
        await db.SupplierListings.Where(item => item.Id == listingId).ExecuteUpdateAsync(set => set.SetProperty(item => item.Status, "Paused"));
        try
        {
            var saved = Assert.Single((await owner.GetFromJsonAsync<List<SavedListingView>>("/api/v1/marketplace/saved/listings"))!);
            Assert.False(saved.Available);
            Assert.Null(saved.Listing);
        }
        finally
        {
            await db.SupplierListings.Where(item => item.Id == listingId).ExecuteUpdateAsync(set => set.SetProperty(item => item.Status, "Active"));
        }
    }

    [Fact]
    public async Task DemonstrationRequirementsDoNotGrantEligibilityByDefault()
    {
        using var scope = fixture.Factory.Services.CreateScope();
        var eligibility = scope.ServiceProvider.GetRequiredService<TradingEligibilityService>();

        Assert.True(await eligibility.IsEligibleAsync(fixture.SupplierOrg, "PublishSupplierListing", default));
        Assert.False(await eligibility.IsEligibleAsync(fixture.DemoOrg, "PublishSupplierListing", default));
        Assert.False(await eligibility.IsEligibleAsync(fixture.SuspendedOrg, "PublishSupplierListing", default));
        Assert.False(await eligibility.IsEligibleAsync(fixture.SupplierOrg, "CreatePurchaseRequirement", default));
    }

    [Fact]
    public async Task InventoryAndListingChangesRequireAnOrganizationRole()
    {
        using var scope = fixture.Factory.Services.CreateScope();
        var inventory = scope.ServiceProvider.GetRequiredService<InventoryService>();
        var listings = scope.ServiceProvider.GetRequiredService<ListingService>();
        var lot = await AddLotAsync(scope.ServiceProvider.GetRequiredService<AgriTradeDbContext>(), 1000);
        var damage = new InventoryMutationRequest { Quantity = 100 };
        var reserve = new InventoryReservationRequest { Quantity = 1 };

        foreach (var actor in new[] { fixture.OutsiderId, fixture.PlainMemberId })
        {
            await Assert.ThrowsAsync<InventoryForbiddenException>(() => inventory.AdjustAsync(fixture.SupplierOrg, lot, actor, "Damage", damage, "test", default));
            await Assert.ThrowsAsync<InventoryForbiddenException>(() => inventory.ReserveAsync(fixture.SupplierOrg, lot, actor, reserve, "test", default));
            await Assert.ThrowsAsync<ListingForbiddenException>(() => listings.PauseAsync(fixture.SupplierOrg, fixture.Listings["PublicB"], actor, null, "test", default));
        }

        var result = await inventory.AdjustAsync(fixture.SupplierOrg, lot, fixture.OwnerId, "Damage", damage, "test", default);
        Assert.Equal((1000m, 100m, 900m), (result.PhysicalQuantity, result.DamagedQuantity, result.AvailableQuantity));
    }

    [Fact]
    public async Task ConcurrentServiceReservationsCannotOverAllocate()
    {
        Guid lot;
        using (var scope = fixture.Factory.Services.CreateScope())
            lot = await AddLotAsync(scope.ServiceProvider.GetRequiredService<AgriTradeDbContext>(), 1000);

        async Task<bool> ReserveAsync()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            try
            {
                await scope.ServiceProvider.GetRequiredService<InventoryService>()
                    .ReserveAsync(fixture.SupplierOrg, lot, fixture.OwnerId, new InventoryReservationRequest { Quantity = 800 }, "test", default);
                return true;
            }
            catch (Exception exception) when (exception is InventoryConflictException or InventoryValidationException) { return false; }
        }

        var results = await Task.WhenAll(ReserveAsync(), ReserveAsync());

        Assert.Single(results, succeeded => succeeded);
    }

    private async Task<Guid> AddLotAsync(AgriTradeDbContext db, decimal quantity)
    {
        var warehouse = new Warehouse { Reference = $"WH-{Guid.NewGuid():N}"[..20], OrganizationId = fixture.SupplierOrg, Name = "Fictional store" };
        var lot = new InventoryLot
        {
            Reference = $"LOT-{Guid.NewGuid():N}"[..20], OrganizationId = fixture.SupplierOrg, ProductVariantId = fixture.VariantId, Warehouse = warehouse,
            StockUnitId = MarketplaceFixture.Kg, PhysicalQuantity = quantity, AvailableQuantity = quantity, QualityStatus = LotQualityStatus.Released,
            ReceiptDate = new DateOnly(2026, 1, 1), CreatedByUserId = fixture.OwnerId
        };
        db.InventoryLots.Add(lot);
        await db.SaveChangesAsync();
        return lot.Id;
    }
}
