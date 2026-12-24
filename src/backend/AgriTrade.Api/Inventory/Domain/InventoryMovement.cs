using AgriTrade.Api.Catalog.Domain;

namespace AgriTrade.Api.Inventory.Domain;

public sealed class InventoryMovement
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public Guid InventoryLotId { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid WarehouseId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public Guid UnitOfMeasureId { get; set; }
    public decimal? PreviousPhysicalQuantity { get; set; }
    public decimal? ResultingPhysicalQuantity { get; set; }
    public decimal? PreviousAvailableQuantity { get; set; }
    public decimal? ResultingAvailableQuantity { get; set; }
    public string? BusinessReason { get; set; }
    public string? RelatedOperationReference { get; set; }
    public Guid ResponsibleUserId { get; set; }
    public string? IdempotencyKey { get; set; }
    public string? CorrelationId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public InventoryLot InventoryLot { get; set; } = null!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;
}
