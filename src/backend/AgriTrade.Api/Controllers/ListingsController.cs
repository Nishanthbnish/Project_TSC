using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Listings.Contracts;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Listings.Policies;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/listings")]
public sealed class ListingsController(ListingService listingService, AgriTradeDbContext db, UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Create([FromQuery] Guid organizationId, [FromBody] CreateListingRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!ListingAuthorizationPolicy.CanManageListing(User)) return StatusCode(403, new { status = "Supplier listing MFA or commercial role is required." });
        try
        {
            var listing = await listingService.CreateAsync(organizationId, user.Id, request, HttpContext.TraceIdentifier, cancellationToken);
            return Created($"/api/v1/listings/{listing.Id}", Map(listing));
        }
        catch (ListingExceptionBase exception) { return ListingProblem(exception); }
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid organizationId, [FromQuery] string? status, [FromQuery] int pageSize, [FromQuery] string? cursor, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var member = await db.OrganizationMembers.AsNoTracking().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.UserId == user.Id && item.Status == "Active", cancellationToken);
        if (member is null) return NotFound();

        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.SupplierListings.AsNoTracking().Where(item => item.OrganizationId == organizationId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(item => item.Status == status);

        if (!string.IsNullOrWhiteSpace(cursor))
        {
            if (!TryDecodeCursor(cursor, out var cursorDate, out var cursorId)) return BadRequest(new { status = "Invalid listing cursor." });
            query = query.Where(item => item.CreatedAtUtc < cursorDate || (item.CreatedAtUtc == cursorDate && item.Id.CompareTo(cursorId) < 0));
        }

        var items = await query.OrderByDescending(item => item.CreatedAtUtc).ThenByDescending(item => item.Id).Take(pageSize + 1).ToListAsync(cancellationToken);
        var hasMore = items.Count > pageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);
        var next = hasMore && items.Count > 0 ? EncodeCursor(items[^1].CreatedAtUtc, items[^1].Id) : null;
        return Ok(new { items = items.Select(Map).ToArray(), nextCursor = next });
    }

    [HttpGet("{listingId:guid}")]
    public async Task<IActionResult> Get(Guid listingId, [FromQuery] Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var listing = await db.SupplierListings.AsNoTracking().FirstOrDefaultAsync(item => item.Id == listingId && item.OrganizationId == organizationId, cancellationToken);
        if (listing is null) return NotFound();
        var member = await db.OrganizationMembers.AsNoTracking().AnyAsync(item => item.OrganizationId == organizationId && item.UserId == user.Id && item.Status == "Active", cancellationToken);
        if (!member) return NotFound();
        return Ok(Map(listing));
    }

    [HttpPost("{listingId:guid}/prices")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> AddPrice([FromQuery] Guid organizationId, Guid listingId, [FromBody] ListingPriceTierRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!ListingAuthorizationPolicy.CanManageListing(User)) return StatusCode(403, new { status = "Supplier listing MFA or commercial role is required." });
        try
        {
            var tier = await listingService.AddPriceTierAsync(organizationId, listingId, user.Id, request, cancellationToken);
            return Ok(tier);
        }
        catch (ListingExceptionBase exception) { return ListingProblem(exception); }
    }

    [HttpPost("{listingId:guid}/publish")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Publish([FromQuery] Guid organizationId, Guid listingId, [FromBody] ListingReviewRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!ListingAuthorizationPolicy.CanManageListing(User)) return StatusCode(403, new { status = "Supplier listing MFA or commercial role is required." });
        try
        {
            var listing = await listingService.PublishAsync(organizationId, listingId, user.Id, request.Reason, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(Map(listing));
        }
        catch (ListingExceptionBase exception) { return ListingProblem(exception); }
    }

    [HttpPost("{listingId:guid}/pause")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Pause([FromQuery] Guid organizationId, Guid listingId, [FromBody] ListingReviewRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!ListingAuthorizationPolicy.CanManageListing(User)) return StatusCode(403, new { status = "Supplier listing MFA or commercial role is required." });
        try
        {
            var listing = await listingService.PauseAsync(organizationId, listingId, user.Id, request.Reason, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(Map(listing));
        }
        catch (ListingExceptionBase exception) { return ListingProblem(exception); }
    }

    private static ListingResponse Map(SupplierListing listing) => new()
    {
        Id = listing.Id,
        Reference = listing.Reference,
        OrganizationId = listing.OrganizationId,
        ProductVariantId = listing.ProductVariantId,
        SupplierSku = listing.SupplierSku,
        Title = listing.Title,
        Status = listing.Status,
        MinimumOrderQuantity = listing.MinimumOrderQuantity,
        MaximumOrderQuantity = listing.MaximumOrderQuantity,
        ListingMode = listing.ListingMode,
        ListingVisibility = listing.ListingVisibility,
        CreatedAtUtc = listing.CreatedAtUtc
    };

    private IActionResult ListingProblem(ListingExceptionBase exception)
    {
        if (exception is ListingValidationException) return BadRequest(new { status = exception.Message });
        if (exception is ListingConflictException) return Conflict(new { status = exception.Message });
        if (exception is ListingForbiddenException) return StatusCode(403, new { status = exception.Message });
        if (exception is ListingNotFoundException) return NotFound();
        return Problem(exception.Message);
    }

    private static string EncodeCursor(DateTimeOffset timestamp, Guid id)
        => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{timestamp.ToUnixTimeMilliseconds()}|{id:D}"));

    private static bool TryDecodeCursor(string cursor, out DateTimeOffset timestamp, out Guid id)
    {
        timestamp = default; id = default;
        try
        {
            var value = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            var parts = value.Split('|');
            if (parts.Length != 2 || !long.TryParse(parts[0], out var milliseconds) || !Guid.TryParse(parts[1], out id)) return false;
            timestamp = DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
            return true;
        }
        catch (FormatException) { return false; }
    }
}
