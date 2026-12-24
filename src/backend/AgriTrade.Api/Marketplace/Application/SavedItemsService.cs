using System.Text.Json;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Marketplace.Contracts;
using AgriTrade.Api.Marketplace.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AgriTrade.Api.Marketplace.Application;

/// <summary>Private per-user saved items. Visibility is re-evaluated on every read.</summary>
public sealed class SavedItemsService(AgriTradeDbContext db, MarketplaceSearchService search)
{
    private const int MaxSaved = 100;
    private const int MaxShortlists = 20;

    public async Task<IReadOnlyList<SavedListingView>> ListingsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var ids = await db.SavedListings.AsNoTracking().Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAtUtc).Select(item => item.ListingId).Take(MaxSaved).ToListAsync(cancellationToken);
        return await ViewsAsync(ids, cancellationToken);
    }

    public async Task SaveListingAsync(Guid userId, Guid listingId, CancellationToken cancellationToken)
    {
        await EnsureVisibleAsync(listingId, cancellationToken);
        if (await db.SavedListings.AnyAsync(item => item.UserId == userId && item.ListingId == listingId, cancellationToken)) return;
        await EnsureBelowLimitAsync(db.SavedListings.Where(item => item.UserId == userId), MaxSaved, cancellationToken);
        db.SavedListings.Add(new SavedListing { UserId = userId, ListingId = listingId });
        await SaveIgnoringDuplicateAsync(cancellationToken);
    }

    public Task RemoveListingAsync(Guid userId, Guid listingId, CancellationToken cancellationToken)
        => db.SavedListings.Where(item => item.UserId == userId && item.ListingId == listingId).ExecuteDeleteAsync(cancellationToken);

    public async Task<IReadOnlyList<SavedSupplierView>> SuppliersAsync(Guid userId, CancellationToken cancellationToken)
    {
        var ids = await db.SavedSuppliers.AsNoTracking().Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAtUtc).Select(item => item.OrganizationId).Take(MaxSaved).ToListAsync(cancellationToken);
        var cards = (await search.SupplierCardsAsync(ids, true, cancellationToken)).ToDictionary(item => item.Id);
        return ids.Select(id => new SavedSupplierView(id, cards.ContainsKey(id), cards.GetValueOrDefault(id))).ToList();
    }

    public async Task SaveSupplierAsync(Guid userId, Guid organizationId, CancellationToken cancellationToken)
    {
        if ((await search.SupplierCardsAsync([organizationId], true, cancellationToken)).Count == 0)
            throw MarketplaceException.NotFound("Supplier not found.");
        if (await db.SavedSuppliers.AnyAsync(item => item.UserId == userId && item.OrganizationId == organizationId, cancellationToken)) return;
        await EnsureBelowLimitAsync(db.SavedSuppliers.Where(item => item.UserId == userId), MaxSaved, cancellationToken);
        db.SavedSuppliers.Add(new SavedSupplier { UserId = userId, OrganizationId = organizationId });
        await SaveIgnoringDuplicateAsync(cancellationToken);
    }

    public Task RemoveSupplierAsync(Guid userId, Guid organizationId, CancellationToken cancellationToken)
        => db.SavedSuppliers.Where(item => item.UserId == userId && item.OrganizationId == organizationId).ExecuteDeleteAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistView>> ShortlistsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var shortlists = await db.Shortlists.AsNoTracking().Include(item => item.Items)
            .Where(item => item.UserId == userId).OrderBy(item => item.Name).Take(MaxShortlists).ToListAsync(cancellationToken);
        var ids = shortlists.SelectMany(item => item.Items).Select(item => item.ListingId).Distinct().ToList();
        var views = (await ViewsAsync(ids, cancellationToken)).ToDictionary(item => item.ListingId);
        return shortlists.Select(list => new ShortlistView(list.Id, list.Name,
            list.Items.OrderBy(item => item.CreatedAtUtc).Select(item => views[item.ListingId]).ToList())).ToList();
    }

    public async Task<ShortlistView> CreateShortlistAsync(Guid userId, string name, CancellationToken cancellationToken)
    {
        var trimmed = RequireName(name);
        await EnsureBelowLimitAsync(db.Shortlists.Where(item => item.UserId == userId), MaxShortlists, cancellationToken);
        var shortlist = new Shortlist { UserId = userId, Name = trimmed };
        db.Shortlists.Add(shortlist);
        await SaveOrConflictAsync("A shortlist with this name already exists.", cancellationToken);
        return new ShortlistView(shortlist.Id, shortlist.Name, []);
    }

    public async Task DeleteShortlistAsync(Guid userId, Guid shortlistId, CancellationToken cancellationToken)
    {
        if (await db.Shortlists.Where(item => item.Id == shortlistId && item.UserId == userId).ExecuteDeleteAsync(cancellationToken) == 0)
            throw MarketplaceException.NotFound("Shortlist not found.");
    }

    public async Task AddToShortlistAsync(Guid userId, Guid shortlistId, Guid listingId, CancellationToken cancellationToken)
    {
        await EnsureOwnedShortlistAsync(userId, shortlistId, cancellationToken);
        await EnsureVisibleAsync(listingId, cancellationToken);
        if (await db.ShortlistItems.AnyAsync(item => item.ShortlistId == shortlistId && item.ListingId == listingId, cancellationToken)) return;
        await EnsureBelowLimitAsync(db.ShortlistItems.Where(item => item.ShortlistId == shortlistId), MaxSaved, cancellationToken);
        db.ShortlistItems.Add(new ShortlistItem { ShortlistId = shortlistId, ListingId = listingId });
        await SaveIgnoringDuplicateAsync(cancellationToken);
    }

    public async Task RemoveFromShortlistAsync(Guid userId, Guid shortlistId, Guid listingId, CancellationToken cancellationToken)
    {
        await EnsureOwnedShortlistAsync(userId, shortlistId, cancellationToken);
        await db.ShortlistItems.Where(item => item.ShortlistId == shortlistId && item.ListingId == listingId).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SavedSearchView>> SearchesAsync(Guid userId, CancellationToken cancellationToken)
        => (await db.SavedSearches.AsNoTracking().Where(item => item.UserId == userId).OrderBy(item => item.Name).Take(MaxSaved).ToListAsync(cancellationToken))
            .Select(View).ToList();

    public async Task<SavedSearchView> SaveSearchAsync(Guid userId, SaveSearchRequest request, CancellationToken cancellationToken)
    {
        var name = RequireName(request.Name);
        await EnsureBelowLimitAsync(db.SavedSearches.Where(item => item.UserId == userId), MaxSaved, cancellationToken);
        var saved = new SavedSearch { UserId = userId, Name = name, CriteriaJson = JsonSerializer.Serialize(request.Criteria) };
        db.SavedSearches.Add(saved);
        await SaveOrConflictAsync("A saved search with this name already exists.", cancellationToken);
        return View(saved);
    }

    public async Task DeleteSearchAsync(Guid userId, Guid searchId, CancellationToken cancellationToken)
    {
        if (await db.SavedSearches.Where(item => item.Id == searchId && item.UserId == userId).ExecuteDeleteAsync(cancellationToken) == 0)
            throw MarketplaceException.NotFound("Saved search not found.");
    }

    private static SavedSearchView View(SavedSearch item)
        => new(item.Id, item.Name, JsonSerializer.Deserialize<ListingSearchCriteria>(item.CriteriaJson) ?? new(), item.CreatedAtUtc);

    private async Task<IReadOnlyList<SavedListingView>> ViewsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var cards = (await search.CardsAsync(ids, true, cancellationToken)).ToDictionary(item => item.Id);
        return ids.Select(id => new SavedListingView(id, cards.ContainsKey(id), cards.GetValueOrDefault(id))).ToList();
    }

    private async Task EnsureVisibleAsync(Guid listingId, CancellationToken cancellationToken)
    {
        if (!await search.VisibleListings(true).AnyAsync(item => item.Id == listingId, cancellationToken))
            throw MarketplaceException.NotFound("Listing not found.");
    }

    private async Task EnsureOwnedShortlistAsync(Guid userId, Guid shortlistId, CancellationToken cancellationToken)
    {
        if (!await db.Shortlists.AnyAsync(item => item.Id == shortlistId && item.UserId == userId, cancellationToken))
            throw MarketplaceException.NotFound("Shortlist not found.");
    }

    private static string RequireName(string name)
        => string.IsNullOrWhiteSpace(name) ? throw MarketplaceException.Invalid("A name is required.") : name.Trim();

    private static async Task EnsureBelowLimitAsync<T>(IQueryable<T> query, int limit, CancellationToken cancellationToken)
    {
        if (await query.CountAsync(cancellationToken) >= limit) throw MarketplaceException.Conflict($"The limit of {limit} saved items has been reached.");
    }

    private async Task SaveIgnoringDuplicateAsync(CancellationToken cancellationToken)
    {
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }) { db.ChangeTracker.Clear(); }
    }

    private async Task SaveOrConflictAsync(string message, CancellationToken cancellationToken)
    {
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw MarketplaceException.Conflict(message);
        }
    }
}
