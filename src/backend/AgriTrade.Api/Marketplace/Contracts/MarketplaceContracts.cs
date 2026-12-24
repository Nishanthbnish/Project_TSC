using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Marketplace.Contracts;

/// <summary>Listing search criteria. Price filters and sorts need both a currency and a unit; no FX conversion is applied.</summary>
public sealed class ListingSearchCriteria
{
    [MaxLength(100)] public string? Q { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? SupplierId { get; set; }
    [StringLength(2, MinimumLength = 2)] public string? OriginCountry { get; set; }
    [MaxLength(100)] public string? OriginRegion { get; set; }
    [MaxLength(64)] public string? Grade { get; set; }
    [MaxLength(32)] public string? ListingMode { get; set; }
    public Guid? UnitId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")] public decimal? MaxMoq { get; set; }
    [StringLength(3, MinimumLength = 3)] public string? Currency { get; set; }
    [Range(typeof(decimal), "0", "999999999999")] public decimal? MinPrice { get; set; }
    [Range(typeof(decimal), "0", "999999999999")] public decimal? MaxPrice { get; set; }
    [Range(0, 3650)] public int? MaxLeadTimeDays { get; set; }
    /// <summary>relevance, newest, leadTime, moq, priceAsc or priceDesc.</summary>
    [MaxLength(16)] public string? Sort { get; set; }
}

public sealed class ListingSearchRequest
{
    public const int MaxPageSize = 50;
    [MaxLength(512)] public string? Cursor { get; set; }
    [Range(1, MaxPageSize)] public int PageSize { get; set; } = 20;
    public bool IncludeFacets { get; set; }
}

public sealed record PriceTierView(decimal? UnitPrice, string CurrencyCode, decimal MinimumQuantity, decimal? MaximumQuantity, string PricingModel, bool TaxIncluded);

public sealed record ListingCard(
    Guid Id, string Reference, string Title, string? Description, Guid ProductId, string ProductName, string VariantName, string CategoryName,
    Guid SupplierId, string SupplierName, string OriginCountry, string? OriginRegion, string? Grade, string ListingMode,
    decimal MinimumOrderQuantity, decimal? MaximumOrderQuantity, Guid UnitId, string UnitCode, decimal SupplyCapacity, string CapacityPeriod,
    int DispatchLeadTimeDays, DateTimeOffset? PublishedAtUtc, IReadOnlyList<PriceTierView> Prices);

public sealed record FacetValue(string Value, string Label, int Count);
public sealed record SearchFacets(IReadOnlyList<FacetValue> Categories, IReadOnlyList<FacetValue> Origins, IReadOnlyList<FacetValue> ListingModes);
public sealed record ListingSearchResponse(IReadOnlyList<ListingCard> Items, string? NextCursor, string Sort, SearchFacets? Facets);
public sealed record CompareResponse(IReadOnlyList<ListingCard> Items, int UnavailableCount);

public sealed record SupplierCard(Guid Id, string Reference, string Name, string Country, string? StateOrProvince, string? Description, string? Website, IReadOnlyList<string> BusinessRoles, int VisibleListingCount);
public sealed record SupplierPage(IReadOnlyList<SupplierCard> Items, string? NextCursor);

public sealed record SearchHit(string Type, Guid Id, string Label, string? Reference);
public sealed record GlobalSearchResponse(IReadOnlyList<SearchHit> Items);

public sealed class SaveSearchRequest
{
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
    [Required] public ListingSearchCriteria Criteria { get; set; } = new();
}

public sealed class CreateShortlistRequest
{
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
}

public sealed record SavedListingView(Guid ListingId, bool Available, ListingCard? Listing);
public sealed record SavedSupplierView(Guid SupplierId, bool Available, SupplierCard? Supplier);
public sealed record ShortlistView(Guid Id, string Name, IReadOnlyList<SavedListingView> Items);
public sealed record SavedSearchView(Guid Id, string Name, ListingSearchCriteria Criteria, DateTimeOffset CreatedAtUtc);
