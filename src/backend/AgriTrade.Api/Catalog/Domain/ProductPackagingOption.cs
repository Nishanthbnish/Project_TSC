namespace AgriTrade.Api.Catalog.Domain;

public sealed class ProductPackagingOption
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProductId { get; set; }
    public string PackagingType { get; set; } = string.Empty;
    public string? Material { get; set; }
    public decimal Capacity { get; set; }
    public Guid CapacityUnitId { get; set; }
    public decimal? NetWeight { get; set; }
    public decimal? GrossWeight { get; set; }
    public Guid? WeightUnitId { get; set; }
    public bool IsFoodContactSuitable { get; set; }
    public string? FoodContactEvidenceReference { get; set; }
    public string? StorageConditions { get; set; }
    public string RecyclabilityClass { get; set; } = "Unknown";
    public bool IsActive { get; set; } = true;

    public MasterProduct Product { get; set; } = null!;
    public UnitOfMeasure CapacityUnit { get; set; } = null!;
    public UnitOfMeasure? WeightUnit { get; set; }
}
