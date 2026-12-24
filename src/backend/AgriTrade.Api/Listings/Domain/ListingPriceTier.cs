namespace AgriTrade.Api.Listings.Domain;

public sealed class ListingPriceTier
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ListingId { get; set; }
    public string PricingModel { get; set; } = "FixedUnit";
    public string CurrencyCode { get; set; } = "INR";
    public decimal? UnitPrice { get; set; }
    public decimal MinimumQuantity { get; set; }
    public decimal? MaximumQuantity { get; set; }
    public DateOnly EffectiveFrom { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? EffectiveTo { get; set; }
    public string ApplicableMarket { get; set; } = "DOMESTIC";
    public bool TaxIncluded { get; set; }
    public string PriceVisibility { get; set; } = "Quotation";
    public string? CommercialTerms { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public SupplierListing Listing { get; set; } = null!;
}
