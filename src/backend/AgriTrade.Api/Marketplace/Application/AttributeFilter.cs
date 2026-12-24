using System.Globalization;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Listings.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Marketplace.Application;

/// <summary>
/// Typed specification filters in the form CODE:value or CODE:min..max. A listing's own specification wins;
/// otherwise the catalog value of its product or variant applies.
/// </summary>
internal static class AttributeFilter
{
    public static async Task<IQueryable<SupplierListing>> ApplyAsync(AgriTradeDbContext db, IQueryable<SupplierListing> query,
        string code, string value, bool unknownIsEmpty, CancellationToken cancellationToken)
    {
        var normalized = code.Trim().ToUpperInvariant();
        var definitions = await db.AttributeDefinitions.AsNoTracking()
            .Where(item => item.Code == normalized && item.IsActive && item.IsFilterable)
            .Select(item => new { item.Id, item.DataType }).ToListAsync(cancellationToken);
        if (definitions.Count == 0)
        {
            return unknownIsEmpty ? query.Where(listing => false) : throw MarketplaceException.Invalid($"Unknown or non-filterable attribute: {normalized}.");
        }

        var dataType = definitions[0].DataType;
        var ids = definitions.Where(item => item.DataType == dataType).Select(item => item.Id).ToList();

        var own = db.ListingSpecifications.Where(item => ids.Contains(item.AttributeDefinitionId)).Select(item => new Row
        {
            OwnerId = item.ListingId, VariantId = null, Text = item.TextValue, Integer = item.IntegerValue, Number = item.DecimalValue,
            Flag = item.BooleanValue, Date = item.DateValue, OptionCode = item.Option!.Code, OptionName = item.Option!.DisplayName,
            Minimum = item.MinimumNumericValue, Maximum = item.MaximumNumericValue
        });
        var catalog = db.ProductAttributeValues.Where(item => ids.Contains(item.AttributeDefinitionId)).Select(item => new Row
        {
            OwnerId = item.ProductId, VariantId = item.VariantId, Text = item.TextValue, Integer = item.IntegerValue, Number = item.DecimalValue,
            Flag = item.BooleanValue, Date = item.DateValue, OptionCode = item.Option!.Code, OptionName = item.Option!.DisplayName,
            Minimum = item.MinimumNumericValue, Maximum = item.MaximumNumericValue
        });

        var matchingOwn = Match(own, dataType, value.Trim());
        var matchingCatalog = Match(catalog, dataType, value.Trim());
        return query.Where(listing => matchingOwn.Any(row => row.OwnerId == listing.Id)
            || (!db.ListingSpecifications.Any(item => item.ListingId == listing.Id && ids.Contains(item.AttributeDefinitionId))
                && matchingCatalog.Any(row => row.OwnerId == listing.ProductVariant.ProductId && (row.VariantId == null || row.VariantId == listing.ProductVariantId))));
    }

    private static IQueryable<Row> Match(IQueryable<Row> rows, string dataType, string value)
    {
        var exact = value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        switch (dataType)
        {
            case "Text":
                return rows.Where(row => EF.Functions.ILike(row.Text!, exact, "\\"));
            case "SingleSelection" or "MultipleSelection":
                return rows.Where(row => EF.Functions.ILike(row.OptionCode!, exact, "\\") || EF.Functions.ILike(row.OptionName!, exact, "\\"));
            case "Boolean":
                if (!bool.TryParse(value, out var flag)) throw Invalid(dataType);
                return rows.Where(row => row.Flag == flag);
            case "Date":
                var (from, to) = Range(value, text => DateOnly.TryParseExact(text, "yyyy-MM-dd", out var date) ? date : (DateOnly?)null, dataType);
                if (from is { } first) rows = rows.Where(row => row.Date >= first);
                if (to is { } last) rows = rows.Where(row => row.Date <= last);
                return rows;
            default:
                var (min, max) = Range(value, text => decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : (decimal?)null, dataType);
                // A declared range must lie entirely inside the requested range, so the buyer's limit is guaranteed.
                if (min is { } low) rows = rows.Where(row => (row.Number ?? row.Integer ?? row.Minimum) >= low);
                if (max is { } high) rows = rows.Where(row => (row.Number ?? row.Integer ?? row.Maximum) <= high);
                return rows;
        }
    }

    private static (T? From, T? To) Range<T>(string value, Func<string, T?> parse, string dataType) where T : struct
    {
        var parts = value.Split("..");
        if (parts.Length > 2 || parts.All(part => part.Length == 0)) throw Invalid(dataType);
        T? Read(string text) => text.Length == 0 ? null : parse(text) ?? throw Invalid(dataType);
        var from = Read(parts[0]);
        return (from, parts.Length == 1 ? from : Read(parts[1]));
    }

    private static MarketplaceException Invalid(string dataType) => MarketplaceException.Invalid($"Invalid {dataType} attribute filter value.");

    private sealed class Row
    {
        public Guid OwnerId { get; init; }
        public Guid? VariantId { get; init; }
        public string? Text { get; init; }
        public int? Integer { get; init; }
        public decimal? Number { get; init; }
        public bool? Flag { get; init; }
        public DateOnly? Date { get; init; }
        public string? OptionCode { get; init; }
        public string? OptionName { get; init; }
        public decimal? Minimum { get; init; }
        public decimal? Maximum { get; init; }
    }
}
