using AgriTrade.Api.Audit;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AgriTrade.Api.Development;

/// <summary>Creates and removes clearly labelled fictional records on a developer's local database.</summary>
public static class DemoData
{
    public const string SupplierEmail = "demo.supplier@example.test";
    public const string BuyerEmail = "demo.buyer@example.test";

    // Fixed identifiers make removal exact: only rows created here are ever deleted.
    private static Guid Id(int number) => Guid.Parse($"de300000-0000-4000-8000-{number:D12}");
    private static readonly Guid SupplierOrg = Id(1), BuyerOrg = Id(2), SupplierUser = Id(3), BuyerUser = Id(4), Product = Id(5), Finger = Id(6),
        Powder = Id(7), StockListing = Id(8), MadeToOrderListing = Id(9), Warehouse = Id(10), Lot = Id(11), Requirement = Id(12);
    private static readonly Guid Kg = Guid.Parse("20000000-0000-4000-8000-000000000001");
    private static readonly (Guid Id, string Code, string Name, string Type)[] Attributes =
        [(Id(20), "CURCUMIN_PCT", "Curcumin content (%)", "Decimal"), (Id(21), "PROCESSING_METHOD", "Processing method", "Text")];

    public static void EnsureAllowed(IHostEnvironment environment, IConfiguration configuration, string connectionString)
    {
        if (!environment.IsDevelopment()) throw new InvalidOperationException("Demonstration data is available only in the Development environment.");
        var host = new NpgsqlConnectionStringBuilder(connectionString).Host;
        if (host is not ("localhost" or "127.0.0.1" or "::1"))
            throw new InvalidOperationException("Demonstration data may only be written to a local database.");
        if (!configuration.GetValue<bool>("Marketplace:AllowDemonstrationEligibility"))
            throw new InvalidOperationException("Set Marketplace:AllowDemonstrationEligibility=true to use demonstration data.");
    }

    public static async Task<string> SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<AgriTradeDbContext>();
        EnsureAllowed(services.GetRequiredService<IHostEnvironment>(), services.GetRequiredService<IConfiguration>(), db.Database.GetConnectionString()!);
        if (await db.Organizations.AnyAsync(item => item.Id == SupplierOrg, cancellationToken))
            return "Demonstration data is already present; nothing changed.";

