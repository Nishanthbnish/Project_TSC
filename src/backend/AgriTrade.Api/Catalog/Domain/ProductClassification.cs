namespace AgriTrade.Api.Catalog.Domain;

public sealed class ProductClassification
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProductId { get; set; }
    public string SystemCode { get; set; } = string.Empty;
    public string ClassificationCode { get; set; } = string.Empty;
    public string? Jurisdiction { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string? OfficialSourceReference { get; set; }
    public string ReviewStatus { get; set; } = "Unverified";
    public Guid? ReviewerUserId { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public int Version { get; set; } = 1;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public MasterProduct Product { get; set; } = null!;
}
