using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Contracts;

public sealed class CreateVerificationApplicationRequest
{
    [Required] public Guid OrganizationId { get; set; }
}

public sealed class SubmitVerificationApplicationRequest
{
    [Required] public Guid ApplicationId { get; set; }
}

public sealed class VerificationApplicationResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? AssignedReviewer { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset? SubmittedAtUtc { get; init; }
    public IReadOnlyCollection<VerificationRequirementResponse> Requirements { get; init; } = Array.Empty<VerificationRequirementResponse>();
}

public sealed class VerificationRequirementResponse
{
    public Guid Id { get; init; }
    public Guid RequirementVersionId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Classification { get; init; } = string.Empty;
    public bool Blocking { get; init; }
    public bool IsDemonstration { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class UploadVerificationDocumentRequest
{
    [Required] public Guid ApplicationId { get; set; }
    [Required] public Guid ApplicationRequirementId { get; set; }
    [Required, MaxLength(64)] public string Category { get; set; } = "BusinessRegistration";
    [MaxLength(255)] public string? IssuingAuthority { get; set; }
    [MaxLength(100)] public string? RegistrationNumber { get; set; }
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}

public sealed class DocumentResponse
{
    public Guid Id { get; init; }
    public string OriginalFileName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string MimeType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public string ScanStatus { get; init; } = string.Empty;
    public string VerificationStatus { get; init; } = string.Empty;
    public DateOnly? ExpiryDate { get; init; }
}

public sealed class ReviewEvidenceRequest
{
    [Required] public string Status { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Reason { get; set; }
}

public sealed class ReviewApplicationRequest
{
    [Required] public string Decision { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Reason { get; set; }
    [MaxLength(64)] public string? VerificationMethod { get; set; }
    [MaxLength(500)] public string? OfficialSourceReference { get; set; }
}

public sealed class InformationRequestInput
{
    [Required, MaxLength(2000)] public string Message { get; set; } = string.Empty;
}

public sealed class TradingEligibilityResponse
{
    public string Capability { get; init; } = string.Empty;
    public bool Eligible { get; init; }
    public IReadOnlyCollection<string> Reasons { get; init; } = Array.Empty<string>();
}

public sealed class BusinessRoleDecisionRequest
{
    [System.ComponentModel.DataAnnotations.Required] public string Decision { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.MaxLength(2000)] public string? Reason { get; set; }
}
