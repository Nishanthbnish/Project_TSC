namespace AgriTrade.Api.Inventory.Domain;

public sealed class InventoryReservation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public Guid InventoryLotId { get; set; }
    public decimal ReservedQuantity { get; set; }
    public string ReservationPurpose { get; set; } = "CommercialOperation";
    public string? RelatedOperationReference { get; set; }
    public string Status { get; set; } = "Active";
    public Guid ResponsibleActorUserId { get; set; }
    public string? IdempotencyKey { get; set; }
    public string? CorrelationId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public DateTimeOffset? ReleasedAtUtc { get; set; }

    public InventoryLot InventoryLot { get; set; } = null!;
}
