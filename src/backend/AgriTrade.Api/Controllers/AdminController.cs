using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgriTrade.Api.Controllers;

public sealed class DevelopmentAdminProvisionRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(64)] public string Role { get; set; } = string.Empty;
}

[ApiController]
[Route("api/v1/admin")]
public sealed class AdminController(
    IHostEnvironment environment,
    IConfiguration configuration,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    AgriTradeDbContext dbContext) : ControllerBase
{
    private static readonly HashSet<string> PlatformRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "PlatformSuperAdministrator", "CatalogAdministrator", "VerificationAdministrator", "ComplianceAdministrator", "SupportAdministrator", "ReadOnlyAuditor"
    };

    [HttpPost("development/provision")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Provision([FromBody] DevelopmentAdminProvisionRequest request)
    {
        if (!environment.IsDevelopment())
            return NotFound();

        var provisionKey = configuration["ADMIN_PROVISIONING_KEY"];
        if (string.IsNullOrWhiteSpace(provisionKey))
            return StatusCode(503, new { status = "Local administrator provisioning key is not configured." });

        var suppliedKey = Request.Headers["X-AgriTrade-Admin-Provision-Key"].ToString();
        var keyBytes = System.Text.Encoding.UTF8.GetBytes(provisionKey);
        var suppliedBytes = System.Text.Encoding.UTF8.GetBytes(suppliedKey);
        if (keyBytes.Length != suppliedBytes.Length || !CryptographicOperations.FixedTimeEquals(keyBytes, suppliedBytes))
            return Unauthorized();

        if (!PlatformRoles.Contains(request.Role))
        {
            ModelState.AddModelError(nameof(request.Role), "Unsupported platform role.");
            return ValidationProblem(ModelState);
        }

        var user = await userManager.FindByEmailAsync(request.Email.Trim().ToUpperInvariant());
        if (user is null) return NotFound();
        if (!user.TwoFactorEnabled) return Conflict(new { status = "MFA must be enabled before platform administrator provisioning." });

        if (!await roleManager.RoleExistsAsync(request.Role))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole<Guid> { Id = Guid.CreateVersion7(), Name = request.Role, NormalizedName = request.Role.ToUpperInvariant() });
            if (!roleResult.Succeeded) return BadRequest(roleResult.Errors.Select(error => error.Description));
        }

        if (!await userManager.IsInRoleAsync(user, request.Role))
        {
            var result = await userManager.AddToRoleAsync(user, request.Role);
            if (!result.Succeeded) return BadRequest(result.Errors.Select(error => error.Description));
        }

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            EventType = "PlatformAdministratorProvisioned",
            EntityType = "IdentityRole",
            EntityId = request.Role,
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync();

        return Ok(new { status = "Platform role provisioned.", role = request.Role });
    }

    [Authorize(Roles = "PlatformSuperAdministrator,CatalogAdministrator,VerificationAdministrator,ComplianceAdministrator,SupportAdministrator,ReadOnlyAuditor")]
    [HttpGet("session")]
    public async Task<IActionResult> Session()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (!user.TwoFactorEnabled) return StatusCode(403, new { status = "MFA is required for platform administrator access." });

        var roles = await userManager.GetRolesAsync(user);
        var platformRoles = roles.Where(PlatformRoles.Contains).ToArray();
        if (platformRoles.Length == 0) return StatusCode(403, new { status = "Platform administrator role required." });

        return Ok(new { userId = user.Id, roles = platformRoles });
    }
}
