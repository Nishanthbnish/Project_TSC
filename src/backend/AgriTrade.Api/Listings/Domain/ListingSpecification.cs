using AgriTrade.Api.Catalog.Domain;

namespace AgriTrade.Api.Listings.Domain;

public sealed class ListingSpecification
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ListingId { get; set; }
    public Guid AttributeDefinitionId { get; set; }
    public string? TextValue { get; set; }
    public int? IntegerValue { get; set; }
    public decimal? DecimalValue { get; set; }
    public bool? BooleanValue { get; set; }
    public DateOnly? DateValue { get; set; }
    public Guid? OptionId { get; set; }
    public decimal? MinimumNumericValue { get; set; }
    public decimal? MaximumNumericValue { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public SupplierListing Listing { get; set; } = null!;
    public AttributeDefinition AttributeDefinition { get; set; } = null!;
    public AttributeOption? Option { get; set; }
}
