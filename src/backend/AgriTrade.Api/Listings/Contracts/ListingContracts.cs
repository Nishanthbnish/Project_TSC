using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Listings.Contracts;

public sealed class CreateListingRequest
{
    [Required] public Guid ProductVariantId { get; set; }
    [MaxLength(64)] public string? SupplierSku { get; set; }
    [Required, MaxLength(255)] public string Title { get; set; } = string.Empty;
    [MaxLength(4000)] public string? Description { get; set; }
    [Required, MaxLength(2)] public string OriginCountry { get; set; } = "IN";
    [MaxLength(128)] public string? OriginRegion { get; set; }
    [MaxLength(64)] public string? Grade { get; set; }
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal MinimumOrderQuantity { get; set; }
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal? MaximumOrderQuantity { get; set; }
    [Required] public Guid UnitOfMeasureId { get; set; }
    [Range(typeof(decimal), "0", "1000000000")] public decimal SupplyCapacity { get; set; }
    [Required, MaxLength(32)] public string CapacityPeriod { get; set; } = "Monthly";
    [Range(0, 3650)] public int DispatchLeadTimeDays { get; set; }
    [Required, MaxLength(32)] public string ListingMode { get; set; } = "InStock";
    [Required, MaxLength(32)] public string ListingVisibility { get; set; } = "Private";
}

public sealed class ListingResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public Guid ProductVariantId { get; init; }
    public string? SupplierSku { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal MinimumOrderQuantity { get; init; }
    public decimal? MaximumOrderQuantity { get; init; }
    public string ListingMode { get; init; } = string.Empty;
    public string ListingVisibility { get; init; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; init; }
}

public sealed class ListingPriceTierRequest
{
    [Required, MaxLength(32)] public string PricingModel { get; set; } = "FixedUnit";
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "INR";
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal? UnitPrice { get; set; }
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal MinimumQuantity { get; set; }
    [Range(typeof(decimal), "0.000001", "1000000000")] public decimal? MaximumQuantity { get; set; }
    public DateOnly EffectiveFrom { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? EffectiveTo { get; set; }
    [Required, MaxLength(32)] public string ApplicableMarket { get; set; } = "DOMESTIC";
    public bool TaxIncluded { get; set; }
    [Required, MaxLength(32)] public string PriceVisibility { get; set; } = "Quotation";
    [MaxLength(2000)] public string? CommercialTerms { get; set; }
}

public sealed class ListingReviewRequest
{
    [Required, MaxLength(32)] public string Action { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Reason { get; set; }
}
