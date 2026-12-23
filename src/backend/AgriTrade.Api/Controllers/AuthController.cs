using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    AgriTradeDbContext dbContext,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!TryValidateModel(request))
        {
            return ValidationProblem(ModelState);
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var existing = await userManager.FindByEmailAsync(normalizedEmail);
        if (existing is not null)
        {
            return Conflict(ProblemDetailsFactoryExtensions.Problem("Duplicate account", "An account already exists for this email address.", StatusCodes.Status409Conflict));
        }

        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = normalizedEmail,
            Email = request.Email.Trim().ToLowerInvariant(),
            NormalizedEmail = normalizedEmail,
            NormalizedUserName = normalizedEmail,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PreferredLanguage = string.IsNullOrWhiteSpace(request.PreferredLanguage) ? "en-IN" : request.PreferredLanguage,
            PreferredTimezone = string.IsNullOrWhiteSpace(request.PreferredTimezone) ? "Asia/Kolkata" : request.PreferredTimezone
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("Password", error.Description);
            }
            return ValidationProblem(ModelState);
        }

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            EventType = "UserRegistered",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        await signInManager.SignInAsync(user, isPersistent: true);
        return Created($"/api/v1/auth/me", new { userId = user.Id, email = user.Email });
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (!TryValidateModel(request))
        {
            return ValidationProblem(ModelState);
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);
        if (user is null)
        {
            return Unauthorized(ProblemDetailsFactoryExtensions.Problem("Invalid credentials", "The email or password is invalid.", StatusCodes.Status401Unauthorized));
        }

        var result = await signInManager.PasswordSignInAsync(user, request.Password, request.RememberMe, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            logger.LogWarning("Locked out account login attempt for user {UserId}", user.Id);
            return StatusCode(StatusCodes.Status429TooManyRequests, ProblemDetailsFactoryExtensions.Problem("Account temporarily locked", "Too many unsuccessful login attempts. Try again later.", StatusCodes.Status429TooManyRequests));
        }
        if (!result.Succeeded)
        {
            return Unauthorized(ProblemDetailsFactoryExtensions.Problem("Invalid credentials", "The email or password is invalid.", StatusCodes.Status401Unauthorized));
        }

        user.LastSuccessfulLoginAtUtc = DateTimeOffset.UtcNow;
        await userManager.UpdateAsync(user);

        var activeMembership = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(member => member.UserId == user.Id && member.Status == "Active")
            .OrderBy(member => member.JoinedAtUtc)
            .Select(member => member.Organization)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeMembership is not null)
        {
            await signInManager.SignInWithClaimsAsync(user, request.RememberMe,
                new[]
                {
                    new Claim("organization_id", activeMembership.Id.ToString()),
                    new Claim("organization_reference", activeMembership.Reference)
                });
        }

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = activeMembership?.Id,
            EventType = "UserLoginSucceeded",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { userId = user.Id, organizationId = activeMembership?.Id });
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await signInManager.SignOutAsync();
        if (Guid.TryParse(userId, out var id))
        {
            dbContext.AuditEvents.Add(new AuditEvent
            {
                ActorUserId = id,
                EventType = "UserLogout",
                EntityType = "IdentityUser",
                EntityId = id.ToString(),
                Result = "Succeeded",
                CorrelationId = HttpContext.TraceIdentifier
            });
            await dbContext.SaveChangesAsync();
        }
        return Ok(new { status = "signed-out" });
    }

    [Authorize]
    [HttpGet("session")]
    public async Task<IActionResult> Session(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        var organizationIdValue = User.FindFirstValue("organization_id");
        Guid? organizationId = Guid.TryParse(organizationIdValue, out var parsed) ? parsed : null;
        string? organizationReference = User.FindFirstValue("organization_reference");
        var roles = await userManager.GetRolesAsync(user);

        return Ok(new SessionResponse(user.Id, user.Email ?? string.Empty, user.FirstName, user.LastName, organizationId, organizationReference, roles.ToArray()));
    }
}
