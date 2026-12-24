using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Inventory.Contracts;

public sealed class CreateWarehouseRequest
{
    [Required, MaxLength(255)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string WarehouseType { get; set; } = "General";
    [Required, MaxLength(2)] public string Country { get; set; } = "IN";
    [MaxLength(128)] public string? StateOrProvince { get; set; }
    [MaxLength(128)] public string? DistrictOrCity { get; set; }
    [MaxLength(1000)] public string? Address { get; set; }
    [MaxLength(32)] public string? PostalCode { get; set; }
    [MaxLength(2000)] public string? StorageCapabilities { get; set; }
    [MaxLength(1000)] public string? ContactInformation { get; set; }
}

public sealed class WarehouseResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string WarehouseType { get; init; } = string.Empty;
    public string OperationalStatus { get; init; } = string.Empty;
}

public sealed class CreateInventoryLotRequest
{
    [MaxLength(64)] public string? SupplierBatchNumber { get; set; }
    [Required] public Guid ProductVariantId { get; set; }
    [Required] public Guid WarehouseId { get; set; }
    [Required, MaxLength(32)] public string LotType { get; set; } = "Harvest";
    [Required, MaxLength(2)] public string OriginCountry { get; set; } = "IN";
    [MaxLength(128)] public string? OriginRegion { get; set; }
    public DateOnly? HarvestDate { get; set; }
    public DateOnly? ProductionDate { get; set; }
    public DateOnly ReceiptDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? ExpiryDate { get; set; }
    [Required] public Guid StockUnitId { get; set; }
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal PhysicalQuantity { get; set; }
}

public sealed class InventoryLotResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public string? SupplierBatchNumber { get; init; }
    public Guid OrganizationId { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid ProductVariantId { get; init; }
    public decimal PhysicalQuantity { get; init; }
    public decimal ReservedQuantity { get; init; }
    public decimal QuarantinedQuantity { get; init; }
    public decimal DamagedQuantity { get; init; }
    public decimal AvailableQuantity { get; init; }
    public string QualityStatus { get; init; } = string.Empty;
    public string InventoryStatus { get; init; } = string.Empty;
}

public sealed class InventoryMutationRequest
{
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal Quantity { get; set; }
    [MaxLength(2000)] public string? Reason { get; set; }
    [MaxLength(128)] public string? IdempotencyKey { get; set; }
}

public sealed class InventoryReservationRequest
{
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal Quantity { get; set; }
    [Required, MaxLength(64)] public string ReservationPurpose { get; set; } = "CommercialOperation";
    [MaxLength(128)] public string? RelatedOperationReference { get; set; }
    [MaxLength(128)] public string? IdempotencyKey { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}

public sealed class ReservationResponse
{
    public Guid Id { get; init; }
    public Guid InventoryLotId { get; init; }
    public decimal ReservedQuantity { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class QualityDecisionRequest
{
    [Required, MaxLength(32)] public string Status { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Reason { get; set; } = string.Empty;
    [MaxLength(256)] public string? EvidenceReference { get; set; }
}

public sealed record QualityReviewResponse(Guid Id, Guid InventoryLotId, string PreviousStatus, string NewStatus, Guid ReviewerUserId, string Reason, string? EvidenceReference, DateTimeOffset ReviewedAtUtc);
