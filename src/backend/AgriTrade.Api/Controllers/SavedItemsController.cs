using System.Security.Claims;
using AgriTrade.Api.Marketplace.Application;
using AgriTrade.Api.Marketplace.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/marketplace/saved")]
[EnableRateLimiting("marketplace-search")]
[MarketplaceProblems]
public sealed class SavedItemsController(SavedItemsService saved) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("listings")]
    public async Task<ActionResult<IReadOnlyList<SavedListingView>>> Listings(CancellationToken cancellationToken)
        => Ok(await saved.ListingsAsync(UserId, cancellationToken));

    [HttpPut("listings/{listingId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveListing(Guid listingId, CancellationToken cancellationToken)
    {
        await saved.SaveListingAsync(UserId, listingId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("listings/{listingId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveListing(Guid listingId, CancellationToken cancellationToken)
    {
        await saved.RemoveListingAsync(UserId, listingId, cancellationToken);
        return NoContent();
    }

    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SavedSupplierView>>> Suppliers(CancellationToken cancellationToken)
        => Ok(await saved.SuppliersAsync(UserId, cancellationToken));

    [HttpPut("suppliers/{supplierId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSupplier(Guid supplierId, CancellationToken cancellationToken)
    {
        await saved.SaveSupplierAsync(UserId, supplierId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("suppliers/{supplierId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSupplier(Guid supplierId, CancellationToken cancellationToken)
    {
        await saved.RemoveSupplierAsync(UserId, supplierId, cancellationToken);
        return NoContent();
    }

    [HttpGet("shortlists")]
    public async Task<ActionResult<IReadOnlyList<ShortlistView>>> Shortlists(CancellationToken cancellationToken)
        => Ok(await saved.ShortlistsAsync(UserId, cancellationToken));

    [HttpPost("shortlists")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<ShortlistView>> CreateShortlist(CreateShortlistRequest request, CancellationToken cancellationToken)
        => CreatedAtAction(nameof(Shortlists), await saved.CreateShortlistAsync(UserId, request.Name, cancellationToken));

    [HttpDelete("shortlists/{shortlistId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteShortlist(Guid shortlistId, CancellationToken cancellationToken)
    {
        await saved.DeleteShortlistAsync(UserId, shortlistId, cancellationToken);
        return NoContent();
    }

    [HttpPut("shortlists/{shortlistId:guid}/listings/{listingId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToShortlist(Guid shortlistId, Guid listingId, CancellationToken cancellationToken)
    {
        await saved.AddToShortlistAsync(UserId, shortlistId, listingId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("shortlists/{shortlistId:guid}/listings/{listingId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromShortlist(Guid shortlistId, Guid listingId, CancellationToken cancellationToken)
    {
        await saved.RemoveFromShortlistAsync(UserId, shortlistId, listingId, cancellationToken);
        return NoContent();
    }

    [HttpGet("searches")]
    public async Task<ActionResult<IReadOnlyList<SavedSearchView>>> Searches(CancellationToken cancellationToken)
        => Ok(await saved.SearchesAsync(UserId, cancellationToken));

    [HttpPost("searches")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<SavedSearchView>> SaveSearch(SaveSearchRequest request, CancellationToken cancellationToken)
        => CreatedAtAction(nameof(Searches), await saved.SaveSearchAsync(UserId, request, cancellationToken));

    [HttpDelete("searches/{searchId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSearch(Guid searchId, CancellationToken cancellationToken)
    {
        await saved.DeleteSearchAsync(UserId, searchId, cancellationToken);
        return NoContent();
    }
}
