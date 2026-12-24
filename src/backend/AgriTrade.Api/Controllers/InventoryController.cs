using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Application;
using AgriTrade.Api.Inventory.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/inventory")]
public sealed class InventoryController(InventoryService inventory, AgriTradeDbContext db, UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpPost("warehouses")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateWarehouse([FromQuery] Guid organizationId, [FromBody] CreateWarehouseRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        try
        {
            var warehouse = await inventory.CreateWarehouseAsync(organizationId, user.Id, request, HttpContext.TraceIdentifier, cancellationToken);
            return Created($"/api/v1/inventory/warehouses/{warehouse.Id}", warehouse);
        }
        catch (InventoryExceptionBase exception) { return InventoryProblem(exception); }
    }

    [HttpGet("warehouses")]
    public async Task<IActionResult> ListWarehouses([FromQuery] Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var member = await db.OrganizationMembers.AsNoTracking().AnyAsync(item => item.OrganizationId == organizationId && item.UserId == user.Id && item.Status == "Active", cancellationToken);
        if (!member) return NotFound();

        var items = await db.Warehouses.AsNoTracking().Where(item => item.OrganizationId == organizationId)
            .OrderBy(item => item.Name).Select(item => new WarehouseResponse
            {
                Id = item.Id,
                Reference = item.Reference,
                Name = item.Name,
                WarehouseType = item.WarehouseType,
                OperationalStatus = item.OperationalStatus
            }).ToArrayAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("lots")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateLot([FromQuery] Guid organizationId, [FromBody] CreateInventoryLotRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        try
        {
            var lot = await inventory.CreateLotAsync(organizationId, user.Id, request, HttpContext.TraceIdentifier, cancellationToken);
            return Created($"/api/v1/inventory/lots/{lot.Id}", lot);
        }
        catch (InventoryExceptionBase exception) { return InventoryProblem(exception); }
    }

    [HttpGet("lots")]
    public async Task<IActionResult> ListLots([FromQuery] Guid organizationId, [FromQuery] Guid? warehouseId, [FromQuery] Guid? productVariantId, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var member = await db.OrganizationMembers.AsNoTracking().AnyAsync(item => item.OrganizationId == organizationId && item.UserId == user.Id && item.Status == "Active", cancellationToken);
        if (!member) return NotFound();

        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.InventoryLots.AsNoTracking().Where(item => item.OrganizationId == organizationId);
        if (warehouseId.HasValue) query = query.Where(item => item.WarehouseId == warehouseId.Value);
        if (productVariantId.HasValue) query = query.Where(item => item.ProductVariantId == productVariantId.Value);

        var lots = await query.OrderByDescending(item => item.CreatedAtUtc).ThenByDescending(item => item.Id).Take(pageSize)
            .Select(item => new InventoryLotResponse
            {
                Id = item.Id,
                Reference = item.Reference,
                SupplierBatchNumber = item.SupplierBatchNumber,
                OrganizationId = item.OrganizationId,
                WarehouseId = item.WarehouseId,
                ProductVariantId = item.ProductVariantId,
                PhysicalQuantity = item.PhysicalQuantity,
                ReservedQuantity = item.ReservedQuantity,
                QuarantinedQuantity = item.QuarantinedQuantity,
                DamagedQuantity = item.DamagedQuantity,
                AvailableQuantity = item.AvailableQuantity,
                QualityStatus = item.QualityStatus,
                InventoryStatus = item.InventoryStatus
            }).ToArrayAsync(cancellationToken);
        return Ok(new { items = lots });
    }

    [HttpPost("lots/{lotId:guid}/movements/{movementType}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Adjust(Guid organizationId, Guid lotId, string movementType, [FromBody] InventoryMutationRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        try
        {
            var lot = await inventory.AdjustAsync(organizationId, lotId, user.Id, movementType, request, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(lot);
        }
        catch (InventoryExceptionBase exception) { return InventoryProblem(exception); }
    }

    [HttpPost("lots/{lotId:guid}/reservations")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Reserve(Guid organizationId, Guid lotId, [FromBody] InventoryReservationRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        try
        {
            var reservation = await inventory.ReserveAsync(organizationId, lotId, user.Id, request, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(reservation);
        }
        catch (InventoryExceptionBase exception) { return InventoryProblem(exception); }
    }

    [HttpPost("reservations/{reservationId:guid}/release")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> Release(Guid organizationId, Guid reservationId, [FromBody] InventoryMutationRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        try
        {
            var reservation = await inventory.ReleaseReservationAsync(organizationId, reservationId, user.Id, request.Reason, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(reservation);
        }
        catch (InventoryExceptionBase exception) { return InventoryProblem(exception); }
    }

    private IActionResult InventoryProblem(InventoryExceptionBase exception)
    {
        if (exception is InventoryValidationException) return BadRequest(new { status = exception.Message });
        if (exception is InventoryConflictException) return Conflict(new { status = exception.Message });
        if (exception is InventoryForbiddenException) return StatusCode(403, new { status = exception.Message });
        return Problem(exception.Message);
    }
}
