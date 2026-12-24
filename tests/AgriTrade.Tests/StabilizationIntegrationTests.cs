using System.Buffers.Binary;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Development;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Application;
using AgriTrade.Api.Inventory.Contracts;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Listings.Contracts;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Marketplace.Application;
using AgriTrade.Api.Marketplace.Contracts;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification;
using AgriTrade.Api.Verification.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace AgriTrade.Tests;

[Collection("postgres")]
public sealed class StabilizationIntegrationTests(MarketplaceFixture fixture) : IClassFixture<MarketplaceFixture>
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task QualityReleaseRequiresARoleAValidTransitionAndEvidence()
    {
        var lot = await LotAsync(100, LotQualityStatus.PendingReview);
        var sales = await MemberAsync("SalesManager");
        var reviewer = await MemberAsync("QualityManager");
        var release = new QualityDecisionRequest { Status = "Released", Reason = "Visual check against the receipt" };

        foreach (var actor in new[] { fixture.OutsiderId, fixture.PlainMemberId, sales })
            await Assert.ThrowsAsync<InventoryForbiddenException>(() => DecideAsync(lot, actor, release));

        var first = await DecideAsync(lot, reviewer, release);
        Assert.Equal(("PendingReview", "Released", reviewer), (first.PreviousStatus, first.NewStatus, first.ReviewerUserId));
        await DecideAsync(lot, reviewer, new QualityDecisionRequest { Status = "Quarantined", Reason = "Damp bags" });
        await Assert.ThrowsAsync<InventoryValidationException>(() => DecideAsync(lot, reviewer, release));
        await DecideAsync(lot, reviewer, new QualityDecisionRequest { Status = "Released", Reason = "Re-inspected", EvidenceReference = "NOTE-1" });
        await DecideAsync(lot, reviewer, new QualityDecisionRequest { Status = "Rejected", Reason = "Failed re-check" });
        await Assert.ThrowsAsync<InventoryConflictException>(() => DecideAsync(lot, reviewer, release));

        var expired = await LotAsync(10, LotQualityStatus.PendingReview, expiry: Today);
        await Assert.ThrowsAsync<InventoryConflictException>(() => DecideAsync(expired, reviewer, release));

        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var db = Db(scope);
        Assert.Equal(4, await db.InventoryQualityReviews.CountAsync(item => item.InventoryLotId == lot));
        Assert.Equal(4, await db.AuditEvents.CountAsync(item => item.EventType == "InventoryQualityDecision" && item.EntityId == lot.ToString()));
    }

    [Fact]
    public async Task QualityReleaseEndpointRequiresMfaAntiforgeryAndOwnership()
    {
        var lot = await LotAsync(100, LotQualityStatus.PendingReview);
        var path = $"/api/v1/inventory/lots/{lot}/quality-reviews?organizationId={fixture.SupplierOrg}";
        var body = new { status = "Released", reason = "Checked" };

        var withoutMfa = await fixture.SignedInClientAsync("owner@example.test");
        var forbidden = await withoutMfa.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("application/problem+json", forbidden.Content.Headers.ContentType?.MediaType);

        var client = await MfaClientAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync($"/api/v1/inventory/lots/{lot}/quality-reviews?organizationId={fixture.DemoOrg}", body)).StatusCode);
        var token = client.DefaultRequestHeaders.GetValues("X-XSRF-TOKEN").Single();
        client.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(path, body)).StatusCode);
        client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", token);
        var decided = await client.PostAsJsonAsync(path, body);
        Assert.True(decided.IsSuccessStatusCode, await decided.Content.ReadAsStringAsync());
        var history = await client.GetFromJsonAsync<JsonElement>(path);
        Assert.Equal(1, history.GetProperty("items").GetArrayLength());

        var listing = await InStockListingAsync();
        var allocation = $"/api/v1/listings/{listing}/allocations/{lot}?organizationId={fixture.SupplierOrg}";
        Assert.Equal(HttpStatusCode.Forbidden, (await withoutMfa.PutAsJsonAsync(allocation, new { quantity = 50 })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(allocation, new { quantity = 50 })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(allocation, new { quantity = 101 })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(allocation)).StatusCode);
    }

    [Fact]
    public async Task MfaEvidenceSurvivesRevalidationButEndsWithTheSecurityStamp()
    {
        var client = await MfaClientAsync();
        var lot = await LotAsync(10);
        var path = $"/api/v1/inventory/lots/{lot}/quality-reviews?organizationId={fixture.SupplierOrg}";
        for (var request = 0; request < 3; request++)
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);

        var session = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/session");
        await InScopeAsync(async services =>
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var user = (await users.FindByIdAsync(session.GetProperty("userId").GetString()!))!;
            return await users.UpdateSecurityStampAsync(user);
        });
        Assert.NotEqual(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task AllocationRejectsForeignMismatchedExpiredAndUnreleasedStock()
    {
        var listing = await InStockListingAsync();
        var madeToOrder = fixture.Listings["PublicA"];

        await Assert.ThrowsAsync<ListingNotFoundException>(async () => await AllocateAsync(listing, await LotAsync(100, organization: fixture.DemoOrg), 10));
        await Assert.ThrowsAsync<ListingValidationException>(async () => await AllocateAsync(listing, await LotAsync(100, variant: await VariantAsync()), 10));
        await Assert.ThrowsAsync<ListingConflictException>(async () => await AllocateAsync(listing, await LotAsync(100, expiry: Today), 10));
        foreach (var status in new[] { LotQualityStatus.PendingReview, LotQualityStatus.Quarantined, LotQualityStatus.Rejected, LotQualityStatus.Expired })
            await Assert.ThrowsAsync<ListingConflictException>(async () => await AllocateAsync(listing, await LotAsync(100, status), 10));
        await Assert.ThrowsAsync<ListingValidationException>(async () => await AllocateAsync(madeToOrder, await LotAsync(100), 10));
        var lot = await LotAsync(100);
        await Assert.ThrowsAsync<ListingForbiddenException>(() => AllocateAsync(listing, lot, 10, fixture.PlainMemberId));
    }

    [Fact]
    public async Task OnePhysicalQuantityCannotBackTwoListingsOrAReservation()
    {
        var lot = await LotAsync(100);
        var first = await InStockListingAsync();
        var second = await InStockListingAsync();

        await AllocateAsync(first, lot, 70);
        await Assert.ThrowsAsync<ListingConflictException>(() => AllocateAsync(second, lot, 31));
        await AllocateAsync(second, lot, 30);
        await AllocateAsync(first, lot, 60);

        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var inventory = scope.ServiceProvider.GetRequiredService<InventoryService>();
        await Assert.ThrowsAsync<InventoryConflictException>(() => inventory.ReserveAsync(fixture.SupplierOrg, lot, fixture.OwnerId, new InventoryReservationRequest { Quantity = 11 }, "test", default));
        await inventory.ReserveAsync(fixture.SupplierOrg, lot, fixture.OwnerId, new InventoryReservationRequest { Quantity = 10 }, "test", default);
    }

    [Fact]
    public async Task ConcurrentAllocationsCannotOverAllocate()
    {
        var lot = await LotAsync(1000);
        var listings = new[] { await InStockListingAsync(), await InStockListingAsync() };

        var results = await Task.WhenAll(listings.Select(async listing =>
        {
            try { await AllocateAsync(listing, lot, 800); return true; }
            catch (ListingConflictException) { return false; }
        }));

        Assert.Single(results, succeeded => succeeded);
        Assert.Equal(800m, await AllocatedAsync(lot));
    }

    [Fact]
    public async Task TheDatabaseItselfRejectsOverAllocationAndNegativeInventory()
    {
        var lot = await LotAsync(50);
        var listing = await InStockListingAsync();
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var db = Db(scope);

        db.ListingLotAllocations.Add(new ListingLotAllocation { ListingId = listing, InventoryLotId = lot, AllocatedQuantity = 51, UnitOfMeasureId = MarketplaceFixture.Kg });
        var overAllocation = await Assert.ThrowsAnyAsync<Exception>(() => db.SaveChangesAsync());
        Assert.Equal("23514", Postgres(overAllocation).SqlState);

        var negative = await Assert.ThrowsAnyAsync<Exception>(() => db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE inventory.inventory_lots SET \"AvailableQuantity\" = -1, \"PhysicalQuantity\" = -1 WHERE \"Id\" = {lot}"));
        Assert.Equal("23514", Postgres(negative).SqlState);

        var inventory = scope.ServiceProvider.GetRequiredService<InventoryService>();
        foreach (var movement in new[] { "AdjustmentDecrease", "Damage", "Quarantine" })
            await Assert.ThrowsAsync<InventoryConflictException>(() => inventory.AdjustAsync(fixture.SupplierOrg, lot, fixture.OwnerId, movement, new InventoryMutationRequest { Quantity = 51 }, "test", default));
    }

    [Fact]
    public async Task InStockPublicationAndVisibilityFollowSellableStock()
    {
        var listing = await InStockListingAsync(moq: 20, status: "Draft");
        var lot = await LotAsync(100, LotQualityStatus.PendingReview);
        await Assert.ThrowsAsync<ListingValidationException>(() => PublishAsync(listing));

        await DecideAsync(lot, fixture.OwnerId, new QualityDecisionRequest { Status = "Released", Reason = "Checked" });
        await AllocateAsync(listing, lot, 10);
        await Assert.ThrowsAsync<ListingValidationException>(() => PublishAsync(listing));
        await AllocateAsync(listing, lot, 40);
        await PublishAsync(listing);
        Assert.True(await VisibleAsync(listing));

        await AdjustAsync(lot, "Damage", 70);
        Assert.Equal(30m, await AllocatedAsync(lot));
        Assert.True(await VisibleAsync(listing));
        await AdjustAsync(lot, "Quarantine", 15);
        Assert.False(await VisibleAsync(listing));
        await AdjustAsync(lot, "QuarantineRelease", 15);
        Assert.False(await VisibleAsync(listing));

        await AllocateAsync(listing, lot, 30);
        Assert.True(await VisibleAsync(listing));
        await SetExpiryAsync(lot, Today);
        Assert.False(await VisibleAsync(listing));
        await SetExpiryAsync(lot, Today.AddDays(30));
        Assert.True(await VisibleAsync(listing));

        await DecideAsync(lot, fixture.OwnerId, new QualityDecisionRequest { Status = "Quarantined", Reason = "Complaint" });
        Assert.Equal(0m, await AllocatedAsync(lot));
        Assert.False(await VisibleAsync(listing));
    }

    [Fact]
    public async Task SupplierSuspensionHidesListingsAndBlocksPublication()
    {
        var organization = await SupplierAsync("Soon Suspended", demonstration: false);
        var listing = await InStockListingAsync(organization: organization);
        var draft = await InStockListingAsync(organization: organization, status: "Draft");
        var lot = await LotAsync(100, organization: organization);
        await AllocateAsync(listing, lot, 40, organization: organization);
        await AllocateAsync(draft, lot, 40, organization: organization);
        Assert.True(await VisibleAsync(listing));

        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var db = Db(scope);
            db.VerificationApplications.Add(new VerificationApplication { Reference = $"VER-{Guid.NewGuid():N}"[..20], OrganizationId = organization, SubmittedByUserId = fixture.OwnerId, Status = "Suspended", DecisionAtUtc = DateTimeOffset.UtcNow.AddMinutes(1) });
            await db.SaveChangesAsync();
        }

        Assert.False(await VisibleAsync(listing));
        await Assert.ThrowsAsync<ListingValidationException>(() => PublishAsync(draft, organization));
    }

    [Fact]
    public async Task DemonstrationEligibilityIsLabelledAndRestrictedToDevelopment()
    {
        var organization = await SupplierAsync("Demo Labelled", demonstration: true);
        var listing = await InStockListingAsync(organization: organization);
        await AllocateAsync(listing, await LotAsync(100, organization: organization), 40, organization: organization);
        Assert.False(await VisibleAsync(listing));

        var enabled = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Marketplace:AllowDemonstrationEligibility"] = "true" }).Build();
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var db = Db(scope);

        var development = new TradingEligibilityService(db, enabled, new HostEnvironment(Environments.Development));
        var card = Assert.Single(await new MarketplaceSearchService(db, development).CardsAsync([listing], false, default));
        Assert.True(card.IsDemonstration);
        var genuine = Assert.Single(await new MarketplaceSearchService(db, development).CardsAsync([fixture.Listings["PublicA"]], false, default));
        Assert.False(genuine.IsDemonstration);

        foreach (var name in new[] { Environments.Production, Environments.Staging })
        {
            var environment = new HostEnvironment(name);
            Assert.Empty(await new MarketplaceSearchService(db, new TradingEligibilityService(db, enabled, environment)).CardsAsync([listing], false, default));
            Assert.Throws<InvalidOperationException>(() => DemonstrationEligibilityGuard.Validate(enabled, environment));
        }
        DemonstrationEligibilityGuard.Validate(enabled, new HostEnvironment(Environments.Development));
    }

    [Fact]
    public async Task DemoDataSeedsRepeatablyShowsOnlyInDevelopmentOptInAndRemovesCleanly()
    {
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
            await Assert.ThrowsAsync<InvalidOperationException>(() => DemoData.SeedAsync(scope.ServiceProvider));

        using var factory = fixture.Factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Marketplace:AllowDemonstrationEligibility", "true");
            builder.UseSetting("DemoData:Password", MarketplaceFixture.Password);
        });
        await using var enabled = factory.Services.CreateAsyncScope();
        var db = Db(enabled);
        var before = (await db.Organizations.CountAsync(), await db.Users.CountAsync(), await db.SupplierListings.CountAsync(), await db.InventoryLots.CountAsync(), await db.AttributeDefinitions.CountAsync());

        await DemoData.SeedAsync(enabled.ServiceProvider);
        Assert.Contains("already present", await DemoData.SeedAsync(enabled.ServiceProvider));
        var client = factory.CreateClient();
        var found = (await client.GetFromJsonAsync<ListingSearchResponse>("/api/v1/marketplace/listings?q=PRD-DEMO-TURMERIC"))!;
        Assert.Equal(["LST-DEMO-MTO", "LST-DEMO-STOCK"], found.Items.Select(item => item.Reference).Order());
        Assert.All(found.Items, item => Assert.True(item.IsDemonstration));
        Assert.Empty((await fixture.Factory.CreateClient().GetFromJsonAsync<ListingSearchResponse>("/api/v1/marketplace/listings?q=PRD-DEMO-TURMERIC"))!.Items);

        await DemoData.RemoveAsync(enabled.ServiceProvider);
        Assert.Equal(before, (await db.Organizations.CountAsync(), await db.Users.CountAsync(), await db.SupplierListings.CountAsync(), await db.InventoryLots.CountAsync(), await db.AttributeDefinitions.CountAsync()));
    }

    [Fact]
    public async Task SavedSuppliersPersistPerUserAndRequireAuthentication()
    {
        var path = $"/api/v1/marketplace/saved/suppliers/{fixture.SupplierOrg}";
        var anonymous = fixture.Factory.CreateClient();
        Assert.NotEqual(HttpStatusCode.OK, (await anonymous.GetAsync("/api/v1/marketplace/saved/suppliers")).StatusCode);

        var owner = await fixture.SignedInClientAsync("owner@example.test");
        var other = await fixture.SignedInClientAsync("outsider@example.test");
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsync(path, null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsync(path, null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.PutAsync($"/api/v1/marketplace/saved/suppliers/{fixture.DemoOrg}", null)).StatusCode);

        var again = await fixture.SignedInClientAsync("owner@example.test");
        Assert.Equal(fixture.SupplierOrg, Assert.Single((await again.GetFromJsonAsync<List<SavedSupplierView>>("/api/v1/marketplace/saved/suppliers"))!).SupplierId);
        Assert.Empty((await other.GetFromJsonAsync<List<SavedSupplierView>>("/api/v1/marketplace/saved/suppliers"))!);
        Assert.Equal(HttpStatusCode.NoContent, (await other.DeleteAsync(path)).StatusCode);
        Assert.Single((await owner.GetFromJsonAsync<List<SavedSupplierView>>("/api/v1/marketplace/saved/suppliers"))!);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.DeleteAsync(path)).StatusCode);
        Assert.Empty((await owner.GetFromJsonAsync<List<SavedSupplierView>>("/api/v1/marketplace/saved/suppliers"))!);
    }

    [Fact]
    public async Task AttributeMarketQuantityCurrencyAndDateFilters()
    {
        var a = fixture.Listings["PublicA"];
        var b = fixture.Listings["PublicB"];
        var c = fixture.Listings["PublicC"];
        Guid curcumin, grade, processing, bold;
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var db = Db(scope);
            var definitions = new[]
            {
                new AttributeDefinition { Code = "CURCUMIN_PCT", DisplayName = "Curcumin content (%)", DataType = "Decimal", IsFilterable = true, MinimumValue = 0, MaximumValue = 100 },
                new AttributeDefinition { Code = "PEPPER_GRADE", DisplayName = "Black pepper grade", DataType = "SingleSelection", IsFilterable = true },
                new AttributeDefinition { Code = "PROCESSING_METHOD", DisplayName = "Processing method", DataType = "Text", IsFilterable = true }
            };
            db.AttributeDefinitions.AddRange(definitions);
            (curcumin, grade, processing) = (definitions[0].Id, definitions[1].Id, definitions[2].Id);
            var option = new AttributeOption { AttributeDefinitionId = grade, Code = "TGEB", DisplayName = "Tellicherry Garbled Extra Bold" };
            db.AttributeOptions.Add(option);
            bold = option.Id;
            // Catalog-level value applies to every listing of the variant unless the listing declares its own.
            var variant = await db.ProductVariants.SingleAsync(item => item.Id == fixture.VariantId);
            db.ProductAttributeValues.Add(new ProductAttributeValue { ProductId = variant.ProductId, AttributeDefinitionId = curcumin, DecimalValue = 2m });
            await db.SaveChangesAsync();

            var supply = scope.ServiceProvider.GetRequiredService<ListingSupplyService>();
            Task Set(Guid listing, Guid attribute, SetSpecificationRequest value) => supply.SetSpecificationAsync(fixture.SupplierOrg, listing, attribute, fixture.OwnerId, value, "test", default);
            await Set(a, curcumin, new() { DecimalValue = 5.5m });
            await Set(b, curcumin, new() { DecimalValue = 3m });
            await Set(a, grade, new() { OptionId = bold });
            await Set(b, processing, new() { TextValue = "Sun dried" });
            await Assert.ThrowsAsync<ListingValidationException>(() => Set(c, curcumin, new() { DecimalValue = 101m }));
            await Assert.ThrowsAsync<ListingValidationException>(() => Set(c, grade, new() { OptionId = Guid.NewGuid() }));
            await supply.SetMarketAsync(fixture.SupplierOrg, c, "ae", fixture.OwnerId, new SetMarketRequest { InternationalAvailable = true, SupportedCurrencyCode = "USD" }, "test", default);
        }

        var client = fixture.Factory.CreateClient();
        async Task<List<Guid>> Find(string query)
        {
            var response = await client.GetAsync($"/api/v1/marketplace/listings?pageSize=50&{query}");
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
            return (await response.Content.ReadFromJsonAsync<ListingSearchResponse>())!.Items.Select(item => item.Id).ToList();
        }

        Assert.Equal([a], await Find("spec=CURCUMIN_PCT:5.."));
        Assert.Equal(new[] { a, b }.Order(), (await Find("spec=curcumin_pct:3..6")).Order());
        Assert.DoesNotContain(a, await Find("spec=CURCUMIN_PCT:..2"));
        Assert.Contains(c, await Find("spec=CURCUMIN_PCT:..2"));
        Assert.Equal([a], await Find("spec=PEPPER_GRADE:TGEB&spec=CURCUMIN_PCT:5..6"));
        Assert.Equal([b], await Find("processingMethod=sun%20dried"));
        Assert.Equal([c], await Find("market=AE"));
        Assert.Equal([c], await Find("currency=USD"));
        Assert.DoesNotContain(c, await Find($"quantity=100&unitId={MarketplaceFixture.Kg}"));
        Assert.Contains(a, await Find($"quantity=0.1&unitId={MarketplaceFixture.MetricTon}"));
        Assert.Equal(new[] { a, b }.Order(), (await Find("publishedFrom=2026-01-19&publishedTo=2026-01-19")).Order().Intersect(new[] { a, b }.Order()));
        Assert.DoesNotContain(c, await Find("publishedFrom=2026-01-19"));
        Assert.Contains(c, await Find($"updatedFrom={Today:yyyy-MM-dd}"));
        Assert.Empty(await Find($"updatedTo=2020-01-01"));
        Assert.Contains(a, await Find("q=PRD-T1"));
        Assert.Empty(await Find("q=PRD-NOPE"));

        foreach (var invalid in new[] { "spec=UNKNOWN:1", "spec=CURCUMIN_PCT:abc", "spec=CURCUMIN_PCT", "quantity=1", "publishedFrom=2026-02-01&publishedTo=2026-01-01" })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync($"/api/v1/marketplace/listings?{invalid}")).StatusCode);

        var options = (await client.GetFromJsonAsync<FilterOptions>("/api/v1/marketplace/filters"))!;
        Assert.Contains(options.Attributes, item => item.Code == "PEPPER_GRADE" && item.Options.Contains("Tellicherry Garbled Extra Bold"));
        Assert.Contains("AE", options.Markets);
    }

    private sealed class HostEnvironment(string name) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "test";
        public string ContentRootPath { get; set; } = "";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }

    private static AgriTradeDbContext Db(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<AgriTradeDbContext>();

    private static PostgresException Postgres(Exception exception)
        => exception as PostgresException ?? Postgres(exception.InnerException ?? throw new InvalidOperationException("Not a PostgreSQL error.", exception));

    private async Task<T> InScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider);
    }

    private Task<QualityReviewResponse> DecideAsync(Guid lot, Guid actor, QualityDecisionRequest request)
        => InScopeAsync(services => services.GetRequiredService<LotQualityService>().DecideAsync(fixture.SupplierOrg, lot, actor, request, "test", default));

    private Task<AllocationResponse> AllocateAsync(Guid listing, Guid lot, decimal quantity, Guid? actor = null, Guid? organization = null)
        => InScopeAsync(services => services.GetRequiredService<ListingSupplyService>()
            .SetAllocationAsync(organization ?? fixture.SupplierOrg, listing, lot, actor ?? fixture.OwnerId, new SetAllocationRequest { Quantity = quantity }, "test", default));

    private Task<SupplierListing> PublishAsync(Guid listing, Guid? organization = null)
        => InScopeAsync(services => services.GetRequiredService<ListingService>().PublishAsync(organization ?? fixture.SupplierOrg, listing, fixture.OwnerId, null, "test", default));

    private Task<InventoryLotResponse> AdjustAsync(Guid lot, string movement, decimal quantity)
        => InScopeAsync(services => services.GetRequiredService<InventoryService>()
            .AdjustAsync(fixture.SupplierOrg, lot, fixture.OwnerId, movement, new InventoryMutationRequest { Quantity = quantity }, "test", default));

    private Task<decimal> AllocatedAsync(Guid lot)
        => InScopeAsync(services => LotAllocations.ActiveTotalAsync(services.GetRequiredService<AgriTradeDbContext>(), lot, default));

    private Task<bool> VisibleAsync(Guid listing)
        => InScopeAsync(services => services.GetRequiredService<MarketplaceSearchService>().VisibleListings(false).AnyAsync(item => item.Id == listing));

    private Task<int> SetExpiryAsync(Guid lot, DateOnly expiry)
        => InScopeAsync(services => services.GetRequiredService<AgriTradeDbContext>().InventoryLots.Where(item => item.Id == lot)
            .ExecuteUpdateAsync(set => set.SetProperty(item => item.ExpiryDate, expiry)));

    private Task<Guid> LotAsync(decimal quantity, string status = LotQualityStatus.Released, DateOnly? expiry = null, Guid? organization = null, Guid? variant = null)
        => InScopeAsync(async services =>
        {
            var db = services.GetRequiredService<AgriTradeDbContext>();
            var owner = organization ?? fixture.SupplierOrg;
            var warehouse = new Warehouse { Reference = $"WH-{Guid.NewGuid():N}"[..24], OrganizationId = owner, Name = "Fictional store" };
            var lot = new InventoryLot
            {
                Reference = $"LOT-{Guid.NewGuid():N}"[..24], OrganizationId = owner, ProductVariantId = variant ?? fixture.VariantId, Warehouse = warehouse,
                StockUnitId = MarketplaceFixture.Kg, PhysicalQuantity = quantity, AvailableQuantity = quantity, QualityStatus = status,
                ExpiryDate = expiry, ReceiptDate = new DateOnly(2026, 1, 1), CreatedByUserId = fixture.OwnerId
            };
            db.InventoryLots.Add(lot);
            await db.SaveChangesAsync();
            return lot.Id;
        });

    private Task<Guid> VariantAsync()
        => InScopeAsync(async services =>
        {
            var db = services.GetRequiredService<AgriTradeDbContext>();
            var product = await db.ProductVariants.Where(item => item.Id == fixture.VariantId).Select(item => item.ProductId).SingleAsync();
            var variant = new ProductVariant { ProductId = product, Reference = $"VAR-{Guid.NewGuid():N}"[..20], Name = "Other", Status = "Active" };
            db.ProductVariants.Add(variant);
            await db.SaveChangesAsync();
            return variant.Id;
        });

    private Task<Guid> InStockListingAsync(decimal moq = 1, string status = "Active", Guid? organization = null)
        => InScopeAsync(async services =>
        {
            var db = services.GetRequiredService<AgriTradeDbContext>();
            var listing = new SupplierListing
            {
                Reference = $"LST-{Guid.NewGuid():N}"[..24], OrganizationId = organization ?? fixture.SupplierOrg, ProductVariantId = fixture.VariantId,
                Title = "Stocked lot listing", OriginCountry = "LK", MinimumOrderQuantity = moq, UnitOfMeasureId = MarketplaceFixture.Kg, ListingMode = "InStock",
                ListingVisibility = "Public", Status = status, PublishedAtUtc = status == "Active" ? DateTimeOffset.UtcNow : null, CreatedByUserId = fixture.OwnerId
            };
            db.SupplierListings.Add(listing);
            db.ListingPriceTiers.Add(new ListingPriceTier { ListingId = listing.Id, CurrencyCode = "INR", UnitPrice = 10, MinimumQuantity = moq, PriceVisibility = "Public", EffectiveFrom = new DateOnly(2026, 1, 1) });
            await db.SaveChangesAsync();
            return listing.Id;
        });

    private Task<Guid> SupplierAsync(string name, bool demonstration)
        => InScopeAsync(async services =>
        {
            var db = services.GetRequiredService<AgriTradeDbContext>();
            var id = MarketplaceFixture.AddOrganization(db, name, demonstration, fixture.OwnerId);
            await db.SaveChangesAsync();
            return id;
        });

    private Task<Guid> MemberAsync(string role)
        => InScopeAsync(async services =>
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var email = $"{Guid.NewGuid():N}@example.test";
            var user = new ApplicationUser { Id = Guid.CreateVersion7(), UserName = email, Email = email, EmailConfirmed = true, FirstName = "Test", LastName = role };
            Assert.True((await users.CreateAsync(user, MarketplaceFixture.Password)).Succeeded);
            var db = services.GetRequiredService<AgriTradeDbContext>();
            var member = new OrganizationMember { OrganizationId = fixture.SupplierOrg, UserId = user.Id };
            db.OrganizationMembers.Add(member);
            db.OrganizationMemberRoles.Add(new OrganizationMemberRole { OrganizationMemberId = member.Id, Role = role });
            await db.SaveChangesAsync();
            return user.Id;
        });

    private async Task<HttpClient> MfaClientAsync()
    {
        var userId = await MemberAsync("OrganizationAdministrator");
        var (email, key) = await InScopeAsync(async services =>
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var user = (await users.FindByIdAsync(userId.ToString()))!;
            await users.ResetAuthenticatorKeyAsync(user);
            await users.SetTwoFactorEnabledAsync(user, true);
            return (user.Email!, (await users.GetAuthenticatorKeyAsync(user))!);
        });

        var client = fixture.Factory.CreateClient();
        async Task RefreshTokenAsync()
        {
            var token = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/csrf");
            client.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
            client.DefaultRequestHeaders.Add("X-XSRF-TOKEN", token.GetProperty("requestToken").GetString());
        }
        await RefreshTokenAsync();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest { Email = email, Password = MarketplaceFixture.Password });
        Assert.Equal(HttpStatusCode.Accepted, login.StatusCode);
        await RefreshTokenAsync();
        var second = await client.PostAsJsonAsync("/api/v1/auth/login/mfa", new { code = Totp(key) });
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        await RefreshTokenAsync();
        return client;
    }

    private static string Totp(string base32)
    {
        var bytes = new List<byte>();
        int buffer = 0, bits = 0;
        foreach (var character in base32.TrimEnd('=').ToUpperInvariant())
        {
            buffer = (buffer << 5) | "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(character);
            if ((bits += 5) >= 8) bytes.Add((byte)(buffer >> (bits -= 8)));
        }
        var counter = new byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30);
        var hash = HMACSHA1.HashData(bytes.ToArray(), counter);
        var offset = hash[^1] & 0x0F;
        return ((BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(offset)) & 0x7FFFFFFF) % 1_000_000).ToString("D6");
    }
}
