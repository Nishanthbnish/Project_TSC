using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Organizations;

namespace AgriTrade.Api.Inventory.Domain;

public sealed class InventoryLot
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public string? SupplierBatchNumber { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid WarehouseId { get; set; }
    public string LotType { get; set; } = "Harvest";
    public string OriginCountry { get; set; } = "IN";
    public string? OriginRegion { get; set; }
    public DateOnly? HarvestDate { get; set; }
    public DateOnly? ProductionDate { get; set; }
    public DateOnly ReceiptDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public Guid StockUnitId { get; set; }
    public decimal PhysicalQuantity { get; set; }
    public decimal ReservedQuantity { get; set; }
    public decimal QuarantinedQuantity { get; set; }
    public decimal DamagedQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public string QualityStatus { get; set; } = "PendingReview";
    public string InventoryStatus { get; set; } = "Active";
    public Guid CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public long RowVersion { get; set; }

    public Organization Organization { get; set; } = null!;
    public ProductVariant ProductVariant { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public UnitOfMeasure StockUnit { get; set; } = null!;
}
