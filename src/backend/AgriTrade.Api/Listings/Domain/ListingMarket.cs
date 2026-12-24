namespace AgriTrade.Api.Listings.Domain;

public sealed class ListingMarket
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ListingId { get; set; }
    public string MarketCode { get; set; } = "IN";
    public bool DomesticAvailable { get; set; } = true;
    public bool InternationalAvailable { get; set; }
    public string SupportedCurrencyCode { get; set; } = "INR";
    public bool IsActive { get; set; } = true;

    public SupplierListing Listing { get; set; } = null!;
}
