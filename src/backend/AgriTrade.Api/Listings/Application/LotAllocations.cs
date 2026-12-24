using AgriTrade.Api.Audit;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Listings.Application;

public static class LotAllocations
{
    /// <summary>Allocations that count as sellable: released, active, unexpired stock of the listing's own organization and variant.</summary>
    public static IQueryable<ListingLotAllocation> Sellable(this IQueryable<ListingLotAllocation> allocations)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return allocations.Where(allocation => allocation.IsActive
            && allocation.InventoryLot.InventoryStatus == "Active"
            && allocation.InventoryLot.QualityStatus == LotQualityStatus.Released
            && (allocation.InventoryLot.ExpiryDate == null || allocation.InventoryLot.ExpiryDate > today)
            && allocation.InventoryLot.Warehouse.OperationalStatus == "Active"
            && allocation.InventoryLot.OrganizationId == allocation.Listing.OrganizationId
            && allocation.InventoryLot.ProductVariantId == allocation.Listing.ProductVariantId);
    }

    public static async Task<decimal> ActiveTotalAsync(AgriTradeDbContext db, Guid lotId, CancellationToken cancellationToken)
        => await db.ListingLotAllocations.Where(item => item.InventoryLotId == lotId && item.IsActive)
            .SumAsync(item => (decimal?)item.AllocatedQuantity, cancellationToken) ?? 0m;

    /// <summary>
    /// Shrinks a lot's allocations (newest first) to the limit. The caller must hold the lot row lock and save inside its transaction.
    /// </summary>
    public static async Task TrimAsync(AgriTradeDbContext db, InventoryLot lot, decimal limit, Guid actorId, string reason, string correlationId, CancellationToken cancellationToken)
    {
        var active = await db.ListingLotAllocations.Where(item => item.InventoryLotId == lot.Id && item.IsActive)
            .OrderByDescending(item => item.CreatedAtUtc).ThenByDescending(item => item.Id).ToListAsync(cancellationToken);
        var excess = active.Sum(item => item.AllocatedQuantity) - limit;
        foreach (var allocation in active)
        {
            if (excess <= 0m) break;
            var reduction = Math.Min(excess, allocation.AllocatedQuantity);
            excess -= reduction;
            if (reduction == allocation.AllocatedQuantity) allocation.IsActive = false;
            else allocation.AllocatedQuantity -= reduction;
            db.AuditEvents.Add(new AuditEvent
            {
                ActorUserId = actorId,
                OrganizationId = lot.OrganizationId,
                EventType = "ListingAllocationReduced",
                EntityType = "ListingLotAllocation",
                EntityId = allocation.Id.ToString(),
                Result = "Succeeded",
                Details = $"{reason}; reduced by {reduction}",
                CorrelationId = correlationId
            });
        }
    }
}
