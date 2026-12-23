namespace AgriTrade.Api.Documents;

public sealed class BusinessDocument
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public string AssociatedEntityType { get; set; } = "Organization";
    public Guid AssociatedEntityId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string StorageKey { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string Sha256Hash { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public string? IssuingAuthority { get; set; }
    public string? RegistrationNumber { get; set; }
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string ScanStatus { get; set; } = "Pending";
    public string VerificationStatus { get; set; } = "PendingReview";
    public Guid UploadedByUserId { get; set; }
    public Guid? ReviewerUserId { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
