using System.Security.Claims;
using System.Security.Cryptography;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Organizations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/organizations")]
public sealed class OrganizationsController(
    AgriTradeDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : ControllerBase
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "IndividualAgriculturalBusiness", "SoleProprietorship", "Partnership", "LimitedLiabilityPartnership",
        "PrivateLimitedCompany", "PublicLimitedCompany", "FarmerProducerOrganisation", "Cooperative", "InternationalCommercialOrganization"
    };

    private static readonly HashSet<string> AllowedBusinessRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "Buyer", "Supplier", "Farmer", "AgriculturalAggregator", "Manufacturer", "FoodProcessor", "Wholesaler",
        "Distributor", "Exporter", "Importer", "Retailer"
    };

    private async Task<ApplicationUser?> CurrentUserAsync(CancellationToken cancellationToken)
        => await userManager.GetUserAsync(User);

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var memberships = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Include(member => member.Organization)
            .Include(member => member.User)
            .Where(member => member.UserId == user.Id && member.Status == "Active")
            .OrderBy(member => member.Organization.TradingName)
            .Take(100)
            .ToListAsync(cancellationToken);

        var responses = new List<OrganizationResponse>();
        foreach (var membership in memberships)
        {
            var org = membership.Organization;
            var roles = await dbContext.OrganizationBusinessRoles
                .AsNoTracking().Where(role => role.OrganizationId == org.Id).Select(role => role.Role).ToListAsync(cancellationToken);
            responses.Add(Map(org, membership, roles));
        }

        return Ok(responses);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateOrganizationRequest request, CancellationToken cancellationToken)
    {
        if (!AllowedTypes.Contains(request.OrganizationType))
        {
            ModelState.AddModelError(nameof(request.OrganizationType), "Unsupported organization type.");
        }
        if (request.Country.Length != 2 || request.Country != request.Country.ToUpperInvariant())
        {
            ModelState.AddModelError(nameof(request.Country), "Country must be a two-letter uppercase ISO code.");
        }
        if (request.Country == "IN")
        {
            if (!string.IsNullOrWhiteSpace(request.Gstin) && request.Gstin.Length != 15)
                ModelState.AddModelError(nameof(request.Gstin), "GSTIN must contain 15 characters.");
            if (!string.IsNullOrWhiteSpace(request.Pan) && request.Pan.Length != 10)
                ModelState.AddModelError(nameof(request.Pan), "PAN must contain 10 characters.");
        }
        foreach (var role in request.BusinessRoles)
        {
            if (!AllowedBusinessRoles.Contains(role))
                ModelState.AddModelError(nameof(request.BusinessRoles), $"Unsupported business role: {role}");
        }
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var sequence = await dbContext.Database
                .SqlQueryRaw<long>("SELECT nextval('organizations.organization_reference_seq') AS \"Value\"")
                .SingleAsync(cancellationToken);

            var organization = new Organization
            {
                Id = Guid.CreateVersion7(),
                Reference = $"ORG-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}",
                LegalName = request.LegalName.Trim(),
                TradingName = request.TradingName.Trim(),
                OrganizationType = request.OrganizationType,
                Country = request.Country,
                StateOrProvince = request.StateOrProvince?.Trim(),
                DistrictOrCity = request.DistrictOrCity?.Trim(),
                RegisteredAddress = request.RegisteredAddress?.Trim(),
                PostalCode = request.PostalCode?.Trim(),
                BusinessEmail = request.BusinessEmail?.Trim().ToLowerInvariant(),
                BusinessPhone = request.BusinessPhone?.Trim(),
                Website = request.Website?.Trim(),
                Description = request.Description?.Trim(),
                Gstin = request.Country == "IN" ? request.Gstin?.Trim().ToUpperInvariant() : null,
                Pan = request.Country == "IN" ? request.Pan?.Trim().ToUpperInvariant() : null,
                CorporateRegistrationNumber = request.CorporateRegistrationNumber?.Trim(),
                Iec = request.Country == "IN" ? request.Iec?.Trim().ToUpperInvariant() : null
            };

            var membership = new OrganizationMember
            {
                Id = Guid.CreateVersion7(),
                OrganizationId = organization.Id,
                UserId = user.Id,
                IsOwner = true,
                Status = "Active"
            };

            dbContext.Organizations.Add(organization);
            await dbContext.SaveChangesAsync(cancellationToken);

            membership.Organization = organization;
            dbContext.OrganizationMembers.Add(membership);
            await dbContext.SaveChangesAsync(cancellationToken);

            dbContext.OrganizationMemberRoles.Add(new OrganizationMemberRole
            {
                OrganizationMemberId = membership.Id,
                Role = "OrganizationOwner"
            });

            foreach (var role in request.BusinessRoles.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                dbContext.OrganizationBusinessRoles.Add(new OrganizationBusinessRole
                {
                    OrganizationId = organization.Id,
                    Role = role,
                    Status = "PendingVerification"
                });
            }

            dbContext.AuditEvents.Add(new AuditEvent
            {
                ActorUserId = user.Id,
                OrganizationId = organization.Id,
                EventType = "OrganizationCreated",
                EntityType = "Organization",
                EntityId = organization.Id.ToString(),
                Result = "Succeeded",
                CorrelationId = HttpContext.TraceIdentifier
            });

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await signInManager.SignInWithClaimsAsync(user, isPersistent: true,
                new[]
                {
                    new Claim("organization_id", organization.Id.ToString()),
                    new Claim("organization_reference", organization.Reference)
                });

            return Created($"/api/v1/organizations/{organization.Id}", Map(organization, membership, request.BusinessRoles.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()));
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpGet("{organizationId:guid}")]
    public async Task<IActionResult> Get(Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var membership = await dbContext.OrganizationMembers
            .Include(member => member.Organization)
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (membership is null) return NotFound();

        var roles = await dbContext.OrganizationBusinessRoles
            .AsNoTracking().Where(role => role.OrganizationId == organizationId).Select(role => role.Role).ToListAsync(cancellationToken);
        return Ok(Map(membership.Organization, membership, roles));
    }

    [HttpPut("{organizationId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Guid organizationId, [FromBody] UpdateOrganizationRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var membership = await dbContext.OrganizationMembers
            .Include(member => member.Organization)
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (membership is null) return NotFound();
        if (!membership.IsOwner) return StatusCode(StatusCodes.Status403Forbidden, ProblemDetailsFactoryExtensions.Problem("Forbidden", "Only the organization owner can update organization details.", 403));

        var organization = membership.Organization;
        organization.TradingName = request.TradingName.Trim();
        organization.StateOrProvince = request.StateOrProvince?.Trim();
        organization.DistrictOrCity = request.DistrictOrCity?.Trim();
        organization.RegisteredAddress = request.RegisteredAddress?.Trim();
        organization.PostalCode = request.PostalCode?.Trim();
        organization.BusinessEmail = request.BusinessEmail?.Trim().ToLowerInvariant();
        organization.BusinessPhone = request.BusinessPhone?.Trim();
        organization.Website = request.Website?.Trim();
        organization.Description = request.Description?.Trim();
        organization.UpdatedAtUtc = DateTimeOffset.UtcNow;

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = organization.Id,
            EventType = "OrganizationUpdated",
            EntityType = "Organization",
            EntityId = organization.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        var roles = await dbContext.OrganizationBusinessRoles.AsNoTracking().Where(role => role.OrganizationId == organizationId).Select(role => role.Role).ToListAsync(cancellationToken);
        return Ok(Map(organization, membership, roles));
    }

    [HttpPost("switch")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Switch([FromBody] SwitchOrganizationRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var membership = await dbContext.OrganizationMembers
            .Include(member => member.Organization)
            .FirstOrDefaultAsync(member => member.OrganizationId == request.OrganizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (membership is null) return NotFound();

        await signInManager.SignInWithClaimsAsync(user, isPersistent: true,
            new[]
            {
                new Claim("organization_id", membership.Organization.Id.ToString()),
                new Claim("organization_reference", membership.Organization.Reference)
            });

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = membership.Organization.Id,
            EventType = "OrganizationSwitched",
            EntityType = "Organization",
            EntityId = membership.Organization.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { organizationId = membership.Organization.Id, organizationReference = membership.Organization.Reference });
    }

    [HttpGet("{organizationId:guid}/members")]
    public async Task<IActionResult> Members(Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var requester = await dbContext.OrganizationMembers
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (requester is null) return NotFound();

        var ownerOrAdmin = requester.IsOwner || await dbContext.OrganizationMemberRoles
            .AnyAsync(role => role.OrganizationMemberId == requester.Id && role.Role == "OrganizationAdministrator", cancellationToken);
        if (!ownerOrAdmin) return StatusCode(403, ProblemDetailsFactoryExtensions.Problem("Forbidden", "You cannot view organization members.", 403));

        var members = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Include(member => member.User)
            .Where(member => member.OrganizationId == organizationId)
            .OrderBy(member => member.JoinedAtUtc)
            .ToListAsync(cancellationToken);

        var result = new List<OrganizationMemberResponse>();
        foreach (var member in members)
        {
            var roles = await dbContext.OrganizationMemberRoles.AsNoTracking()
                .Where(role => role.OrganizationMemberId == member.Id).Select(role => role.Role).ToArrayAsync(cancellationToken);
            result.Add(new OrganizationMemberResponse(member.Id, member.UserId, member.User.Email ?? string.Empty, $"{member.User.FirstName} {member.User.LastName}".Trim(), member.IsOwner, member.Status, roles));
        }
        return Ok(result);
    }

    [HttpPost("{organizationId:guid}/members/invite")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(Guid organizationId, [FromBody] InviteMemberRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var requester = await dbContext.OrganizationMembers
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (requester is null) return NotFound();
        if (!requester.IsOwner) return StatusCode(403, ProblemDetailsFactoryExtensions.Problem("Forbidden", "Only the organization owner can invite members.", 403));

        var allowedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "OrganizationOwner", "OrganizationAdministrator", "ProcurementManager", "SalesManager", "InventoryManager",
            "ComplianceManager", "FinanceManager", "ReadOnlyMember"
        };
        if (!allowedRoles.Contains(request.AccessRole))
        {
            ModelState.AddModelError(nameof(request.AccessRole), "Unsupported organization access role.");
            return ValidationProblem(ModelState);
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var existingPending = await dbContext.OrganizationInvitations
            .AnyAsync(invitation => invitation.OrganizationId == organizationId && invitation.EmailNormalized == normalizedEmail && invitation.Status == "Pending", cancellationToken);
        if (existingPending) return Conflict(ProblemDetailsFactoryExtensions.Problem("Duplicate invitation", "A pending invitation already exists for this email.", 409));

        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToHexString(tokenBytes).ToLowerInvariant();
        var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes)).ToLowerInvariant();

        var invitation = new OrganizationInvitation
        {
            OrganizationId = organizationId,
            InvitedByUserId = user.Id,
            EmailNormalized = normalizedEmail,
            AccessRole = request.AccessRole,
            TokenHash = tokenHash,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(7)
        };
        dbContext.OrganizationInvitations.Add(invitation);
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = organizationId,
            EventType = "OrganizationMemberInvited",
            EntityType = "OrganizationInvitation",
            EntityId = invitation.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return Created($"/api/v1/organizations/{organizationId}/members/invitations/{invitation.Id}",
            new { invitationId = invitation.Id, expiresAtUtc = invitation.ExpiresAtUtc, developmentToken = HttpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment() ? token : null });
    }

    private static OrganizationResponse Map(Organization organization, OrganizationMember membership, IReadOnlyCollection<string> businessRoles)
    {
        return new OrganizationResponse(
            organization.Id,
            organization.Reference,
            organization.LegalName,
            organization.TradingName,
            organization.OrganizationType,
            organization.Country,
            organization.StateOrProvince,
            organization.DistrictOrCity,
            organization.RegisteredAddress,
            organization.PostalCode,
            organization.BusinessEmail,
            organization.BusinessPhone,
            organization.Website,
            organization.Description,
            organization.OrganizationStatus,
            organization.VerificationStatus,
            businessRoles,
            membership.IsOwner,
            membership.Status);
    }
}
