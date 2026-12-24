using AgriTrade.Api.Audit;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Listings.Contracts;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Shared.Authorization;
using AgriTrade.Api.Verification.Application;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Listings.Application;

public sealed class ListingService(AgriTradeDbContext db, TradingEligibilityService eligibility)
{
    public async Task<Guid?> ActiveMembershipOrganizationAsync(Guid userId, Guid organizationId, CancellationToken cancellationToken)
    {
        var member = await db.OrganizationMembers.AsNoTracking().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.UserId == userId && item.Status == "Active", cancellationToken);
        return member?.OrganizationId;
    }

    public async Task<SupplierListing> CreateAsync(Guid organizationId, Guid userId, CreateListingRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureListingManagerAsync(organizationId, userId, cancellationToken);
        await EnsureSupplierRoleAsync(organizationId, cancellationToken);

        var listingMode = Canonical(request.ListingMode, ListingModes, "listing mode");
        var listingVisibility = Canonical(request.ListingVisibility, ListingVisibilities, "listing visibility");

        var variant = await db.ProductVariants.AsNoTracking().Include(item => item.Product).FirstOrDefaultAsync(item => item.Id == request.ProductVariantId && item.Status == "Active" && item.Product.LifecycleStatus == "Active", cancellationToken);
        if (variant is null) throw new ListingValidationException("The product variant is not active in the master catalog.");

        if (await db.UnitsOfMeasure.AsNoTracking().AnyAsync(item => item.Id == request.UnitOfMeasureId && item.IsActive, cancellationToken) == false)
            throw new ListingValidationException("The listing unit of measure is invalid.");

        if (request.MaximumOrderQuantity.HasValue && request.MaximumOrderQuantity.Value < request.MinimumOrderQuantity)
            throw new ListingValidationException("Maximum order quantity cannot be less than minimum order quantity.");

        var listing = new SupplierListing
        {
            OrganizationId = organizationId,
            ProductVariantId = request.ProductVariantId,
            SupplierSku = request.SupplierSku?.Trim().ToUpperInvariant(),
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            OriginCountry = request.OriginCountry.Trim().ToUpperInvariant(),
            OriginRegion = request.OriginRegion?.Trim(),
            Grade = request.Grade?.Trim(),
            MinimumOrderQuantity = request.MinimumOrderQuantity,
            MaximumOrderQuantity = request.MaximumOrderQuantity,
            UnitOfMeasureId = request.UnitOfMeasureId,
            SupplyCapacity = request.SupplyCapacity,
            CapacityPeriod = request.CapacityPeriod.Trim(),
            DispatchLeadTimeDays = request.DispatchLeadTimeDays,
            ListingMode = listingMode,
            ListingVisibility = listingVisibility,
            Status = "Draft",
            CreatedByUserId = userId
        };

        if (!string.IsNullOrWhiteSpace(listing.SupplierSku) && await db.SupplierListings.AnyAsync(item => item.OrganizationId == organizationId && item.SupplierSku == listing.SupplierSku, cancellationToken))
            throw new ListingConflictException("A listing with this supplier SKU already exists.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var sequence = await db.Database.SqlQueryRaw<long>("SELECT nextval('listings.listing_reference_seq') AS \"Value\"").SingleAsync(cancellationToken);
        listing.Reference = $"LST-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}";

        db.SupplierListings.Add(listing);
        await db.SaveChangesAsync(cancellationToken);
        db.ListingStatusHistory.Add(new ListingStatusHistory
        {
            ListingId = listing.Id,
            PreviousStatus = null,
            NewStatus = "Draft",
            ActorUserId = userId,
            Reason = "Supplier listing draft created",
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "SupplierListingCreated",
            EntityType = "SupplierListing",
            EntityId = listing.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return listing;
    }

    public async Task<SupplierListing> PublishAsync(Guid organizationId, Guid listingId, Guid userId, string? reason, string correlationId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var listing = await db.SupplierListings.FirstOrDefaultAsync(item => item.Id == listingId && item.OrganizationId == organizationId, cancellationToken);
        if (listing is null) throw new ListingNotFoundException("Listing not found.");

        await EnsureListingManagerAsync(organizationId, userId, cancellationToken);
        await EnsureSupplierRoleAsync(organizationId, cancellationToken);

        if (listing.Status is not ("Draft" or "Paused" or "Rejected" or "Expired") && listing.Status != "OutOfStock")
            throw new ListingConflictException("The listing cannot be published from its current status.");

        var eligible = await eligibility.IsEligibleAsync(organizationId, "PublishSupplierListing", cancellationToken);
        if (!eligible) throw new ListingValidationException("The organization is not currently eligible to publish supplier listings.");

        var variant = await db.ProductVariants.AsNoTracking().Include(item => item.Product).FirstOrDefaultAsync(item => item.Id == listing.ProductVariantId, cancellationToken);
        if (variant is null || variant.Status != "Active" || variant.Product.LifecycleStatus != "Active")
            throw new ListingValidationException("The listing product variant is not active.");

        var hasPrice = await db.ListingPriceTiers.AnyAsync(item => item.ListingId == listingId && item.IsActive, cancellationToken);
        if (!hasPrice) throw new ListingValidationException("At least one active price tier is required.");

        if (listing.ListingMode == "InStock")
        {
            var sellable = await db.ListingLotAllocations.AsNoTracking().Sellable().Where(item => item.ListingId == listingId)
                .SumAsync(item => (decimal?)item.AllocatedQuantity, cancellationToken) ?? 0m;
            if (sellable < listing.MinimumOrderQuantity)
                throw new ListingValidationException("In-stock listings require allocations of released, unexpired stock covering the minimum order quantity.");
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (!await db.ListingPriceTiers.AnyAsync(item => item.ListingId == listingId && item.IsActive && item.EffectiveFrom <= today && (item.EffectiveTo == null || item.EffectiveTo >= today), cancellationToken))
                throw new ListingValidationException("In-stock listings require a price tier that is effective today.");
        }

        var previous = listing.Status;
        listing.Status = "Active";
        listing.PublishedAtUtc = DateTimeOffset.UtcNow;
        listing.ExpiresAtUtc = null;
        listing.UpdatedByUserId = userId;
        listing.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.ListingStatusHistory.Add(new ListingStatusHistory
        {
            ListingId = listing.Id,
            PreviousStatus = previous,
            NewStatus = "Active",
            ActorUserId = userId,
            Reason = reason,
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "SupplierListingPublished",
            EntityType = "SupplierListing",
            EntityId = listing.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return listing;
    }

    public async Task<ListingPriceTier> AddPriceTierAsync(Guid organizationId, Guid listingId, Guid userId, ListingPriceTierRequest request, CancellationToken cancellationToken)
    {
        var listing = await db.SupplierListings.FirstOrDefaultAsync(item => item.Id == listingId && item.OrganizationId == organizationId, cancellationToken);
        if (listing is null) throw new ListingNotFoundException("Listing not found.");

        await EnsureListingManagerAsync(organizationId, userId, cancellationToken);
        await EnsureSupplierRoleAsync(organizationId, cancellationToken);

        if (request.PricingModel is not ("FixedUnit" or "QuantityTier" or "PriceOnRequest" or "Negotiable"))
            throw new ListingValidationException("Unsupported pricing model.");
        if (request.PricingModel != "PriceOnRequest" && (!request.UnitPrice.HasValue || request.UnitPrice.Value <= 0m))
            throw new ListingValidationException("A positive unit price is required.");
        if (request.MaximumQuantity.HasValue && request.MaximumQuantity.Value < request.MinimumQuantity)
            throw new ListingValidationException("Maximum quantity cannot be less than minimum quantity.");
        if (request.EffectiveTo.HasValue && request.EffectiveTo.Value < request.EffectiveFrom)
            throw new ListingValidationException("Effective end date cannot precede effective start date.");

        var currency = request.CurrencyCode.Trim().ToUpperInvariant();
        if (!await db.Currencies.AnyAsync(item => item.Code == currency && item.IsActive, cancellationToken))
            throw new ListingValidationException("The currency code is not supported.");

        var overlapping = await db.ListingPriceTiers.AnyAsync(item => item.ListingId == listingId && item.IsActive
            && item.CurrencyCode == currency
            && item.ApplicableMarket == request.ApplicableMarket
            && item.MinimumQuantity <= (request.MaximumQuantity ?? decimal.MaxValue)
            && (item.MaximumQuantity ?? decimal.MaxValue) >= request.MinimumQuantity
            && (item.EffectiveTo == null || item.EffectiveTo >= request.EffectiveFrom)
            && (request.EffectiveTo == null || request.EffectiveTo >= item.EffectiveFrom), cancellationToken);
        if (overlapping) throw new ListingConflictException("An overlapping active price tier exists.");

        var tier = new ListingPriceTier
        {
            ListingId = listingId,
            PricingModel = request.PricingModel,
            CurrencyCode = currency,
            UnitPrice = request.UnitPrice,
            MinimumQuantity = request.MinimumQuantity,
            MaximumQuantity = request.MaximumQuantity,
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo,
            ApplicableMarket = request.ApplicableMarket.Trim().ToUpperInvariant(),
            TaxIncluded = request.TaxIncluded,
            PriceVisibility = Canonical(request.PriceVisibility, PriceVisibilities, "price visibility"),
            CommercialTerms = request.CommercialTerms?.Trim()
        };
        db.ListingPriceTiers.Add(tier);
        await db.SaveChangesAsync(cancellationToken);
        return tier;
    }

    public async Task<SupplierListing> PauseAsync(Guid organizationId, Guid listingId, Guid userId, string? reason, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureListingManagerAsync(organizationId, userId, cancellationToken);
        var listing = await db.SupplierListings.FirstOrDefaultAsync(item => item.Id == listingId && item.OrganizationId == organizationId, cancellationToken);
        if (listing is null) throw new ListingNotFoundException("Listing not found.");
        if (listing.Status != "Active") throw new ListingConflictException("Only active listings can be paused.");

        listing.Status = "Paused";
        listing.UpdatedByUserId = userId;
        listing.UpdatedAtUtc = DateTimeOffset.UtcNow;
        db.ListingStatusHistory.Add(new ListingStatusHistory { ListingId = listing.Id, PreviousStatus = "Active", NewStatus = "Paused", ActorUserId = userId, Reason = reason, CorrelationId = correlationId });
        db.AuditEvents.Add(new AuditEvent { ActorUserId = userId, OrganizationId = organizationId, EventType = "SupplierListingPaused", EntityType = "SupplierListing", EntityId = listing.Id.ToString(), Result = "Succeeded", CorrelationId = correlationId });
        await db.SaveChangesAsync(cancellationToken);
        return listing;
    }

    private static readonly string[] ListingModes = ["InStock", "MadeToOrder"];
    private static readonly string[] ListingVisibilities = ["Private", "Authenticated", "Public"];
    private static readonly string[] PriceVisibilities = ["Quotation", "Authenticated", "Public"];

    private static string Canonical(string value, string[] allowed, string name)
        => allowed.FirstOrDefault(item => item.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ListingValidationException($"Unsupported {name}. Allowed: {string.Join(", ", allowed)}.");

    private async Task EnsureListingManagerAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken)
    {
        if (!await OrganizationAccess.HasRoleAsync(db, organizationId, userId, OrganizationAccess.ListingManagers, cancellationToken))
            throw new ListingForbiddenException("The user does not have an authorized commercial role in this organization.");
    }

    private async Task EnsureSupplierRoleAsync(Guid organizationId, CancellationToken cancellationToken)
    {
        var hasSupplierRole = await db.OrganizationBusinessRoles.AsNoTracking()
            .AnyAsync(item => item.OrganizationId == organizationId
                && TradingEligibilityService.SupplierRoles.Contains(item.Role)
                && item.Status == "Approved", cancellationToken);
        if (!hasSupplierRole) throw new ListingForbiddenException("The organization does not have an approved supplier-side business role.");
    }
}

public abstract class ListingExceptionBase(string message) : Exception(message);
public sealed class ListingValidationException(string message) : ListingExceptionBase(message);
public sealed class ListingConflictException(string message) : ListingExceptionBase(message);
public sealed class ListingNotFoundException(string message) : ListingExceptionBase(message);
public sealed class ListingForbiddenException(string message) : ListingExceptionBase(message);
