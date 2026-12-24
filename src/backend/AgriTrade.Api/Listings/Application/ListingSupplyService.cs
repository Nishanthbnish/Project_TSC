using AgriTrade.Api.Audit;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Contracts;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Listings.Application;

/// <summary>Lot allocations, target markets and typed specifications of a supplier's own listing.</summary>
public sealed class ListingSupplyService(AgriTradeDbContext db)
{
    public async Task<AllocationResponse> SetAllocationAsync(Guid organizationId, Guid listingId, Guid lotId, Guid userId, SetAllocationRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(organizationId, userId, OrganizationAccess.AllocationManagers, cancellationToken);
        if (request.Quantity <= 0m) throw new ListingValidationException("The allocated quantity must be positive.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var listing = await OwnListingAsync(organizationId, listingId, cancellationToken);
        if (listing.ListingMode != "InStock") throw new ListingValidationException("Only in-stock listings accept lot allocations.");

        // The lot row lock serializes every allocation, reservation and stock movement for this lot.
        var lot = await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={lotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ListingNotFoundException("Inventory lot not found.");

        if (lot.ProductVariantId != listing.ProductVariantId) throw new ListingValidationException("The lot holds a different product variant.");
        if (lot.StockUnitId != listing.UnitOfMeasureId) throw new ListingValidationException("The lot stock unit must match the listing unit.");
        if (lot.InventoryStatus != "Active") throw new ListingConflictException("The lot is not active.");
        if (lot.ExpiryDate.HasValue && lot.ExpiryDate.Value <= DateOnly.FromDateTime(DateTime.UtcNow)) throw new ListingConflictException("Expired lots cannot be allocated.");
        if (lot.QualityStatus != LotQualityStatus.Released) throw new ListingConflictException("Only lots released for internal commercial allocation can be allocated.");
        if (!await db.Warehouses.AnyAsync(item => item.Id == lot.WarehouseId && item.OperationalStatus == "Active", cancellationToken))
            throw new ListingConflictException("The lot's warehouse is not active.");

        var allocation = await db.ListingLotAllocations.FirstOrDefaultAsync(item => item.ListingId == listingId && item.InventoryLotId == lotId, cancellationToken);
        var total = await LotAllocations.ActiveTotalAsync(db, lotId, cancellationToken);
        var others = total - (allocation is { IsActive: true } ? allocation.AllocatedQuantity : 0m);
        if (others + request.Quantity > lot.AvailableQuantity)
            throw new ListingConflictException("The allocation exceeds the lot's unallocated available quantity.");

        if (allocation is null)
        {
            allocation = new ListingLotAllocation { ListingId = listingId, InventoryLotId = lotId, UnitOfMeasureId = lot.StockUnitId };
            db.ListingLotAllocations.Add(allocation);
        }
        allocation.AllocatedQuantity = request.Quantity;
        allocation.AllocationReason = request.Reason?.Trim();
        allocation.IsActive = true;
        Touch(listing, userId);
        Audit(userId, organizationId, "ListingAllocationSet", "ListingLotAllocation", allocation.Id, $"lot={lot.Reference}; quantity={request.Quantity}", correlationId);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new AllocationResponse(allocation.Id, listingId, lotId, lot.Reference, allocation.AllocatedQuantity, allocation.UnitOfMeasureId, allocation.IsActive);
    }

    public async Task ReleaseAllocationAsync(Guid organizationId, Guid listingId, Guid lotId, Guid userId, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(organizationId, userId, OrganizationAccess.AllocationManagers, cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var listing = await OwnListingAsync(organizationId, listingId, cancellationToken);
        await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={lotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        var allocation = await db.ListingLotAllocations.FirstOrDefaultAsync(item => item.ListingId == listingId && item.InventoryLotId == lotId && item.IsActive, cancellationToken)
            ?? throw new ListingNotFoundException("Allocation not found.");
        allocation.IsActive = false;
        Touch(listing, userId);
        Audit(userId, organizationId, "ListingAllocationReleased", "ListingLotAllocation", allocation.Id, null, correlationId);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AllocationResponse>> AllocationsAsync(Guid organizationId, Guid listingId, Guid userId, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(organizationId, userId, OrganizationAccess.AllocationManagers, cancellationToken);
        await OwnListingAsync(organizationId, listingId, cancellationToken);
        return await db.ListingLotAllocations.AsNoTracking().Where(item => item.ListingId == listingId)
            .OrderBy(item => item.CreatedAtUtc).ThenBy(item => item.Id)
            .Select(item => new AllocationResponse(item.Id, item.ListingId, item.InventoryLotId, item.InventoryLot.Reference, item.AllocatedQuantity, item.UnitOfMeasureId, item.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task SetMarketAsync(Guid organizationId, Guid listingId, string marketCode, Guid userId, SetMarketRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(organizationId, userId, OrganizationAccess.ListingManagers, cancellationToken);
        var code = marketCode.Trim().ToUpperInvariant();
        if (code.Length is < 2 or > 16 || !code.All(char.IsAsciiLetter)) throw new ListingValidationException("The market code must be 2 to 16 letters.");
        var currency = request.SupportedCurrencyCode.Trim().ToUpperInvariant();
        if (!await db.Currencies.AnyAsync(item => item.Code == currency && item.IsActive, cancellationToken))
            throw new ListingValidationException("The currency code is not supported.");

        var listing = await OwnListingAsync(organizationId, listingId, cancellationToken);
        var market = await db.ListingMarkets.FirstOrDefaultAsync(item => item.ListingId == listingId && item.MarketCode == code, cancellationToken);
        if (market is null)
        {
            market = new ListingMarket { ListingId = listingId, MarketCode = code };
            db.ListingMarkets.Add(market);
        }
        market.DomesticAvailable = request.DomesticAvailable;
        market.InternationalAvailable = request.InternationalAvailable;
        market.SupportedCurrencyCode = currency;
        market.IsActive = request.IsActive;
        Touch(listing, userId);
        Audit(userId, organizationId, "ListingMarketSet", "SupplierListing", listing.Id, code, correlationId);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetSpecificationAsync(Guid organizationId, Guid listingId, Guid attributeId, Guid userId, SetSpecificationRequest request, string correlationId, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(organizationId, userId, OrganizationAccess.ListingManagers, cancellationToken);
        var listing = await OwnListingAsync(organizationId, listingId, cancellationToken);
        var category = await db.ProductVariants.Where(item => item.Id == listing.ProductVariantId)
            .Select(item => new { item.Product.CategoryId, item.Product.Category.ParentCategoryId }).SingleAsync(cancellationToken);
        var definition = await db.AttributeDefinitions.AsNoTracking().FirstOrDefaultAsync(item => item.Id == attributeId && item.IsActive, cancellationToken);
        if (definition is null || (definition.CategoryId is { } scope && scope != category.CategoryId && scope != category.ParentCategoryId))
            throw new ListingValidationException("The attribute is not defined for this product category.");

        var numeric = request.DecimalValue ?? request.IntegerValue;
        var valid = definition.DataType switch
        {
            "Text" => !string.IsNullOrWhiteSpace(request.TextValue),
            "Integer" => request.IntegerValue is not null,
            "Decimal" => request.DecimalValue is not null,
            "NumericRange" => request.MinimumNumericValue is not null && request.MaximumNumericValue is not null && request.MinimumNumericValue <= request.MaximumNumericValue,
            "Boolean" => request.BooleanValue is not null,
            "Date" => request.DateValue is not null,
            "SingleSelection" or "MultipleSelection" => await db.AttributeOptions.AnyAsync(item => item.Id == request.OptionId && item.AttributeDefinitionId == attributeId && item.IsActive, cancellationToken),
            _ => false
        };
        if (!valid) throw new ListingValidationException($"A valid {definition.DataType} value is required.");
        if (new[] { numeric, request.MinimumNumericValue, request.MaximumNumericValue }.Any(value => value < definition.MinimumValue || value > definition.MaximumValue))
            throw new ListingValidationException("The value is outside the attribute's permitted range.");

        var specification = await db.ListingSpecifications.FirstOrDefaultAsync(item => item.ListingId == listingId && item.AttributeDefinitionId == attributeId, cancellationToken);
        if (specification is null)
        {
            specification = new ListingSpecification { ListingId = listingId, AttributeDefinitionId = attributeId };
            db.ListingSpecifications.Add(specification);
        }
        var type = definition.DataType;
        specification.TextValue = type == "Text" ? request.TextValue!.Trim() : null;
        specification.IntegerValue = type == "Integer" ? request.IntegerValue : null;
        specification.DecimalValue = type == "Decimal" ? request.DecimalValue : null;
        specification.MinimumNumericValue = type == "NumericRange" ? request.MinimumNumericValue : null;
        specification.MaximumNumericValue = type == "NumericRange" ? request.MaximumNumericValue : null;
        specification.BooleanValue = type == "Boolean" ? request.BooleanValue : null;
        specification.DateValue = type == "Date" ? request.DateValue : null;
        specification.OptionId = type is "SingleSelection" or "MultipleSelection" ? request.OptionId : null;
        Touch(listing, userId);
        Audit(userId, organizationId, "ListingSpecificationSet", "SupplierListing", listing.Id, definition.Code, correlationId);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoleAsync(Guid organizationId, Guid userId, string[] roles, CancellationToken cancellationToken)
    {
        if (!await OrganizationAccess.HasRoleAsync(db, organizationId, userId, roles, cancellationToken))
            throw new ListingForbiddenException("The user does not have an authorized role in this organization.");
    }

    private async Task<SupplierListing> OwnListingAsync(Guid organizationId, Guid listingId, CancellationToken cancellationToken)
        => await db.SupplierListings.FirstOrDefaultAsync(item => item.Id == listingId && item.OrganizationId == organizationId, cancellationToken)
            ?? throw new ListingNotFoundException("Listing not found.");

    private static void Touch(SupplierListing listing, Guid userId)
    {
        listing.UpdatedByUserId = userId;
        listing.UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private void Audit(Guid actorId, Guid organizationId, string eventType, string entityType, Guid entityId, string? details, string correlationId)
        => db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            OrganizationId = organizationId,
            EventType = eventType,
            EntityType = entityType,
            EntityId = entityId.ToString(),
            Result = "Succeeded",
            Details = details,
            CorrelationId = correlationId
        });
}
