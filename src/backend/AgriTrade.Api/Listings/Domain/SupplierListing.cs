using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Organizations;

namespace AgriTrade.Api.Listings.Domain;

public sealed class SupplierListing
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string? SupplierSku { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string OriginCountry { get; set; } = string.Empty;
    public string? OriginRegion { get; set; }
    public string? Grade { get; set; }
    public decimal MinimumOrderQuantity { get; set; }
    public decimal? MaximumOrderQuantity { get; set; }
    public Guid UnitOfMeasureId { get; set; }
    public decimal SupplyCapacity { get; set; }
    public string CapacityPeriod { get; set; } = "Monthly";
    public int DispatchLeadTimeDays { get; set; }
    public string ListingVisibility { get; set; } = "Private";
    public string ListingMode { get; set; } = "InStock";
    public string Status { get; set; } = "Draft";
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public Guid CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public long RowVersion { get; set; }

    public Organization Organization { get; set; } = null!;
    public ProductVariant ProductVariant { get; set; } = null!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;
}
