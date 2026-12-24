namespace AgriTrade.Api.Catalog.Domain;

public sealed class ProductMedia
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProductId { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string? AlternativeText { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public string ModerationStatus { get; set; } = "Pending";
    public Guid UploadedByUserId { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public MasterProduct Product { get; set; } = null!;
}
