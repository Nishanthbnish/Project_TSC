using AgriTrade.Api.Inventory.Domain;

namespace AgriTrade.Api.Listings.Domain;

public sealed class ListingLotAllocation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ListingId { get; set; }
    public Guid InventoryLotId { get; set; }
    public decimal AllocatedQuantity { get; set; }
    public Guid UnitOfMeasureId { get; set; }
    public string AllocationPolicy { get; set; } = "Explicit";
    public string? AllocationReason { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public SupplierListing Listing { get; set; } = null!;
    public InventoryLot InventoryLot { get; set; } = null!;
}
