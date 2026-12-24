using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Marketplace.Application;
using AgriTrade.Api.Marketplace.Contracts;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification;
using AgriTrade.Api.Verification.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Xunit.Abstractions;

namespace AgriTrade.Tests;

public sealed class BenchmarkFactAttribute : FactAttribute
{
    public BenchmarkFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("AGRITRADE_BENCH") is null)
            Skip = "Opt-in: set AGRITRADE_BENCH=10000,100000 (and optionally AGRITRADE_BENCH_OUT=<directory>).";
    }
}

/// <summary>Measures marketplace queries against a throwaway database filled with synthetic records.</summary>
public sealed class MarketplaceBenchmark(ITestOutputHelper output)
{
    private const int Suppliers = 200;
    private const int Products = 500;

    [BenchmarkFact]
    public async Task SearchBaseline()
    {
        var directory = Environment.GetEnvironmentVariable("AGRITRADE_BENCH_OUT") ?? Path.GetTempPath();
        foreach (var size in Environment.GetEnvironmentVariable("AGRITRADE_BENCH")!.Split(',').Select(int.Parse))
            await RunAsync(size, directory);
    }

    private async Task RunAsync(int size, string directory)
    {
        var server = Environment.GetEnvironmentVariable("AGRITRADE_TEST_PG") ?? "Host=localhost;Port=5432;Username=postgres;SSL Mode=Disable";
        var name = $"agritrade_bench_{Guid.NewGuid():N}";
        await ExecuteAsync(server, "postgres", $"CREATE DATABASE {name}");
        try
        {
            var connection = new NpgsqlConnectionStringBuilder(server) { Database = name, CommandTimeout = 600 }.ConnectionString;
            var recorder = new Recorder();
            var options = new DbContextOptionsBuilder<AgriTradeDbContext>().UseNpgsql(connection).AddInterceptors(recorder).Options;
            var categoryId = await SeedAsync(options, size);

            var report = new StringBuilder();
            var plans = new StringBuilder();
            await using var db = new AgriTradeDbContext(options);
            var version = await db.Database.SqlQueryRaw<string>("SELECT version() AS \"Value\"").SingleAsync();
            var bytes = await db.Database.SqlQueryRaw<long>("SELECT pg_database_size(current_database()) AS \"Value\"").SingleAsync();
            report.AppendLine($"## {size:N0} synthetic listings").AppendLine()
                .AppendLine($"Database size {bytes / 1048576} MB. {version}. {Environment.ProcessorCount} logical processors. Sequential requests (concurrency 1).").AppendLine()
                .AppendLine("| Scenario | Results | Queries | Samples | P50 ms | P95 ms | P99 ms | Target P95 ms | Main query buffers (hit/read) | Indexes in main plan |")
                .AppendLine("|---|---|---|---|---|---|---|---|---|---|");

            var configuration = new ConfigurationBuilder().Build();
            var environment = new Environment_();
            var search = new MarketplaceSearchService(db, new TradingEligibilityService(db, configuration, environment));

            ListingSearchCriteria Criteria(Action<ListingSearchCriteria>? change = null)
            {
                var criteria = new ListingSearchCriteria();
                change?.Invoke(criteria);
                return criteria;
            }
            async Task<int> Listings(ListingSearchCriteria criteria, string? cursor = null, bool facets = false)
                => (await search.SearchAsync(criteria, new ListingSearchRequest { Cursor = cursor, IncludeFacets = facets }, false, default)).Items.Count;

            var newest = Criteria(c => c.Sort = "newest");
            string? deep = null;
            for (var page = 0; page < 50; page++)
                deep = (await search.SearchAsync(newest, new ListingSearchRequest { Cursor = deep }, false, default)).NextCursor;

            var scenarios = new (string Name, int Target, Func<Task<int>> Run)[]
            {
                ("Exact listing reference", 150, () => Listings(Criteria(c => c.Q = $"LST-SYN-{size / 2:D7}"))),
                ("Exact product reference", 150, () => Listings(Criteria(c => c.Q = "PRD-SYN-00042"))),
                ("Product name (selective)", 750, () => Listings(Criteria(c => c.Q = "Commodity 00042"))),
                ("Product name (broad)", 750, () => Listings(Criteria(c => c.Q = "turmeric"))),
                ("Alias", 750, () => Listings(Criteria(c => c.Q = "alias00042word"))),
                ("Category + origin", 750, () => Listings(Criteria(c => { c.CategoryId = categoryId; c.OriginCountry = "LK"; }))),
                ("Typed attribute", 750, () => Listings(Criteria(c => c.Spec = ["CURCUMIN_PCT:5.."]))),
                ("Target market", 750, () => Listings(Criteria(c => c.Market = "AE"))),
                ("Combined filters", 750, () => Listings(Criteria(c =>
                {
                    c.CategoryId = categoryId; c.OriginCountry = "IN"; c.Market = "IN"; c.Spec = ["CURCUMIN_PCT:3.."]; c.Currency = "INR";
                    c.UnitId = MarketplaceFixture.Kg; c.Quantity = 50; c.ListingMode = "MadeToOrder";
                }))),
                ("Browse newest, page 1", 300, () => Listings(newest)),
                ("Browse newest, cursor page 51", 300, () => Listings(newest, deep)),
                ("Browse with facets", 750, () => Listings(newest, facets: true)),
                ("Global search", 1000, async () => (await search.GlobalAsync("turmeric", null, default)).Items.Count)
            };

            foreach (var (scenario, target, run) in scenarios)
            {
                await run();
                recorder.Commands.Clear();
                var results = await run();
                var commands = recorder.Commands.ToList();

                var samples = new List<double>();
                var total = Stopwatch.StartNew();
                while (samples.Count < 100 && (samples.Count < 20 || total.Elapsed < TimeSpan.FromSeconds(30)))
                {
                    var watch = Stopwatch.StartNew();
                    await run();
                    samples.Add(watch.Elapsed.TotalMilliseconds);
                }
                samples.Sort();
                double At(double percentile) => samples[(int)Math.Ceiling(percentile * samples.Count) - 1];

                var main = commands.First(command => command.Sql.Contains("supplier_listings"));
                var plan = await ExplainAsync(connection, main);
                plans.AppendLine($"=== {scenario} ({size:N0}) ===").AppendLine(main.Sql).AppendLine().AppendLine(plan).AppendLine();
                var buffers = Regex.Match(plan, @"Buffers: shared(?: hit=(\d+))?(?: read=(\d+))?");
                var indexes = Regex.Matches(plan, @"(?:Index(?: Only)? Scan(?: Backward)? using|Bitmap Index Scan on) ""?(\w+)""?").Select(m => m.Groups[1].Value).Distinct();
                report.AppendLine($"| {scenario} | {results} | {commands.Count} | {samples.Count} | {At(.5):F1} | {At(.95):F1} | {At(.99):F1} | {target} | {(buffers.Groups[1].Success ? buffers.Groups[1].Value : "0")}/{(buffers.Groups[2].Success ? buffers.Groups[2].Value : "0")} | {string.Join(", ", indexes)} |");
                output.WriteLine($"{size} {scenario}: p95 {At(.95):F1} ms");
            }

            await File.WriteAllTextAsync(Path.Combine(directory, $"benchmark-{size}.md"), report.ToString());
            await File.WriteAllTextAsync(Path.Combine(directory, $"plans-{size}.txt"), plans.ToString());
        }
        finally
        {
            NpgsqlConnection.ClearAllPools();
            await ExecuteAsync(server, "postgres", $"DROP DATABASE IF EXISTS {name} WITH (FORCE)");
        }
    }

