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
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    AgriTradeDbContext dbContext,
    ILogger<AuthController> logger,
    IEmailDeliveryAdapter emailDelivery) : ControllerBase
{
    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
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

        var verificationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var verificationLink = $"http://localhost:3000/verify-email?userId={Uri.EscapeDataString(user.Id.ToString())}&token={Uri.EscapeDataString(verificationToken)}";
        await emailDelivery.SendEmailVerificationAsync(user, verificationLink, cancellationToken);

        return Accepted(new { userId = user.Id, email = user.Email, emailVerificationRequired = true });
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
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
        if (result.IsNotAllowed)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ProblemDetailsFactoryExtensions.Problem("Email verification required", "Verify your email address before signing in.", StatusCodes.Status403Forbidden));
        }
        if (result.RequiresTwoFactor)
        {
            return Accepted(new { requiresTwoFactor = true });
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

    [HttpPost("login/mfa")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> LoginMfa([FromBody] LoginMfaRequest request, CancellationToken cancellationToken)
    {
        var result = await signInManager.TwoFactorAuthenticatorSignInAsync(request.Code.Trim(), request.RememberMe, rememberClient: false);
        if (result.IsLockedOut)
            return StatusCode(StatusCodes.Status429TooManyRequests, ProblemDetailsFactoryExtensions.Problem("Account temporarily locked", "Too many unsuccessful login attempts.", 429));
        if (!result.Succeeded)
            return Unauthorized(ProblemDetailsFactoryExtensions.Problem("Invalid MFA code", "The authenticator code is invalid.", 401));

        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        user.LastSuccessfulLoginAtUtc = DateTimeOffset.UtcNow;
        await userManager.UpdateAsync(user);

        var activeMembership = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(member => member.UserId == user.Id && member.Status == "Active")
            .OrderBy(member => member.JoinedAtUtc)
            .Select(member => member.Organization)
            .FirstOrDefaultAsync(cancellationToken);

        var mfaClaims = new List<Claim>
        {
            new("amr", "mfa"),
            new("mfa_completed", "true")
        };
        if (activeMembership is not null)
        {
            mfaClaims.Add(new Claim("organization_id", activeMembership.Id.ToString()));
            mfaClaims.Add(new Claim("organization_reference", activeMembership.Reference));
        }
        await signInManager.SignInWithClaimsAsync(user, request.RememberMe, mfaClaims);

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = activeMembership?.Id,
            EventType = "UserLoginSucceededWithMfa",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { userId = user.Id, organizationId = activeMembership?.Id, mfa = true });
    }

    [HttpPost("email-verification/resend")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> ResendEmailVerification([FromBody] EmailVerificationRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);
        if (user is not null && !await userManager.IsEmailConfirmedAsync(user))
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = $"http://localhost:3000/verify-email?userId={Uri.EscapeDataString(user.Id.ToString())}&token={Uri.EscapeDataString(token)}";
            await emailDelivery.SendEmailVerificationAsync(user, link, cancellationToken);
        }
        return Accepted(new { status = "If the account exists and is unverified, a verification message was prepared." });
    }

    [HttpPost("email-verification/verify")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid verification request", "The verification link is invalid or expired.", 400));

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid verification request", "The verification link is invalid or expired.", 400));

        var result = await userManager.ConfirmEmailAsync(user, request.Token);
        if (!result.Succeeded)
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid verification request", "The verification link is invalid or expired.", 400));

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            EventType = "EmailVerified",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync();
        return Ok(new { status = "Email verified." });
    }

    [HttpPost("password-reset/request")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] PasswordResetRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);
        if (user is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var link = $"http://localhost:3000/reset-password?userId={Uri.EscapeDataString(user.Id.ToString())}&token={Uri.EscapeDataString(token)}";
            await emailDelivery.SendPasswordResetAsync(user, link, cancellationToken);
        }
        return Accepted(new { status = "If the account exists, a password reset message was prepared." });
    }

    [HttpPost("password-reset/confirm")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> ConfirmPasswordReset([FromBody] ConfirmPasswordResetRequest request)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid reset request", "The reset link is invalid or expired.", 400));

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid reset request", "The reset link is invalid or expired.", 400));

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("Password", error.Description);
            return ValidationProblem(ModelState);
        }

        await signInManager.SignOutAsync();
        await userManager.UpdateSecurityStampAsync(user);
        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            EventType = "PasswordResetCompleted",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync();
        return Ok(new { status = "Password reset completed. Sign in again." });
    }

    [Authorize]
    [HttpGet("mfa/status")]
    public async Task<IActionResult> MfaStatus()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(new MfaStatusResponse(await userManager.GetTwoFactorEnabledAsync(user), user.TwoFactorEnabled));
    }

    [Authorize]
    [HttpPost("mfa/setup")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> MfaSetup()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        if (await userManager.GetTwoFactorEnabledAsync(user))
            return Conflict(new { status = "MFA is already enabled. Reauthentication and recovery workflows are required to re-enroll." });

        var key = await userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrWhiteSpace(key))
        {
            await userManager.ResetAuthenticatorKeyAsync(user);
            key = await userManager.GetAuthenticatorKeyAsync(user);
        }

        var normalized = (key ?? string.Empty).Replace(" ", string.Empty);
        var issuer = Uri.EscapeDataString("AgriTrade Nexus");
        var account = Uri.EscapeDataString(user.Email ?? user.Id.ToString());
        var uri = $"otpauth://totp/{issuer}:{account}?secret={normalized}&issuer={issuer}&digits=6";
        return Ok(new MfaSetupResponse(normalized, uri));
    }

    [Authorize]
    [HttpPost("mfa/verify")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> MfaVerify([FromBody] MfaVerifyRequest request)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();

        var valid = await userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, request.Code.Trim());
        if (!valid)
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid MFA code", "The verification code is invalid.", 400));

        await userManager.SetTwoFactorEnabledAsync(user, true);
        var recoveryCodes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            EventType = "MfaEnabled",
            EntityType = "IdentityUser",
            EntityId = user.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync();
        return Ok(new { status = "MFA enabled.", recoveryCodes = recoveryCodes?.ToArray() ?? Array.Empty<string>() });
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
