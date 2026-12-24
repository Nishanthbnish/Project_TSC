namespace AgriTrade.Api.Catalog.Domain;

public sealed class MasterProduct
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public string CanonicalName { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? ScientificName { get; set; }
    public Guid CategoryId { get; set; }
    public string? Description { get; set; }
    public string LifecycleStatus { get; set; } = "Draft";
    public string ProductType { get; set; } = "Commodity";
    public bool IsActive { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public long RowVersion { get; set; }

    public ProductCategory Category { get; set; } = null!;
}