    private static async Task<Guid> SeedAsync(DbContextOptions<AgriTradeDbContext> options, int size)
    {
        await using var db = new AgriTradeDbContext(options);
        db.Database.SetCommandTimeout(600);
        await db.Database.MigrateAsync();

        var user = new ApplicationUser { Id = Guid.CreateVersion7(), UserName = "bench@example.test", Email = "bench@example.test", FirstName = "Synthetic", LastName = "User" };
        db.Users.Add(user);
        var requirement = new VerificationRequirement { Code = "SYNTHETIC", Name = "Synthetic requirement" };
        var version = new VerificationRequirementVersion { Requirement = requirement, VersionNumber = 1 };
        var organizations = new List<Guid>();
        var warehouses = new List<Guid>();
        for (var i = 0; i < Suppliers; i++)
        {
            var organization = new Organization { Reference = $"ORG-SYN-{i:D4}", LegalName = $"Synthetic Supplier {i}", TradingName = $"Synthetic Supplier {i:D4}", OrganizationType = "Company", Country = "IN", BusinessEmail = "s@example.test", BusinessPhone = "+910000000000" };
            db.Organizations.Add(organization);
            db.OrganizationMembers.Add(new OrganizationMember { OrganizationId = organization.Id, UserId = user.Id, IsOwner = true });
            db.OrganizationBusinessRoles.Add(new OrganizationBusinessRole { OrganizationId = organization.Id, Role = "Supplier", Status = "Approved" });
            var application = new VerificationApplication { Reference = $"VER-SYN-{i:D4}", OrganizationId = organization.Id, SubmittedByUserId = user.Id, Status = "Approved", DecisionAtUtc = DateTimeOffset.UtcNow };
            var applicationRequirement = new VerificationApplicationRequirement { Application = application, RequirementVersion = version, Blocking = true };
            var document = new BusinessDocument { OrganizationId = organization.Id, AssociatedEntityId = organization.Id, StorageKey = $"syn-{i}", ScanStatus = "DevelopmentPassed", VerificationStatus = "Approved", UploadedByUserId = user.Id };
            db.Documents.Add(document);
            db.VerificationEvidence.Add(new VerificationEvidence { Application = application, ApplicationRequirement = applicationRequirement, Document = document, Status = "Approved" });
            var warehouse = new Warehouse { Reference = $"WH-SYN-{i:D4}", OrganizationId = organization.Id, Name = "Synthetic store" };
            db.Warehouses.Add(warehouse);
            organizations.Add(organization.Id);
            warehouses.Add(warehouse.Id);
        }

        var categories = await db.ProductCategories.OrderBy(item => item.Code).Select(item => item.Id).Take(10).ToListAsync();
        string[] words = ["Turmeric", "Pepper", "Cardamom", "Cumin", "Coriander", "Ginger", "Clove", "Rice", "Coffee", "Cashew"];
        var variants = new List<Guid>();
        for (var i = 0; i < Products; i++)
        {
            var product = new MasterProduct { Reference = $"PRD-SYN-{i:D5}", CanonicalName = $"Synthetic {words[i % words.Length]} Commodity {i:D5}", NormalizedName = $"SYNTHETIC {i:D5}", CategoryId = categories[i % categories.Count], LifecycleStatus = "Active", IsActive = true };
            db.MasterProducts.Add(product);
            db.ProductAliases.Add(new ProductAlias { Product = product, Alias = $"alias{i:D5}word", NormalizedAlias = $"ALIAS{i:D5}WORD" });
            var variant = new ProductVariant { Product = product, Reference = $"VAR-SYN-{i:D5}", Name = "Whole", Status = "Active" };
            db.ProductVariants.Add(variant);
            variants.Add(variant.Id);
        }
        var curcumin = new AttributeDefinition { Code = "CURCUMIN_PCT", DisplayName = "Curcumin content (%)", DataType = "Decimal", IsFilterable = true };
        db.AttributeDefinitions.Add(curcumin);

        // One template row per table is cloned set-wise below, then removed.
        var listing = new SupplierListing { Reference = "TEMPLATE", OrganizationId = organizations[0], ProductVariantId = variants[0], Title = "TEMPLATE", OriginCountry = "IN", MinimumOrderQuantity = 10, UnitOfMeasureId = MarketplaceFixture.Kg, SupplyCapacity = 1000, ListingVisibility = "Public", ListingMode = "MadeToOrder", Status = "Draft", CreatedByUserId = user.Id };
        var lot = new InventoryLot { Reference = "TEMPLATE", OrganizationId = organizations[0], ProductVariantId = variants[0], WarehouseId = warehouses[0], StockUnitId = MarketplaceFixture.Kg, PhysicalQuantity = 100, AvailableQuantity = 100, QualityStatus = LotQualityStatus.Released, ReceiptDate = new DateOnly(2026, 1, 1), CreatedByUserId = user.Id };
        db.SupplierListings.Add(listing);
        db.InventoryLots.Add(lot);
        db.ListingPriceTiers.Add(new ListingPriceTier { ListingId = listing.Id, CurrencyCode = "INR", UnitPrice = 10, MinimumQuantity = 10, PriceVisibility = "Public", EffectiveFrom = new DateOnly(2026, 1, 1) });
        db.ListingMarkets.Add(new ListingMarket { ListingId = listing.Id, MarketCode = "IN" });
        db.ListingSpecifications.Add(new ListingSpecification { ListingId = listing.Id, AttributeDefinitionId = curcumin.Id, DecimalValue = 1 });
        await db.SaveChangesAsync();

        var organizationArray = string.Join(",", organizations.Select(id => $"'{id}'"));
        var warehouseArray = string.Join(",", warehouses.Select(id => $"'{id}'"));
        var variantArray = string.Join(",", variants.Select(id => $"'{id}'"));
#pragma warning disable EF1002 // Interpolates only identifiers generated by this test.
        await db.Database.ExecuteSqlRawAsync($"""
            CREATE TEMP TABLE syn ON COMMIT DROP AS
            SELECT n, gen_random_uuid() AS listing_id, gen_random_uuid() AS lot_id,
                   (ARRAY[{organizationArray}]::uuid[])[1 + n % {Suppliers}] AS organization_id,
                   (ARRAY[{warehouseArray}]::uuid[])[1 + n % {Suppliers}] AS warehouse_id,
                   (ARRAY[{variantArray}]::uuid[])[1 + ((hashtext('v' || n) & 2147483647) % {Products})] AS variant_id,
                   ((hashtext('s' || n) & 2147483647) % 10) < 3 AS in_stock
            FROM generate_series(1, {size}) n;

            INSERT INTO listings.supplier_listings SELECT r.* FROM syn, listings.supplier_listings t, LATERAL jsonb_populate_record(t, jsonb_build_object(
                'Id', listing_id, 'Reference', 'LST-SYN-' || lpad(n::text, 7, '0'), 'OrganizationId', organization_id, 'ProductVariantId', variant_id,
                'Title', 'Synthetic lot offer ' || lpad(n::text, 7, '0') || CASE WHEN n % 20 = 0 THEN ' turmeric' ELSE '' END,
                'OriginCountry', (ARRAY['IN','IN','LK','VN'])[1 + ((hashtext('o' || n) & 2147483647) % 4)], 'ListingMode', CASE WHEN in_stock THEN 'InStock' ELSE 'MadeToOrder' END,
                'Status', 'Active', 'PublishedAtUtc', now() - (n || ' seconds')::interval)) r WHERE t."Reference" = 'TEMPLATE';

            INSERT INTO inventory.inventory_lots SELECT r.* FROM syn, inventory.inventory_lots t, LATERAL jsonb_populate_record(t, jsonb_build_object(
                'Id', lot_id, 'Reference', 'LOT-SYN-' || lpad(n::text, 7, '0'), 'OrganizationId', organization_id, 'ProductVariantId', variant_id, 'WarehouseId', warehouse_id)) r
                WHERE t."Reference" = 'TEMPLATE' AND in_stock;

            INSERT INTO listings.listing_lot_allocations ("Id", "ListingId", "InventoryLotId", "AllocatedQuantity", "UnitOfMeasureId", "AllocationPolicy", "IsActive", "CreatedAtUtc")
                SELECT gen_random_uuid(), listing_id, lot_id, 60, '{MarketplaceFixture.Kg}', 'Explicit', true, now() FROM syn WHERE in_stock;

            INSERT INTO listings.listing_price_tiers SELECT r.* FROM syn, listings.listing_price_tiers t, LATERAL jsonb_populate_record(t, jsonb_build_object(
                'Id', gen_random_uuid(), 'ListingId', listing_id, 'UnitPrice', 10 + n % 500)) r WHERE t."ListingId" = '{listing.Id}';

            INSERT INTO listings.listing_markets SELECT r.* FROM syn, listings.listing_markets t, LATERAL jsonb_populate_record(t, jsonb_build_object(
                'Id', gen_random_uuid(), 'ListingId', listing_id, 'MarketCode', CASE WHEN ((hashtext('m' || n) & 2147483647) % 10) = 5 THEN 'AE' ELSE 'IN' END)) r WHERE t."ListingId" = '{listing.Id}';

            INSERT INTO listings.listing_specifications SELECT r.* FROM syn, listings.listing_specifications t, LATERAL jsonb_populate_record(t, jsonb_build_object(
                'Id', gen_random_uuid(), 'ListingId', listing_id, 'DecimalValue', ((hashtext('d' || n) & 2147483647) % 80) / 10.0)) r WHERE t."ListingId" = '{listing.Id}' AND ((hashtext('c' || n) & 2147483647) % 2) = 0;

            DELETE FROM listings.supplier_listings WHERE "Reference" = 'TEMPLATE';
            DELETE FROM inventory.inventory_lots WHERE "Reference" = 'TEMPLATE';
            """);
#pragma warning restore EF1002
        await db.Database.ExecuteSqlRawAsync("VACUUM ANALYZE");
        return categories[0];
    }

    private static async Task<string> ExplainAsync(string connectionString, Command command)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var explain = new NpgsqlCommand("EXPLAIN (ANALYZE, BUFFERS) " + command.Sql, connection);
        foreach (var parameter in command.Parameters) explain.Parameters.Add(parameter.Clone());
        await using var reader = await explain.ExecuteReaderAsync();
        var plan = new StringBuilder();
        while (await reader.ReadAsync()) plan.AppendLine(reader.GetString(0));
        return plan.ToString();
    }

    private static async Task ExecuteAsync(string server, string database, string sql)
    {
        await using var connection = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(server) { Database = database }.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private sealed record Command(string Sql, List<NpgsqlParameter> Parameters);

    private sealed class Recorder : DbCommandInterceptor
    {
        public List<Command> Commands { get; } = [];

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Commands.Add(new Command(command.CommandText, command.Parameters.Cast<NpgsqlParameter>().Select(item => item.Clone()).ToList()));
            return ValueTask.FromResult(result);
        }
    }

    private sealed class Environment_ : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "benchmark";
        public string ContentRootPath { get; set; } = "";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}
