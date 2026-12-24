using AgriTrade.Api.Identity;
using AgriTrade.Api.Inventory.Application;
using AgriTrade.Api.Inventory.Contracts;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/inventory/lots/{lotId:guid}/quality-reviews")]
public sealed class InventoryQualityController(LotQualityService quality, UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> History([FromQuery] Guid organizationId, Guid lotId, CancellationToken cancellationToken)
        => RunAsync(async userId => Ok(new { items = await quality.HistoryAsync(organizationId, lotId, userId, cancellationToken) }));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public Task<IActionResult> Decide([FromQuery] Guid organizationId, Guid lotId, [FromBody] QualityDecisionRequest request, CancellationToken cancellationToken)
        => RunAsync(async userId => Ok(await quality.DecideAsync(organizationId, lotId, userId, request, HttpContext.TraceIdentifier, cancellationToken)));

    private async Task<IActionResult> RunAsync(Func<Guid, Task<IActionResult>> action)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!SessionAssurance.HasCompletedMfa(User)) return Problem("Multi-factor authentication is required.", statusCode: StatusCodes.Status403Forbidden);
        try
        {
            return await action(user.Id);
        }
        catch (InventoryExceptionBase exception)
        {
            return Problem(exception.Message, statusCode: exception switch
            {
                InventoryValidationException => StatusCodes.Status400BadRequest,
                InventoryForbiddenException => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status409Conflict
            });
        }
    }
}
