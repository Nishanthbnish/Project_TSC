using AgriTrade.Api.Identity;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Listings.Contracts;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/listings/{listingId:guid}")]
public sealed class ListingSupplyController(ListingSupplyService supply, UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet("allocations")]
    public Task<IActionResult> Allocations([FromQuery] Guid organizationId, Guid listingId, CancellationToken cancellationToken)
        => RunAsync(async userId => Ok(new { items = await supply.AllocationsAsync(organizationId, listingId, userId, cancellationToken) }));

    [HttpPut("allocations/{lotId:guid}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public Task<IActionResult> SetAllocation([FromQuery] Guid organizationId, Guid listingId, Guid lotId, [FromBody] SetAllocationRequest request, CancellationToken cancellationToken)
        => RunAsync(async userId => Ok(await supply.SetAllocationAsync(organizationId, listingId, lotId, userId, request, HttpContext.TraceIdentifier, cancellationToken)));

    [HttpDelete("allocations/{lotId:guid}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public Task<IActionResult> ReleaseAllocation([FromQuery] Guid organizationId, Guid listingId, Guid lotId, CancellationToken cancellationToken)
        => RunAsync(async userId =>
        {
            await supply.ReleaseAllocationAsync(organizationId, listingId, lotId, userId, HttpContext.TraceIdentifier, cancellationToken);
            return NoContent();
        });

    [HttpPut("markets/{marketCode}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public Task<IActionResult> SetMarket([FromQuery] Guid organizationId, Guid listingId, string marketCode, [FromBody] SetMarketRequest request, CancellationToken cancellationToken)
        => RunAsync(async userId =>
        {
            await supply.SetMarketAsync(organizationId, listingId, marketCode, userId, request, HttpContext.TraceIdentifier, cancellationToken);
            return NoContent();
        });

    [HttpPut("specifications/{attributeId:guid}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public Task<IActionResult> SetSpecification([FromQuery] Guid organizationId, Guid listingId, Guid attributeId, [FromBody] SetSpecificationRequest request, CancellationToken cancellationToken)
        => RunAsync(async userId =>
        {
            await supply.SetSpecificationAsync(organizationId, listingId, attributeId, userId, request, HttpContext.TraceIdentifier, cancellationToken);
            return NoContent();
        });

    private async Task<IActionResult> RunAsync(Func<Guid, Task<IActionResult>> action)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!SessionAssurance.HasCompletedMfa(User)) return Problem("Multi-factor authentication is required.", statusCode: StatusCodes.Status403Forbidden);
        try
        {
            return await action(user.Id);
        }
        catch (ListingExceptionBase exception)
        {
            return Problem(exception.Message, statusCode: exception switch
            {
                ListingValidationException => StatusCodes.Status400BadRequest,
                ListingForbiddenException => StatusCodes.Status403Forbidden,
                ListingNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status409Conflict
            });
        }
    }
}
