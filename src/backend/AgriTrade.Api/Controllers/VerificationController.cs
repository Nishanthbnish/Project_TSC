using System.Security.Claims;
using System.Security.Cryptography;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Contracts;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Shared.Authorization;
using AgriTrade.Api.Verification;
using AgriTrade.Api.Verification.Application;
using AgriTrade.Api.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/verification")]
public sealed class VerificationController(
    AgriTradeDbContext db,
    UserManager<ApplicationUser> userManager,
    IDocumentStorage documentStorage,
    IMalwareScanner malwareScanner,
    TradingEligibilityService eligibilityService) : ControllerBase
{
    private static readonly HashSet<string> AdminRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "PlatformSuperAdministrator", "VerificationAdministrator"
    };

    private static readonly HashSet<string> ReadRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "PlatformSuperAdministrator", "VerificationAdministrator", "ReadOnlyAuditor"
    };

    private static readonly HashSet<string> ReviewAdminRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "PlatformSuperAdministrator", "VerificationAdministrator"
    };

    private async Task<ApplicationUser?> CurrentUserAsync(CancellationToken cancellationToken)
        => await userManager.GetUserAsync(User);

    private async Task<bool> IsAdminAsync(ApplicationUser user)
        => (await userManager.GetRolesAsync(user)).Any(AdminRoles.Contains);

    private async Task<bool> IsReadAdminAsync(ApplicationUser user)
        => (await userManager.GetRolesAsync(user)).Any(ReadRoles.Contains);

    private async Task<bool> IsReviewAdminAsync(ApplicationUser user)
        => (await userManager.GetRolesAsync(user)).Any(ReviewAdminRoles.Contains);

    private async Task<bool> CanManageOrganizationAsync(ApplicationUser user, Guid organizationId, CancellationToken cancellationToken)
    {
        var membership = await db.OrganizationMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (membership is null) return false;
        if (membership.IsOwner) return true;
        return await db.OrganizationMemberRoles
            .AsNoTracking()
            .AnyAsync(role => role.OrganizationMemberId == membership.Id && role.Role == "ComplianceManager", cancellationToken);
    }

    private bool HasVerifiedSessionMfa(ApplicationUser user)
        => user.TwoFactorEnabled && SessionAssurance.HasCompletedMfa(User);

    [HttpGet("requirements")]
    public async Task<IActionResult> Requirements([FromQuery] Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await CanManageOrganizationAsync(user, organizationId, cancellationToken)) return NotFound();

        var organization = await db.Organizations.AsNoTracking().FirstOrDefaultAsync(org => org.Id == organizationId, cancellationToken);
        if (organization is null) return NotFound();

        var versions = await db.VerificationRequirementVersions
            .AsNoTracking()
            .Include(version => version.Requirement)
            .Where(version => version.ReviewStatus == "Published" && version.EffectiveFromUtc <= DateTimeOffset.UtcNow)
            .Where(version => version.EffectiveToUtc == null || version.EffectiveToUtc > DateTimeOffset.UtcNow)
            .OrderBy(version => version.Requirement.Code)
            .ToListAsync(cancellationToken);

        var responses = versions
            .Where(version => version.Requirement.IsDemonstration)
            .Select(version => new VerificationRequirementResponse
            {
                Id = version.Requirement.Id,
                RequirementVersionId = version.Id,
                Code = version.Requirement.Code,
                Name = version.Requirement.Name,
                Classification = version.Requirement.Classification,
                Blocking = version.Requirement.Blocking,
                IsDemonstration = version.Requirement.IsDemonstration,
                Status = "Applicable"
            })
            .ToArray();

        return Ok(responses);
    }

    [HttpPost("applications")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateApplication([FromBody] CreateVerificationApplicationRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await CanManageOrganizationAsync(user, request.OrganizationId, cancellationToken)) return NotFound();

        var existingDraft = await db.VerificationApplications
            .FirstOrDefaultAsync(application => application.OrganizationId == request.OrganizationId && application.Status == "Draft", cancellationToken);
        if (existingDraft is not null) return Conflict(new { status = "A verification draft already exists." });

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var sequence = await db.Database
                .SqlQueryRaw<long>("SELECT nextval('verification.verification_reference_seq') AS \"Value\"")
                .SingleAsync(cancellationToken);

            var application = new VerificationApplication
            {
                OrganizationId = request.OrganizationId,
                SubmittedByUserId = user.Id,
                Reference = $"VER-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}",
                Status = "Draft"
            };
            db.VerificationApplications.Add(application);
            await db.SaveChangesAsync(cancellationToken);

            db.VerificationStateHistory.Add(new VerificationStateHistory
            {
                ApplicationId = application.Id,
                PreviousStatus = null,
                NewStatus = "Draft",
                ActorUserId = user.Id,
                Reason = "Verification application created",
                CorrelationId = HttpContext.TraceIdentifier
            });

            var versions = await db.VerificationRequirementVersions
                .Include(version => version.Requirement)
                .Where(version => version.ReviewStatus == "Published" && version.EffectiveFromUtc <= DateTimeOffset.UtcNow)
                .Where(version => version.EffectiveToUtc == null || version.EffectiveToUtc > DateTimeOffset.UtcNow)
                .Where(version => version.Requirement.IsDemonstration)
                .ToListAsync(cancellationToken);

            foreach (var version in versions)
            {
                db.VerificationApplicationRequirements.Add(new VerificationApplicationRequirement
                {
                    ApplicationId = application.Id,
                    RequirementVersionId = version.Id,
                    Blocking = version.Requirement.Blocking,
                    Status = "NotSubmitted"
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            db.AuditEvents.Add(new AuditEvent
            {
                ActorUserId = user.Id,
                OrganizationId = request.OrganizationId,
                EventType = "VerificationApplicationCreated",
                EntityType = "VerificationApplication",
                EntityId = application.Id.ToString(),
                Result = "Succeeded",
                CorrelationId = HttpContext.TraceIdentifier
            });
            await db.SaveChangesAsync(cancellationToken);

            return Created($"/api/v1/verification/applications/{application.Id}", await MapApplicationAsync(application.Id, cancellationToken));
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpGet("applications/{applicationId:guid}")]
    public async Task<IActionResult> GetApplication(Guid applicationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var application = await db.VerificationApplications.AsNoTracking().FirstOrDefaultAsync(item => item.Id == applicationId, cancellationToken);
        if (application is null) return NotFound();

        var isAdmin = await IsReadAdminAsync(user);
        var canManage = await CanManageOrganizationAsync(user, application.OrganizationId, cancellationToken);
        if (!isAdmin && !canManage) return NotFound();

        return Ok(await MapApplicationAsync(applicationId, cancellationToken));
    }

    [HttpPost("applications/{applicationId:guid}/submit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitApplication(Guid applicationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var application = await db.VerificationApplications.FirstOrDefaultAsync(item => item.Id == applicationId, cancellationToken);
        if (application is null) return NotFound();
        if (!await CanManageOrganizationAsync(user, application.OrganizationId, cancellationToken)) return NotFound();
        if (application.Status is not ("Draft" or "AdditionalInformationRequired" or "Rejected"))
            return Conflict(new { status = $"Application cannot be submitted from {application.Status}." });

        var missing = await db.VerificationApplicationRequirements
            .Include(item => item.RequirementVersion).ThenInclude(version => version.Requirement)
            .Where(item => item.ApplicationId == applicationId && item.Blocking)
            .Where(item => item.Status != "Submitted" && item.Status != "Approved")
            .AnyAsync(cancellationToken);
        if (missing) return Conflict(new { status = "Blocking evidence is still missing or not submitted." });

        var previousStatus = application.Status;
        application.Status = application.Status == "AdditionalInformationRequired" ? "Resubmitted" : "Submitted";
        application.SubmittedAtUtc = DateTimeOffset.UtcNow;
        application.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.VerificationStateHistory.Add(new VerificationStateHistory
        {
            ApplicationId = application.Id,
            PreviousStatus = previousStatus,
            NewStatus = application.Status,
            ActorUserId = user.Id,
            Reason = "Organization submitted verification application",
            CorrelationId = HttpContext.TraceIdentifier
        });

        await db.SaveChangesAsync(cancellationToken);
        return Ok(await MapApplicationAsync(applicationId, cancellationToken));
    }

    [HttpPost("applications/{applicationId:guid}/documents")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(DocumentSecurityValidator.MaximumFileSizeBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = DocumentSecurityValidator.MaximumFileSizeBytes)]
    public async Task<IActionResult> UploadDocument(
        Guid applicationId,
        [FromForm] Guid applicationRequirementId,
        [FromForm] string category,
        [FromForm] string? issuingAuthority,
        [FromForm] string? registrationNumber,
        [FromForm] DateOnly? issueDate,
        [FromForm] DateOnly? expiryDate,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var application = await db.VerificationApplications.FirstOrDefaultAsync(item => item.Id == applicationId, cancellationToken);
        if (application is null) return NotFound();
        if (!await CanManageOrganizationAsync(user, application.OrganizationId, cancellationToken)) return NotFound();
        if (application.Status is not ("Draft" or "AdditionalInformationRequired" or "Rejected"))
            return Conflict(new { status = "Documents cannot be changed in the current application state." });

        if (file.Length > DocumentSecurityValidator.MaximumFileSizeBytes)
            return BadRequest(new { status = "The file exceeds the 10 MB upload limit." });

        await using var uploadStream = file.OpenReadStream();
        if (!DocumentSecurityValidator.Validate(uploadStream, file.FileName, file.ContentType, out var validationReason))
            return BadRequest(new { status = validationReason });

        uploadStream.Position = 0;
        using var hashAlgorithm = SHA256.Create();
        var hashBytes = await hashAlgorithm.ComputeHashAsync(uploadStream, cancellationToken);
        var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();

        uploadStream.Position = 0;
        var storageKey = await documentStorage.SaveAsync(uploadStream, file.FileName, file.ContentType, application.OrganizationId, cancellationToken);

        try
        {
            var requirement = await db.VerificationApplicationRequirements
                .FirstOrDefaultAsync(item => item.Id == applicationRequirementId && item.ApplicationId == applicationId, cancellationToken);
            if (requirement is null)
            {
                await documentStorage.DeleteAsync(storageKey, cancellationToken);
                return BadRequest(new { status = "The requirement does not belong to this application." });
            }

            var existingDocument = await db.Documents.FirstOrDefaultAsync(document => document.OrganizationId == application.OrganizationId && document.AssociatedEntityType == "VerificationApplication" && document.AssociatedEntityId == applicationId && document.Category == category, cancellationToken);

            DocumentVersion? documentVersion;

            if (existingDocument is null)
            {
                existingDocument = new BusinessDocument
                {
                    OrganizationId = application.OrganizationId,
                    AssociatedEntityType = "VerificationApplication",
                    AssociatedEntityId = applicationId,
                    Category = category,
                    OriginalFileName = file.FileName,
                    StorageKey = storageKey,
                    MimeType = file.ContentType,
                    FileSizeBytes = file.Length,
                    Sha256Hash = hash,
                    Version = 1,
                    IssuingAuthority = issuingAuthority,
                    RegistrationNumber = registrationNumber,
                    IssueDate = issueDate,
                    ExpiryDate = expiryDate,
                    ScanStatus = "Pending",
                    VerificationStatus = "PendingReview",
                    UploadedByUserId = user.Id
                };
                db.Documents.Add(existingDocument);
                await db.SaveChangesAsync(cancellationToken);

                documentVersion = new DocumentVersion
                {
                    DocumentId = existingDocument.Id,
                    VersionNumber = 1,
                    StorageKey = storageKey,
                    Sha256Hash = hash,
                    OriginalFileName = file.FileName,
                    MimeType = file.ContentType,
                    FileSizeBytes = file.Length,
                    ScanStatus = "Pending",
                    VerificationStatus = "PendingReview",
                    UploadedByUserId = user.Id
                };
                db.DocumentVersions.Add(documentVersion);
                await db.SaveChangesAsync(cancellationToken);
            }
            else
            {
                existingDocument.OriginalFileName = file.FileName;
                existingDocument.StorageKey = storageKey;
                existingDocument.MimeType = file.ContentType;
                existingDocument.FileSizeBytes = file.Length;
                existingDocument.Sha256Hash = hash;
                existingDocument.Version += 1;
                existingDocument.IssuingAuthority = issuingAuthority;
                existingDocument.RegistrationNumber = registrationNumber;
                existingDocument.IssueDate = issueDate;
                existingDocument.ExpiryDate = expiryDate;
                existingDocument.ScanStatus = "Pending";
                existingDocument.VerificationStatus = "PendingReview";
                existingDocument.UploadedByUserId = user.Id;
                existingDocument.UploadedAtUtc = DateTimeOffset.UtcNow;

                documentVersion = new DocumentVersion
                {
                    DocumentId = existingDocument.Id,
                    VersionNumber = existingDocument.Version,
                    StorageKey = storageKey,
                    Sha256Hash = hash,
                    OriginalFileName = file.FileName,
                    MimeType = file.ContentType,
                    FileSizeBytes = file.Length,
                    ScanStatus = "Pending",
                    VerificationStatus = "PendingReview",
                    UploadedByUserId = user.Id,
                    ReplacementReason = "Document replaced by organization"
                };
                db.DocumentVersions.Add(documentVersion);
                await db.SaveChangesAsync(cancellationToken);
            }

            await using var scanStream = await documentStorage.OpenReadAsync(storageKey, cancellationToken);
            if (scanStream is not null)
            {
                var scan = await malwareScanner.ScanAsync(existingDocument, scanStream, cancellationToken);
                scan.DocumentVersionId = documentVersion.Id;
                documentVersion.ScanStatus = scan.Result;
                db.DocumentScanResults.Add(scan);
                existingDocument.ScanStatus = scan.Result;
                await db.SaveChangesAsync(cancellationToken);
            }

            db.VerificationEvidence.Add(new VerificationEvidence
            {
                ApplicationId = applicationId,
                ApplicationRequirementId = applicationRequirementId,
                DocumentId = existingDocument.Id,
                DocumentVersionId = documentVersion.Id,
                Status = "Submitted"
            });
            requirement.Status = "Submitted";
            await db.SaveChangesAsync(cancellationToken);

            return Ok(new { documentId = existingDocument.Id, scanStatus = existingDocument.ScanStatus, version = existingDocument.Version });
        }
        catch
        {
            await documentStorage.DeleteAsync(storageKey, cancellationToken);
            throw;
        }
    }

    [HttpGet("documents/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadDocument(Guid documentId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();

        var document = await db.Documents.AsNoTracking().FirstOrDefaultAsync(item => item.Id == documentId, cancellationToken);
        if (document is null) return NotFound();

        var isAdmin = await IsReadAdminAsync(user);
        var canManage = await CanManageOrganizationAsync(user, document.OrganizationId, cancellationToken);
        if (!isAdmin && !canManage) return NotFound();

        var documentVersion = await db.DocumentVersions.AsNoTracking()
            .Where(version => version.DocumentId == documentId)
            .OrderByDescending(version => version.VersionNumber)
            .FirstOrDefaultAsync(cancellationToken);
        if (documentVersion is null) return NotFound();

        if (documentVersion.ScanStatus is "Pending" or "Quarantined" or "Failed" || documentVersion.VerificationStatus is "Quarantined" or "Rejected")
            return StatusCode(423, new { status = "Document is not available for download or review until release." });

        var stream = await documentStorage.OpenReadAsync(documentVersion.StorageKey, cancellationToken);
        if (stream is null) return NotFound();

        return File(stream, documentVersion.MimeType, documentVersion.OriginalFileName, enableRangeProcessing: false);
    }

    [HttpGet("applications")]
    public async Task<IActionResult> ListApplications([FromQuery] string? status, [FromQuery] Guid? reviewerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await IsReadAdminAsync(user) || !HasVerifiedSessionMfa(user)) return StatusCode(403, new { status = "Verification administrator MFA is required." });

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.VerificationApplications.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(application => application.Status == status);
        if (reviewerId.HasValue) query = query.Where(application => application.AssignedReviewerUserId == reviewerId.Value);

        var records = await query
            .OrderBy(application => application.SubmittedAtUtc)
            .ThenBy(application => application.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var applicationIds = records.Select(application => application.Id).ToArray();
        var requirementsByApplication = await db.VerificationApplicationRequirements
            .AsNoTracking()
            .Where(item => applicationIds.Contains(item.ApplicationId))
            .Select(item => new
            {
                item.ApplicationId,
                Requirement = new VerificationRequirementResponse
                {
                    Id = item.RequirementVersion.Requirement.Id,
                    RequirementVersionId = item.RequirementVersionId,
                    Code = item.RequirementVersion.Requirement.Code,
                    Name = item.RequirementVersion.Requirement.Name,
                    Classification = item.RequirementVersion.Requirement.Classification,
                    Blocking = item.Blocking,
                    IsDemonstration = item.RequirementVersion.Requirement.IsDemonstration,
                    Status = item.Status
                }
            })
            .ToListAsync(cancellationToken);

        var response = records.Select(application => new VerificationApplicationResponse
        {
            Id = application.Id,
            Reference = application.Reference,
            OrganizationId = application.OrganizationId,
            Status = application.Status,
            CreatedAtUtc = application.CreatedAtUtc,
            SubmittedAtUtc = application.SubmittedAtUtc,
            Requirements = requirementsByApplication
                .Where(item => item.ApplicationId == application.Id)
                .Select(item => item.Requirement)
                .ToArray()
        }).ToArray();

        return Ok(new { page, pageSize, items = response });
    }

    [HttpPost("applications/{applicationId:guid}/evidence/{evidenceId:guid}/review")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewEvidence(Guid applicationId, Guid evidenceId, [FromBody] ReviewEvidenceRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await IsReviewAdminAsync(user) || !HasVerifiedSessionMfa(user)) return StatusCode(403, new { status = "Verification administrator MFA is required." });

        var evidence = await db.VerificationEvidence
            .Include(item => item.ApplicationRequirement)
            .Include(item => item.Document)
            .FirstOrDefaultAsync(item => item.Id == evidenceId && item.ApplicationId == applicationId, cancellationToken);
        if (evidence is null) return NotFound();

        var evidenceApplication = await db.VerificationApplications.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == applicationId, cancellationToken);
        if (evidenceApplication is null || evidenceApplication.Status is not ("Submitted" or "Assigned" or "UnderReview" or "Resubmitted"))
            return Conflict(new { status = "Evidence cannot be reviewed in the current application state." });

        if (request.Status is not ("Approved" or "Rejected"))
        {
            ModelState.AddModelError(nameof(request.Status), "Only Approved or Rejected is allowed.");
            return ValidationProblem(ModelState);
        }

        if (!evidence.DocumentVersionId.HasValue)
            return Conflict(new { status = "Evidence is missing an exact document version reference." });

        var documentVersion = await db.DocumentVersions
            .FirstOrDefaultAsync(version => version.Id == evidence.DocumentVersionId.Value && version.DocumentId == evidence.DocumentId, cancellationToken);
        if (documentVersion is null)
            return Conflict(new { status = "Evidence document version no longer exists." });

        if (documentVersion.ScanStatus is "Pending" or "Quarantined" or "Failed" || documentVersion.VerificationStatus is "Quarantined" or "Rejected")
            return Conflict(new { status = "Evidence cannot be reviewed until document scan release is complete." });

        evidence.Status = request.Status;
        evidence.ReviewerUserId = user.Id;
        evidence.ReviewedAtUtc = DateTimeOffset.UtcNow;
        evidence.ReviewReason = request.Reason;

        documentVersion.VerificationStatus = request.Status;
        evidence.Document.VerificationStatus = request.Status;
        evidence.Document.ReviewerUserId = user.Id;
        evidence.Document.ReviewedAtUtc = DateTimeOffset.UtcNow;
        evidence.ApplicationRequirement.Status = request.Status;

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { evidenceId = evidence.Id, status = evidence.Status });
    }

    [HttpPost("applications/{applicationId:guid}/decision")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideApplication(Guid applicationId, [FromBody] ReviewApplicationRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await IsReviewAdminAsync(user) || !HasVerifiedSessionMfa(user)) return StatusCode(403, new { status = "Verification administrator MFA is required." });

        var application = await db.VerificationApplications.FirstOrDefaultAsync(item => item.Id == applicationId, cancellationToken);
        if (application is null) return NotFound();
        if (application.Status is not ("Submitted" or "Assigned" or "UnderReview" or "Resubmitted"))
            return Conflict(new { status = "Application cannot receive a decision in the current state." });
        if (request.Decision is not ("Approved" or "Rejected" or "AdditionalInformationRequired" or "Suspended"))
        {
            ModelState.AddModelError(nameof(request.Decision), "Unsupported verification decision.");
            return ValidationProblem(ModelState);
        }

        var reviewerOwnsOrganization = await db.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == application.OrganizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken);
        if (reviewerOwnsOrganization)
            return StatusCode(403, new { status = "Administrators cannot decide verification for their own organization." });

        if (request.Decision == "Approved")
        {
            var unresolvedBlocking = await db.VerificationApplicationRequirements
                .Include(item => item.RequirementVersion).ThenInclude(version => version.Requirement)
                .Where(item => item.ApplicationId == applicationId && item.Blocking)
                .AnyAsync(item => item.Status != "Approved", cancellationToken);
            if (unresolvedBlocking) return Conflict(new { status = "Blocking evidence is not fully approved." });
        }

        var previousStatus = application.Status;
        application.Status = request.Decision;
        application.DecisionAtUtc = DateTimeOffset.UtcNow;
        application.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.VerificationDecisions.Add(new VerificationDecision
        {
            ApplicationId = application.Id,
            ReviewerUserId = user.Id,
            Decision = request.Decision,
            Reason = request.Reason,
            VerificationMethod = request.VerificationMethod,
            OfficialSourceReference = request.OfficialSourceReference,
            CorrelationId = HttpContext.TraceIdentifier
        });
        db.VerificationStateHistory.Add(new VerificationStateHistory
        {
            ApplicationId = application.Id,
            PreviousStatus = previousStatus,
            NewStatus = application.Status,
            ActorUserId = user.Id,
            Reason = request.Reason ?? "Administrator review decision",
            CorrelationId = HttpContext.TraceIdentifier
        });

        await db.SaveChangesAsync(cancellationToken);
        return Ok(await MapApplicationAsync(application.Id, cancellationToken));
    }

    [HttpPost("organizations/{organizationId:guid}/business-roles/{role}/decision")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideBusinessRole(Guid organizationId, string role, [FromBody] BusinessRoleDecisionRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await IsReviewAdminAsync(user) || !HasVerifiedSessionMfa(user)) return StatusCode(403, new { status = "Verification administrator MFA is required." });
        if (request.Decision is not ("Approved" or "Rejected"))
        {
            ModelState.AddModelError(nameof(request.Decision), "Only Approved or Rejected is allowed.");
            return ValidationProblem(ModelState);
        }

        var businessRole = await db.OrganizationBusinessRoles.FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.Role == role, cancellationToken);
        if (businessRole is null) return NotFound();
        if (await db.OrganizationMembers.AnyAsync(member => member.OrganizationId == organizationId && member.UserId == user.Id && member.Status == "Active", cancellationToken))
            return StatusCode(403, new { status = "Administrators cannot decide roles for their own organization." });
        if (request.Decision == "Approved" && !await db.VerificationApplications.AnyAsync(item => item.OrganizationId == organizationId && item.Status == "Approved", cancellationToken))
            return Conflict(new { status = "An approved verification application is required first." });

        businessRole.Status = request.Decision;
        db.AuditEvents.Add(new AgriTrade.Api.Audit.AuditEvent
        {
            ActorUserId = user.Id,
            OrganizationId = organizationId,
            EventType = "OrganizationBusinessRoleDecided",
            EntityType = "OrganizationBusinessRole",
            EntityId = businessRole.Id.ToString(),
            Result = "Succeeded",
            Details = $"{businessRole.Role}:{request.Decision} {request.Reason}".Trim(),
            CorrelationId = HttpContext.TraceIdentifier
        });
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { organizationId, role = businessRole.Role, status = businessRole.Status });
    }

    [HttpGet("organizations/{organizationId:guid}/eligibility")]
    public async Task<IActionResult> Eligibility(Guid organizationId, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!await CanManageOrganizationAsync(user, organizationId, cancellationToken)) return NotFound();

        var capabilityNames = new[] { "BrowseMarketplace", "CreatePurchaseRequirement", "PublishSupplierListing", "RespondToRfq" };
        var response = new List<TradingEligibilityResponse>();

        foreach (var capability in capabilityNames)
        {
            var eligible = await eligibilityService.IsEligibleAsync(organizationId, capability, cancellationToken);
            response.Add(new TradingEligibilityResponse
            {
                Capability = capability,
                Eligible = eligible,
                Reasons = eligible
                    ? new[] { "Account, organization, membership, role and verification evidence are currently eligible." }
                    : new[] { "A current approved verification scope and applicable evidence are required." }
            });
        }

        return Ok(response);
    }

    private async Task<VerificationApplicationResponse> MapApplicationAsync(Guid applicationId, CancellationToken cancellationToken)
    {
        var application = await db.VerificationApplications.AsNoTracking().FirstAsync(item => item.Id == applicationId, cancellationToken);
        var requirements = await db.VerificationApplicationRequirements
            .AsNoTracking()
            .Include(item => item.RequirementVersion).ThenInclude(version => version.Requirement)
            .Where(item => item.ApplicationId == applicationId)
            .Select(item => new VerificationRequirementResponse
            {
                Id = item.RequirementVersion.Requirement.Id,
                RequirementVersionId = item.RequirementVersionId,
                Code = item.RequirementVersion.Requirement.Code,
                Name = item.RequirementVersion.Requirement.Name,
                Classification = item.RequirementVersion.Requirement.Classification,
                Blocking = item.Blocking,
                IsDemonstration = item.RequirementVersion.Requirement.IsDemonstration,
                Status = item.Status
            })
            .ToArrayAsync(cancellationToken);

        return new VerificationApplicationResponse
        {
            Id = application.Id,
            Reference = application.Reference,
            OrganizationId = application.OrganizationId,
            Status = application.Status,
            CreatedAtUtc = application.CreatedAtUtc,
            SubmittedAtUtc = application.SubmittedAtUtc,
            Requirements = requirements
        };
    }
}
