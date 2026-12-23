using System.Security.Claims;
using System.Security.Cryptography;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Shared.Authorization;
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
    SignInManager<ApplicationUser> signInManager,
    IEmailDeliveryAdapter emailDelivery) : ControllerBase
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

        var memberIds = members.Select(member => member.Id).ToArray();
        var roleRows = await dbContext.OrganizationMemberRoles
            .AsNoTracking()
            .Where(role => memberIds.Contains(role.OrganizationMemberId))
            .Select(role => new { role.OrganizationMemberId, role.Role })
            .ToListAsync(cancellationToken);

        var result = members.Select(member => new OrganizationMemberResponse(
            member.Id,
            member.UserId,
            member.User.Email ?? string.Empty,
            $"{member.User.FirstName} {member.User.LastName}".Trim(),
            member.IsOwner,
            member.Status,
            roleRows.Where(role => role.OrganizationMemberId == member.Id).Select(role => role.Role).ToArray())).ToList();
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

        if (!OrganizationRolePolicy.IsDelegableRole(request.AccessRole) || request.AccessRole.Equals("OrganizationOwner", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(request.AccessRole), "Unsupported organization access role.");
            return ValidationProblem(ModelState);
        }
        request.AccessRole = OrganizationRolePolicy.Canonicalize(request.AccessRole);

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

        var invitationLink = $"http://localhost:3000/invitations/accept?organizationId={organizationId}&invitationId={invitation.Id}&token={Uri.EscapeDataString(token)}";
        await emailDelivery.SendOrganizationInvitationAsync(normalizedEmail, invitationLink, cancellationToken);

        return Created($"/api/v1/organizations/{organizationId}/members/invitations/{invitation.Id}",
            new { invitationId = invitation.Id, expiresAtUtc = invitation.ExpiresAtUtc });
    }

    [Authorize]
    [HttpPost("{organizationId:guid}/invitations/{invitationId:guid}/accept")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptInvitation(Guid organizationId, Guid invitationId, [FromBody] AcceptOrganizationInvitationRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var invitation = await dbContext.OrganizationInvitations
            .FirstOrDefaultAsync(item => item.Id == invitationId && item.OrganizationId == organizationId, cancellationToken);
        if (invitation is null) return NotFound();
        if (invitation.Status != "Pending") return Conflict(ProblemDetailsFactoryExtensions.Problem("Invitation already used", "This invitation is no longer pending.", 409));
        if (invitation.ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            invitation.Status = "Expired";
            await dbContext.SaveChangesAsync(cancellationToken);
            return Conflict(ProblemDetailsFactoryExtensions.Problem("Invitation expired", "This invitation has expired.", 409));
        }

        if (!string.Equals(user.NormalizedEmail, invitation.EmailNormalized, StringComparison.OrdinalIgnoreCase))
            return StatusCode(403, ProblemDetailsFactoryExtensions.Problem("Invitation cannot be redeemed", "This invitation belongs to a different account.", 403));

        if (!InvitationTokenSecurity.Verify(request.Token, invitation.TokenHash))
        {
            return BadRequest(ProblemDetailsFactoryExtensions.Problem("Invalid invitation", "The invitation token is invalid.", 400));
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var membership = await dbContext.OrganizationMembers
                .FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.UserId == user.Id, cancellationToken);
            if (membership is not null)
                return Conflict(ProblemDetailsFactoryExtensions.Problem("Duplicate membership", "The account is already a member of this organization.", 409));

            membership = new OrganizationMember
            {
                OrganizationId = organizationId,
                UserId = user.Id,
                IsOwner = false,
                Status = "Active"
            };
            dbContext.OrganizationMembers.Add(membership);
            await dbContext.SaveChangesAsync(cancellationToken);

            dbContext.OrganizationMemberRoles.Add(new OrganizationMemberRole
            {
                OrganizationMemberId = membership.Id,
                Role = invitation.AccessRole
            });

            invitation.Status = "Accepted";
            invitation.AcceptedAtUtc = DateTimeOffset.UtcNow;
            dbContext.AuditEvents.Add(new AuditEvent
            {
                ActorUserId = user.Id,
                OrganizationId = organizationId,
                EventType = "OrganizationInvitationAccepted",
                EntityType = "OrganizationInvitation",
                EntityId = invitation.Id.ToString(),
                Result = "Succeeded",
                CorrelationId = HttpContext.TraceIdentifier
            });

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await signInManager.SignInWithClaimsAsync(user, isPersistent: true,
                new[]
                {
                    new Claim("organization_id", organizationId.ToString()),
                    new Claim("organization_reference", (await dbContext.Organizations.AsNoTracking().Where(org => org.Id == organizationId).Select(org => org.Reference).SingleAsync(cancellationToken)))
                });

            return Ok(new { status = "Invitation accepted.", organizationId });
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [Authorize]
    [HttpPost("{organizationId:guid}/invitations/{invitationId:guid}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelInvitation(Guid organizationId, Guid invitationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var requester = await dbContext.OrganizationMembers
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (requester is null) return NotFound();
        if (!requester.IsOwner) return StatusCode(403, ProblemDetailsFactoryExtensions.Problem("Forbidden", "Only the organization owner can cancel invitations.", 403));

        var invitation = await dbContext.OrganizationInvitations
            .FirstOrDefaultAsync(item => item.Id == invitationId && item.OrganizationId == organizationId, cancellationToken);
        if (invitation is null) return NotFound();
        if (invitation.Status != "Pending") return Conflict(ProblemDetailsFactoryExtensions.Problem("Invitation already resolved", "This invitation is no longer pending.", 409));

        invitation.Status = "Cancelled";
        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = organizationId,
            EventType = "OrganizationInvitationCancelled",
            EntityType = "OrganizationInvitation",
            EntityId = invitation.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { status = "Invitation cancelled." });
    }

    [Authorize]
    [HttpPut("{organizationId:guid}/members/{memberId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMember(Guid organizationId, Guid memberId, [FromBody] UpdateMemberRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var requester = await dbContext.OrganizationMembers
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (requester is null) return NotFound();

        var isAdmin = requester.IsOwner || await dbContext.OrganizationMemberRoles
            .AnyAsync(role => role.OrganizationMemberId == requester.Id && role.Role == "OrganizationAdministrator", cancellationToken);
        if (!isAdmin) return StatusCode(403, ProblemDetailsFactoryExtensions.Problem("Forbidden", "You cannot manage organization members.", 403));

        var member = await dbContext.OrganizationMembers
            .FirstOrDefaultAsync(item => item.Id == memberId && item.OrganizationId == organizationId, cancellationToken);
        if (member is null) return NotFound();

        if (member.IsOwner && request.Status == "Removed")
            return Conflict(ProblemDetailsFactoryExtensions.Problem("Owner removal prohibited", "Organization owners cannot be removed through this operation.", 409));

        if (request.Status is not ("Active" or "Suspended" or "Removed"))
        {
            ModelState.AddModelError(nameof(request.Status), "Unsupported membership status.");
            return ValidationProblem(ModelState);
        }

        if (request.Status == "Removed" || request.Status == "Suspended")
        {
            var activeOwners = await dbContext.OrganizationMembers.CountAsync(item => item.OrganizationId == organizationId && item.IsOwner && item.Status == "Active", cancellationToken);
            if (member.IsOwner && activeOwners <= 1)
                return Conflict(ProblemDetailsFactoryExtensions.Problem("Last owner protected", "The final active owner cannot be suspended or removed.", 409));
        }

        if (request.Status == "Removed") member.Status = "Removed";
        if (request.Status == "Suspended")
        {
            member.Status = "Suspended";
            member.SuspendedAtUtc = DateTimeOffset.UtcNow;
        }
        if (request.Status == "Active")
        {
            member.Status = "Active";
            member.SuspendedAtUtc = null;
        }

        var memberUser = await userManager.FindByIdAsync(member.UserId.ToString());
        if (memberUser is not null)
            await userManager.UpdateSecurityStampAsync(memberUser);

        var existingRoles = await dbContext.OrganizationMemberRoles
            .Where(role => role.OrganizationMemberId == member.Id)
            .ToListAsync(cancellationToken);
        dbContext.OrganizationMemberRoles.RemoveRange(existingRoles);

        foreach (var roleName in request.AccessRoles)
        {
            if (!OrganizationRolePolicy.IsDelegableRole(roleName))
            {
                ModelState.AddModelError(nameof(request.AccessRoles), "Unsupported organization access role.");
                return ValidationProblem(ModelState);
            }
        }

        foreach (var roleName in request.AccessRoles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (roleName.Equals("OrganizationOwner", StringComparison.OrdinalIgnoreCase) && !requester.IsOwner)
                continue;
            var canonicalRole = OrganizationRolePolicy.Canonicalize(roleName);
            dbContext.OrganizationMemberRoles.Add(new OrganizationMemberRole
            {
                OrganizationMemberId = member.Id,
                Role = canonicalRole
            });
        }

        dbContext.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = organizationId,
            EventType = "OrganizationMemberUpdated",
            EntityType = "OrganizationMember",
            EntityId = member.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = HttpContext.TraceIdentifier,
            Details = $"Status={member.Status};Roles={string.Join(',', request.AccessRoles)}"
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { memberId = member.Id, status = member.Status });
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
