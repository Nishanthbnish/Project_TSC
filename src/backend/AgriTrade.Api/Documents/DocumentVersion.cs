namespace AgriTrade.Api.Documents;

public sealed class DocumentVersion
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid DocumentId { get; set; }
    public int VersionNumber { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string Sha256Hash { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string ScanStatus { get; set; } = "Pending";
    public string VerificationStatus { get; set; } = "PendingReview";
    public Guid UploadedByUserId { get; set; }
    public string? ReplacementReason { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public BusinessDocument Document { get; set; } = null!;
}