        var password = services.GetRequiredService<IConfiguration>()["DemoData:Password"];
        if (string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Set DemoData:Password (user secrets or environment) before seeding.");

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var (id, email, name) in new[] { (SupplierUser, SupplierEmail, "Supplier"), (BuyerUser, BuyerEmail, "Buyer") })
        {
            var result = await users.CreateAsync(new ApplicationUser { Id = id, UserName = email, Email = email, EmailConfirmed = true, FirstName = "Demo", LastName = name }, password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        var requirement = new VerificationRequirement { Id = Requirement, Code = "DEMO-FICTIONAL", Name = "Demonstration requirement (fictional)", IsDemonstration = true };
        var version = new VerificationRequirementVersion { Requirement = requirement, VersionNumber = 1 };
        AddOrganization(db, SupplierOrg, "SUPPLIER", "Demo Spices (Fictional)", "Supplier", SupplierUser, version);
        AddOrganization(db, BuyerOrg, "BUYER", "Demo Buyer (Fictional)", "Buyer", BuyerUser, version);

        var category = await db.ProductCategories.OrderBy(item => item.Code).Select(item => item.Id).FirstAsync(cancellationToken);
        db.MasterProducts.Add(new MasterProduct { Id = Product, Reference = "PRD-DEMO-TURMERIC", CanonicalName = "Demo Turmeric", NormalizedName = "DEMO TURMERIC", CategoryId = category, LifecycleStatus = "Active", IsActive = true });
        db.ProductAliases.Add(new ProductAlias { ProductId = Product, Alias = "Haldi", NormalizedAlias = "HALDI" });
        db.ProductVariants.Add(new ProductVariant { Id = Finger, ProductId = Product, Reference = "VAR-DEMO-FINGER", Name = "Finger", Status = "Active" });
        db.ProductVariants.Add(new ProductVariant { Id = Powder, ProductId = Product, Reference = "VAR-DEMO-POWDER", Name = "Powder", Status = "Active" });

        var attributeIds = new Dictionary<string, Guid>();
        foreach (var attribute in Attributes)
        {
            var existing = await db.AttributeDefinitions.Where(item => item.Code == attribute.Code && item.CategoryId == null).Select(item => (Guid?)item.Id).FirstOrDefaultAsync(cancellationToken);
            if (existing is null)
                db.AttributeDefinitions.Add(new AttributeDefinition { Id = attribute.Id, Code = attribute.Code, DisplayName = attribute.Name, DataType = attribute.Type, IsFilterable = true });
            attributeIds[attribute.Code] = existing ?? attribute.Id;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        db.Warehouses.Add(new Warehouse { Id = Warehouse, Reference = "WH-DEMO-001", OrganizationId = SupplierOrg, Name = "Demo warehouse (fictional)" });
        db.InventoryLots.Add(new InventoryLot
        {
            Id = Lot, Reference = "LOT-DEMO-001", OrganizationId = SupplierOrg, ProductVariantId = Finger, WarehouseId = Warehouse, StockUnitId = Kg,
            PhysicalQuantity = 1000, AvailableQuantity = 1000, QualityStatus = LotQualityStatus.Released, ReceiptDate = today, ExpiryDate = today.AddYears(1), CreatedByUserId = SupplierUser
        });
        db.InventoryMovements.Add(new InventoryMovement
        {
            OrganizationId = SupplierOrg, InventoryLotId = Lot, ProductVariantId = Finger, WarehouseId = Warehouse, MovementType = "OpeningBalance", Quantity = 1000, UnitOfMeasureId = Kg,
            ResultingPhysicalQuantity = 1000, ResultingAvailableQuantity = 1000, BusinessReason = "Fictional demonstration stock", ResponsibleUserId = SupplierUser, CorrelationId = "demo-seed"
        });
        db.InventoryQualityReviews.Add(new InventoryQualityReview
        {
            OrganizationId = SupplierOrg, InventoryLotId = Lot, PreviousStatus = LotQualityStatus.PendingReview, NewStatus = LotQualityStatus.Released,
            ReviewerUserId = SupplierUser, Reason = "Fictional demonstration release. Not a certification.", CorrelationId = "demo-seed"
        });

        AddListing(db, StockListing, "LST-DEMO-STOCK", Finger, "Demo turmeric fingers, in stock (fictional)", "InStock", 100, 115m);
        AddListing(db, MadeToOrderListing, "LST-DEMO-MTO", Powder, "Demo turmeric powder, made to order (fictional)", "MadeToOrder", 250, 140m);
        db.ListingLotAllocations.Add(new ListingLotAllocation { ListingId = StockListing, InventoryLotId = Lot, AllocatedQuantity = 600, UnitOfMeasureId = Kg, AllocationReason = "Fictional demonstration allocation" });
        db.ListingSpecifications.Add(new ListingSpecification { ListingId = StockListing, AttributeDefinitionId = attributeIds["CURCUMIN_PCT"], DecimalValue = 4.5m });
        db.ListingSpecifications.Add(new ListingSpecification { ListingId = StockListing, AttributeDefinitionId = attributeIds["PROCESSING_METHOD"], TextValue = "Sun dried" });
        db.ListingMarkets.Add(new ListingMarket { ListingId = StockListing, MarketCode = "IN", SupportedCurrencyCode = "INR" });
        db.ListingMarkets.Add(new ListingMarket { ListingId = MadeToOrderListing, MarketCode = "AE", DomesticAvailable = false, InternationalAvailable = true, SupportedCurrencyCode = "USD" });
        db.AuditEvents.Add(new AuditEvent { OrganizationId = SupplierOrg, EventType = "DemonstrationDataSeeded", EntityType = "Organization", EntityId = SupplierOrg.ToString(), Result = "Succeeded", CorrelationId = "demo-seed" });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return $"Demonstration data created. Sign in as {SupplierEmail} or {BuyerEmail} with your DemoData:Password.";
    }

    /// <summary>Audit events are retained. Fails without changes if other records have come to depend on demo rows.</summary>
    public static async Task<string> RemoveAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<AgriTradeDbContext>();
        EnsureAllowed(services.GetRequiredService<IHostEnvironment>(), services.GetRequiredService<IConfiguration>(), db.Database.GetConnectionString()!);
        Guid[] organizations = [SupplierOrg, BuyerOrg];
        Guid[] userIds = [SupplierUser, BuyerUser];

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.ListingLotAllocations.Where(item => organizations.Contains(item.Listing.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.SupplierListings.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.InventoryQualityReviews.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.InventoryMovements.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.InventoryReservations.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.InventoryLots.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.Warehouses.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);

        await db.ProductAliases.Where(item => item.ProductId == Product).ExecuteDeleteAsync(cancellationToken);
        await db.ProductVariants.Where(item => item.ProductId == Product).ExecuteDeleteAsync(cancellationToken);
        await db.MasterProducts.Where(item => item.Id == Product).ExecuteDeleteAsync(cancellationToken);
        var attributeIds = Attributes.Select(item => item.Id).ToArray();
        await db.AttributeDefinitions.Where(item => attributeIds.Contains(item.Id)
            && !db.ListingSpecifications.Any(value => value.AttributeDefinitionId == item.Id)
            && !db.ProductAttributeValues.Any(value => value.AttributeDefinitionId == item.Id)).ExecuteDeleteAsync(cancellationToken);

        await db.VerificationEvidence.Where(item => organizations.Contains(item.Application.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.VerificationApplicationRequirements.Where(item => organizations.Contains(item.Application.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.VerificationApplications.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.Documents.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.VerificationRequirementVersions.Where(item => item.Requirement.Id == Requirement).ExecuteDeleteAsync(cancellationToken);
        await db.VerificationRequirements.Where(item => item.Id == Requirement).ExecuteDeleteAsync(cancellationToken);

        await db.OrganizationBusinessRoles.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.OrganizationMembers.Where(item => organizations.Contains(item.OrganizationId)).ExecuteDeleteAsync(cancellationToken);
        await db.Organizations.Where(item => organizations.Contains(item.Id)).ExecuteDeleteAsync(cancellationToken);
        var removed = await db.Users.Where(item => userIds.Contains(item.Id)).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return removed == 0 ? "No demonstration data was present." : "Demonstration data removed (audit events retained).";
    }

    private static void AddOrganization(AgriTradeDbContext db, Guid id, string code, string name, string role, Guid userId, VerificationRequirementVersion version)
    {
        db.Organizations.Add(new Organization
        {
            Id = id, Reference = $"ORG-DEMO-{code}", LegalName = name, TradingName = name, OrganizationType = "Company", Country = "IN",
            Description = "Fictional demonstration organization. Not a real business.", BusinessEmail = "demo@example.test", BusinessPhone = "+910000000000"
        });
        db.OrganizationMembers.Add(new OrganizationMember { OrganizationId = id, UserId = userId, IsOwner = true });
        db.OrganizationBusinessRoles.Add(new OrganizationBusinessRole { OrganizationId = id, Role = role, Status = "Approved" });

        var application = new VerificationApplication { Reference = $"VER-DEMO-{code}", OrganizationId = id, SubmittedByUserId = userId, Status = "Approved", DecisionAtUtc = DateTimeOffset.UtcNow };
        var applicationRequirement = new VerificationApplicationRequirement { Application = application, RequirementVersion = version, Blocking = true };
        var document = new BusinessDocument { OrganizationId = id, AssociatedEntityId = id, StorageKey = $"demo-placeholder-{code}", ScanStatus = "DevelopmentPassed", VerificationStatus = "Approved", UploadedByUserId = userId };
        db.Documents.Add(document);
        db.VerificationEvidence.Add(new VerificationEvidence { Application = application, ApplicationRequirement = applicationRequirement, Document = document, Status = "Approved" });
    }

    private static void AddListing(AgriTradeDbContext db, Guid id, string reference, Guid variantId, string title, string mode, decimal minimum, decimal price)
    {
        db.SupplierListings.Add(new SupplierListing
        {
            Id = id, Reference = reference, OrganizationId = SupplierOrg, ProductVariantId = variantId, Title = title, Description = "Fictional demonstration listing.",
            OriginCountry = "IN", OriginRegion = "Demo region", Grade = "Demo grade", MinimumOrderQuantity = minimum, UnitOfMeasureId = Kg, SupplyCapacity = 5000,
            DispatchLeadTimeDays = 7, ListingMode = mode, ListingVisibility = "Public", Status = "Active", PublishedAtUtc = DateTimeOffset.UtcNow, CreatedByUserId = SupplierUser
        });
        db.ListingPriceTiers.Add(new ListingPriceTier { ListingId = id, CurrencyCode = "INR", UnitPrice = price, MinimumQuantity = minimum, PriceVisibility = "Public", EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow) });
    }
}
