using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Marketplace.Contracts;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification.Application;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Marketplace.Application;

/// <summary>Read-only marketplace queries. Every listing query starts from <see cref="VisibleListings"/>.</summary>
public sealed class MarketplaceSearchService(AgriTradeDbContext db, TradingEligibilityService eligibility)
{
    private const int FacetLimit = 20;
    private const string Escape = "\\";

    public IQueryable<SupplierListing> VisibleListings(bool authenticated)
    {
        var now = DateTimeOffset.UtcNow;
        var eligible = eligibility.EligibleOrganizationIds("PublishSupplierListing");
        return db.SupplierListings.AsNoTracking().Where(listing => listing.Status == "Active"
            && listing.PublishedAtUtc != null
            && (listing.ExpiresAtUtc == null || listing.ExpiresAtUtc > now)
            && (listing.ListingVisibility == "Public" || (authenticated && listing.ListingVisibility == "Authenticated"))
            && listing.ProductVariant.Status == "Active"
            && listing.ProductVariant.Product.LifecycleStatus == "Active"
            && eligible.Contains(listing.OrganizationId));
    }

    private IQueryable<ListingPriceTier> VisiblePrices(bool authenticated)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return db.ListingPriceTiers.AsNoTracking().Where(tier => tier.IsActive && tier.UnitPrice != null
            && tier.EffectiveFrom <= today && (tier.EffectiveTo == null || tier.EffectiveTo >= today)
            && (tier.PriceVisibility == "Public" || (authenticated && tier.PriceVisibility == "Authenticated")));
    }

    public async Task<ListingSearchResponse> SearchAsync(ListingSearchCriteria criteria, ListingSearchRequest page, bool authenticated, CancellationToken cancellationToken)
    {
        var term = Normalize(criteria.Q);
        var currency = Normalize(criteria.Currency)?.ToUpperInvariant();
        var sort = ResolveSort(criteria.Sort, term);
        var usesPrice = sort is "priceAsc" or "priceDesc" || criteria.MinPrice is not null || criteria.MaxPrice is not null;
        if (usesPrice && (currency is null || criteria.UnitId is null))
            throw MarketplaceException.Invalid("Price filtering and sorting require both currency and unitId.");
        if ((sort == "moq" || criteria.MaxMoq is not null) && criteria.UnitId is null)
            throw MarketplaceException.Invalid("Minimum order quantity filtering and sorting require unitId.");
        if (criteria.MinPrice > criteria.MaxPrice)
            throw MarketplaceException.Invalid("minPrice cannot exceed maxPrice.");

        var query = Filter(criteria, term, currency, usesPrice, sort, authenticated);

        var prices = VisiblePrices(authenticated);
        var exact = term?.ToUpperInvariant();
        var prefix = term is null ? "" : EscapeLike(term) + "%";
        var contains = term is null ? "" : "%" + EscapeLike(term) + "%";
        var ranked = term is not null;
        var rows = query.Select(listing => new SearchRow
        {
            Id = listing.Id,
            Published = listing.PublishedAtUtc!.Value,
            LeadTime = listing.DispatchLeadTimeDays,
            Moq = listing.MinimumOrderQuantity,
            Rank = !ranked ? 0
                : listing.Reference == exact ? 0
                : EF.Functions.ILike(listing.Title, prefix, Escape) ? 1
                : EF.Functions.ILike(listing.Title, contains, Escape) ? 2
                : 3,
            Price = currency == null ? 0m
                : prices.Where(tier => tier.ListingId == listing.Id && tier.CurrencyCode == currency).Min(tier => tier.UnitPrice) ?? 0m
        });

        var fingerprint = Fingerprint(criteria, sort, authenticated);
        if (!string.IsNullOrEmpty(page.Cursor))
        {
            var cursor = DecodeCursor(page.Cursor, fingerprint);
            var id = cursor.Id;
            var published = new DateTimeOffset(cursor.Ticks, TimeSpan.Zero);
            var number = cursor.Number;
            var whole = (int)Math.Clamp(number, int.MinValue, int.MaxValue);
            rows = sort switch
            {
                "newest" => rows.Where(row => row.Published < published || (row.Published == published && row.Id.CompareTo(id) < 0)),
                "relevance" => rows.Where(row => row.Rank > whole || (row.Rank == whole
                    && (row.Published < published || (row.Published == published && row.Id.CompareTo(id) < 0)))),
                "leadTime" => rows.Where(row => row.LeadTime > whole || (row.LeadTime == whole && row.Id.CompareTo(id) > 0)),
                "moq" => rows.Where(row => row.Moq > number || (row.Moq == number && row.Id.CompareTo(id) > 0)),
                "priceAsc" => rows.Where(row => row.Price > number || (row.Price == number && row.Id.CompareTo(id) > 0)),
                _ => rows.Where(row => row.Price < number || (row.Price == number && row.Id.CompareTo(id) < 0))
            };
        }

        rows = sort switch
        {
            "newest" => rows.OrderByDescending(row => row.Published).ThenByDescending(row => row.Id),
            "relevance" => rows.OrderBy(row => row.Rank).ThenByDescending(row => row.Published).ThenByDescending(row => row.Id),
            "leadTime" => rows.OrderBy(row => row.LeadTime).ThenBy(row => row.Id),
            "moq" => rows.OrderBy(row => row.Moq).ThenBy(row => row.Id),
            "priceAsc" => rows.OrderBy(row => row.Price).ThenBy(row => row.Id),
            _ => rows.OrderByDescending(row => row.Price).ThenByDescending(row => row.Id)
        };

        var found = await rows.Take(page.PageSize + 1).ToListAsync(cancellationToken);
        var visible = found.Take(page.PageSize).ToList();
        string? next = null;
        if (found.Count > page.PageSize)
        {
            var last = visible[^1];
            decimal number = sort switch { "relevance" => last.Rank, "leadTime" => last.LeadTime, "moq" => last.Moq, "priceAsc" or "priceDesc" => last.Price, _ => 0m };
            next = EncodeCursor(new Cursor(fingerprint, number, last.Published.UtcTicks, last.Id));
        }

        var cards = await CardsAsync(visible.Select(row => row.Id).ToList(), authenticated, cancellationToken);
        var facets = page.IncludeFacets ? await FacetsAsync(query, cancellationToken) : null;
        return new ListingSearchResponse(cards, next, sort, facets);
    }

    private IQueryable<SupplierListing> Filter(ListingSearchCriteria criteria, string? term, string? currency, bool usesPrice, string sort, bool authenticated)
    {
        var query = VisibleListings(authenticated);
        if (term is not null)
        {
            var reference = term.ToUpperInvariant();
            if (reference.StartsWith("LST-", StringComparison.Ordinal))
            {
                query = query.Where(listing => listing.Reference == reference);
            }
            else
            {
                var pattern = "%" + EscapeLike(term) + "%";
                query = query.Where(listing => EF.Functions.ILike(listing.Title, pattern, Escape)
                    || (listing.Grade != null && EF.Functions.ILike(listing.Grade, pattern, Escape))
                    || EF.Functions.ILike(listing.ProductVariant.Product.CanonicalName, pattern, Escape)
                    || (listing.ProductVariant.Product.ScientificName != null && EF.Functions.ILike(listing.ProductVariant.Product.ScientificName, pattern, Escape))
                    || db.ProductAliases.Any(alias => alias.ProductId == listing.ProductVariant.ProductId && alias.IsActive && EF.Functions.ILike(alias.Alias, pattern, Escape))
                    || EF.Functions.ILike(listing.Organization.TradingName, pattern, Escape));
            }
        }

        if (criteria.CategoryId is { } category)
            query = query.Where(listing => listing.ProductVariant.Product.CategoryId == category || listing.ProductVariant.Product.Category.ParentCategoryId == category);
        if (criteria.ProductId is { } product) query = query.Where(listing => listing.ProductVariant.ProductId == product);
        if (criteria.SupplierId is { } supplier) query = query.Where(listing => listing.OrganizationId == supplier);
        if (Normalize(criteria.OriginCountry)?.ToUpperInvariant() is { } country) query = query.Where(listing => listing.OriginCountry.ToUpper() == country);
        if (Normalize(criteria.OriginRegion) is { } region)
        {
            var pattern = EscapeLike(region);
            query = query.Where(listing => listing.OriginRegion != null && EF.Functions.ILike(listing.OriginRegion, pattern, Escape));
        }
        if (Normalize(criteria.Grade) is { } grade)
        {
            var pattern = EscapeLike(grade);
            query = query.Where(listing => listing.Grade != null && EF.Functions.ILike(listing.Grade, pattern, Escape));
        }
        if (Normalize(criteria.ListingMode) is { } mode) query = query.Where(listing => listing.ListingMode == mode);
        if (criteria.MaxLeadTimeDays is { } leadTime) query = query.Where(listing => listing.DispatchLeadTimeDays <= leadTime);

        if (criteria.MaxMoq is { } moq)
        {
            var unit = criteria.UnitId!.Value;
            // A MOQ sort compares raw quantities, so it cannot mix units.
            query = sort == "moq"
                ? query.Where(listing => listing.MinimumOrderQuantity <= moq)
                : query.Where(listing => (listing.UnitOfMeasureId == unit && listing.MinimumOrderQuantity <= moq)
                    || db.UnitConversions.Any(conversion => conversion.IsActive && conversion.FromUnitId == listing.UnitOfMeasureId
                        && conversion.ToUnitId == unit && listing.MinimumOrderQuantity * conversion.MultiplicationFactor <= moq));
        }

        if (sort == "moq" || usesPrice)
        {
            var unit = criteria.UnitId!.Value;
            query = query.Where(listing => listing.UnitOfMeasureId == unit);
        }

        if (usesPrice)
        {
            // Only prices the caller may see take part, so hidden prices cannot be inferred.
            var priced = VisiblePrices(authenticated).Where(tier => tier.CurrencyCode == currency);
            if (criteria.MinPrice is { } min) priced = priced.Where(tier => tier.UnitPrice >= min);
            if (criteria.MaxPrice is { } max) priced = priced.Where(tier => tier.UnitPrice <= max);
            query = query.Where(listing => priced.Any(tier => tier.ListingId == listing.Id));
        }

        return query;
    }

    private static async Task<SearchFacets> FacetsAsync(IQueryable<SupplierListing> query, CancellationToken cancellationToken)
    {
        var categories = await query
            .GroupBy(listing => new { listing.ProductVariant.Product.CategoryId, listing.ProductVariant.Product.Category.Name })
            .Select(group => new { group.Key.CategoryId, group.Key.Name, Count = group.Count() })
            .OrderByDescending(item => item.Count).ThenBy(item => item.Name).Take(FacetLimit).ToListAsync(cancellationToken);
        var origins = await query.GroupBy(listing => listing.OriginCountry)
            .Select(group => new { Value = group.Key, Count = group.Count() })
            .OrderByDescending(item => item.Count).ThenBy(item => item.Value).Take(FacetLimit).ToListAsync(cancellationToken);
        var modes = await query.GroupBy(listing => listing.ListingMode)
            .Select(group => new { Value = group.Key, Count = group.Count() })
            .OrderByDescending(item => item.Count).ThenBy(item => item.Value).Take(FacetLimit).ToListAsync(cancellationToken);

        return new SearchFacets(
            categories.Select(item => new FacetValue(item.CategoryId.ToString(), item.Name, item.Count)).ToList(),
            origins.Select(item => new FacetValue(item.Value, item.Value, item.Count)).ToList(),
            modes.Select(item => new FacetValue(item.Value, item.Value, item.Count)).ToList());
    }

    /// <summary>Returns cards for the currently visible subset of the ids, in the requested order.</summary>
    public async Task<IReadOnlyList<ListingCard>> CardsAsync(IReadOnlyList<Guid> ids, bool authenticated, CancellationToken cancellationToken)
    {
        if (ids.Count == 0) return [];
        var listings = await VisibleListings(authenticated).Where(listing => ids.Contains(listing.Id))
            .Select(listing => new
            {
                listing.Id, listing.Reference, listing.Title, listing.Description,
                listing.ProductVariant.ProductId, ProductName = listing.ProductVariant.Product.CanonicalName,
                VariantName = listing.ProductVariant.Name, CategoryName = listing.ProductVariant.Product.Category.Name,
                SupplierId = listing.OrganizationId, SupplierName = listing.Organization.TradingName,
                listing.OriginCountry, listing.OriginRegion, listing.Grade, listing.ListingMode, listing.MinimumOrderQuantity,
                listing.MaximumOrderQuantity, UnitId = listing.UnitOfMeasureId, UnitCode = listing.UnitOfMeasure.Code,
                listing.SupplyCapacity, listing.CapacityPeriod, listing.DispatchLeadTimeDays, listing.PublishedAtUtc
            }).ToListAsync(cancellationToken);
        var tiers = await VisiblePrices(authenticated).Where(tier => ids.Contains(tier.ListingId))
            .OrderBy(tier => tier.CurrencyCode).ThenBy(tier => tier.MinimumQuantity)
            .ToListAsync(cancellationToken);
        var prices = tiers.ToLookup(tier => tier.ListingId, tier => new PriceTierView(tier.UnitPrice, tier.CurrencyCode, tier.MinimumQuantity, tier.MaximumQuantity, tier.PricingModel, tier.TaxIncluded));
        var byId = listings.ToDictionary(item => item.Id);

        return ids.Where(byId.ContainsKey).Select(id =>
        {
            var item = byId[id];
            return new ListingCard(item.Id, item.Reference, item.Title, item.Description, item.ProductId, item.ProductName, item.VariantName,
                item.CategoryName, item.SupplierId, item.SupplierName, item.OriginCountry, item.OriginRegion, item.Grade, item.ListingMode,
                item.MinimumOrderQuantity, item.MaximumOrderQuantity, item.UnitId, item.UnitCode, item.SupplyCapacity, item.CapacityPeriod,
                item.DispatchLeadTimeDays, item.PublishedAtUtc, prices[id].ToList());
        }).ToList();
    }

    public async Task<CompareResponse> CompareAsync(IReadOnlyList<Guid> ids, bool authenticated, CancellationToken cancellationToken)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count is < 2 or > 5) throw MarketplaceException.Invalid("Compare between 2 and 5 distinct listings.");
        var cards = await CardsAsync(distinct, authenticated, cancellationToken);
        return new CompareResponse(cards, distinct.Count - cards.Count);
    }

    private IQueryable<Organization> Suppliers()
    {
        var eligible = eligibility.EligibleOrganizationIds("PublishSupplierListing");
        return db.Organizations.AsNoTracking().Where(organization => eligible.Contains(organization.Id));
    }

    public async Task<SupplierPage> SuppliersAsync(string? q, string? country, string? cursor, int pageSize, bool authenticated, CancellationToken cancellationToken)
    {
        var query = Suppliers();
        if (Normalize(q) is { } term)
        {
            var pattern = "%" + EscapeLike(term) + "%";
            query = query.Where(organization => EF.Functions.ILike(organization.TradingName, pattern, Escape));
        }
        if (Normalize(country) is { } value)
        {
            var pattern = EscapeLike(value);
            query = query.Where(organization => EF.Functions.ILike(organization.Country, pattern, Escape));
        }

        var fingerprint = Fingerprint(new { q, country }, "supplier", authenticated);
        if (!string.IsNullOrEmpty(cursor))
        {
            var after = DecodeCursor(cursor, fingerprint).Id;
            query = query.Where(organization => organization.Id.CompareTo(after) > 0);
        }

        var ids = await query.OrderBy(organization => organization.Id).Select(organization => organization.Id).Take(pageSize + 1).ToListAsync(cancellationToken);
        var next = ids.Count > pageSize ? EncodeCursor(new Cursor(fingerprint, 0, 0, ids[pageSize - 1])) : null;
        return new SupplierPage(await SupplierCardsAsync(ids.Take(pageSize).ToList(), authenticated, cancellationToken), next);
    }

    public async Task<IReadOnlyList<SupplierCard>> SupplierCardsAsync(IReadOnlyList<Guid> ids, bool authenticated, CancellationToken cancellationToken)
    {
        if (ids.Count == 0) return [];
        var listings = VisibleListings(authenticated);
        var suppliers = await Suppliers().Where(organization => ids.Contains(organization.Id))
            .Select(organization => new
            {
                organization.Id, organization.Reference, organization.TradingName, organization.Country, organization.StateOrProvince,
                organization.Description, organization.Website,
                Count = listings.Count(listing => listing.OrganizationId == organization.Id)
            }).ToListAsync(cancellationToken);
        var roles = (await db.OrganizationBusinessRoles.AsNoTracking()
                .Where(role => ids.Contains(role.OrganizationId) && role.Status == "Approved")
                .OrderBy(role => role.Role).ToListAsync(cancellationToken))
            .ToLookup(role => role.OrganizationId, role => role.Role);
        var byId = suppliers.ToDictionary(item => item.Id);

        return ids.Where(byId.ContainsKey).Select(id =>
        {
            var item = byId[id];
            return new SupplierCard(item.Id, item.Reference, item.TradingName, item.Country, item.StateOrProvince, item.Description, item.Website, roles[id].ToList(), item.Count);
        }).ToList();
    }

    /// <summary>Exact references first, then visible listings, suppliers, products and categories.</summary>
    public async Task<GlobalSearchResponse> GlobalAsync(string? q, Guid? userId, CancellationToken cancellationToken)
    {
        var term = Normalize(q);
        if (term is null || term.Length < 2 || term.Length > 100) throw MarketplaceException.Invalid("Enter between 2 and 100 characters.");
        var reference = term.ToUpperInvariant();
        var pattern = "%" + EscapeLike(term) + "%";
        var hits = new List<SearchHit>();
        var listings = VisibleListings(userId is not null);

        if (reference.StartsWith("LST-", StringComparison.Ordinal))
        {
            hits.AddRange((await listings.Where(item => item.Reference == reference).Select(item => new { item.Id, item.Title, item.Reference }).ToListAsync(cancellationToken))
                .Select(item => new SearchHit("Listing", item.Id, item.Title, item.Reference)));
            return new GlobalSearchResponse(hits);
        }

        if (reference.StartsWith("VER-", StringComparison.Ordinal) || reference.StartsWith("LOT-", StringComparison.Ordinal) || reference.StartsWith("WH-", StringComparison.Ordinal))
        {
            if (userId is not { } actor) return new GlobalSearchResponse(hits);
            var mine = db.OrganizationMembers.Where(member => member.UserId == actor && member.Status == "Active").Select(member => member.OrganizationId);
            hits.AddRange((await db.VerificationApplications.AsNoTracking().Where(item => item.Reference == reference && mine.Contains(item.OrganizationId))
                .Select(item => new { item.Id, item.Status, item.Reference }).ToListAsync(cancellationToken))
                .Select(item => new SearchHit("VerificationApplication", item.Id, item.Status, item.Reference)));
            hits.AddRange((await db.InventoryLots.AsNoTracking().Where(item => item.Reference == reference && mine.Contains(item.OrganizationId))
                .Select(item => new { item.Id, item.InventoryStatus, item.Reference }).ToListAsync(cancellationToken))
                .Select(item => new SearchHit("InventoryLot", item.Id, item.InventoryStatus, item.Reference)));
            hits.AddRange((await db.Warehouses.AsNoTracking().Where(item => item.Reference == reference && mine.Contains(item.OrganizationId))
                .Select(item => new { item.Id, item.Name, item.Reference }).ToListAsync(cancellationToken))
                .Select(item => new SearchHit("Warehouse", item.Id, item.Name, item.Reference)));
            return new GlobalSearchResponse(hits);
        }

        hits.AddRange((await listings.Where(item => EF.Functions.ILike(item.Title, pattern, Escape)).OrderBy(item => item.Title).ThenBy(item => item.Id).Take(5)
                .Select(item => new { item.Id, item.Title, item.Reference }).ToListAsync(cancellationToken))
            .Select(item => new SearchHit("Listing", item.Id, item.Title, item.Reference)));
        hits.AddRange((await Suppliers().Where(item => EF.Functions.ILike(item.TradingName, pattern, Escape)).OrderBy(item => item.TradingName).ThenBy(item => item.Id).Take(5)
                .Select(item => new { item.Id, item.TradingName, item.Reference }).ToListAsync(cancellationToken))
            .Select(item => new SearchHit("Supplier", item.Id, item.TradingName, item.Reference)));
        hits.AddRange((await db.MasterProducts.AsNoTracking().Where(item => item.LifecycleStatus == "Active" && EF.Functions.ILike(item.CanonicalName, pattern, Escape))
                .OrderBy(item => item.CanonicalName).ThenBy(item => item.Id).Take(5)
                .Select(item => new { item.Id, item.CanonicalName, item.Reference }).ToListAsync(cancellationToken))
            .Select(item => new SearchHit("Product", item.Id, item.CanonicalName, item.Reference)));
        hits.AddRange((await db.ProductCategories.AsNoTracking().Where(item => item.IsActive && EF.Functions.ILike(item.Name, pattern, Escape))
                .OrderBy(item => item.Name).ThenBy(item => item.Id).Take(5)
                .Select(item => new { item.Id, item.Name, item.Code }).ToListAsync(cancellationToken))
            .Select(item => new SearchHit("Category", item.Id, item.Name, item.Code)));
        return new GlobalSearchResponse(hits);
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string EscapeLike(string value) => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static string ResolveSort(string? requested, string? term)
    {
        var sort = Normalize(requested) ?? (term is null ? "newest" : "relevance");
        string[] allowed = ["relevance", "newest", "leadTime", "moq", "priceAsc", "priceDesc"];
        sort = allowed.FirstOrDefault(item => item.Equals(sort, StringComparison.OrdinalIgnoreCase))
            ?? throw MarketplaceException.Invalid("Unsupported sort.");
        return sort == "relevance" && term is null ? "newest" : sort;
    }

    private static string Fingerprint(object criteria, string sort, bool authenticated)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{JsonSerializer.Serialize(criteria)}|{sort}|{authenticated}")), 0, 12);

    private static string EncodeCursor(Cursor cursor) => Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(cursor));

    private static Cursor DecodeCursor(string value, string fingerprint)
    {
        try
        {
            var cursor = JsonSerializer.Deserialize<Cursor>(Base64Url.DecodeFromChars(value));
            if (cursor is not null && cursor.Fingerprint == fingerprint && cursor.Ticks >= 0 && cursor.Ticks <= DateTimeOffset.MaxValue.Ticks)
                return cursor;
        }
        catch (Exception exception) when (exception is FormatException or JsonException) { }
        throw MarketplaceException.Invalid("The cursor is invalid for these filters.");
    }

    private sealed record Cursor(string Fingerprint, decimal Number, long Ticks, Guid Id);

    private sealed class SearchRow
    {
        public Guid Id { get; init; }
        public DateTimeOffset Published { get; init; }
        public int LeadTime { get; init; }
        public decimal Moq { get; init; }
        public int Rank { get; init; }
        public decimal Price { get; init; }
    }
}
