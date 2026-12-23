using AgriTrade.Api.Documents;

namespace AgriTrade.Api.Verification;

public sealed class VerificationEvidence
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ApplicationId { get; set; }
    public Guid ApplicationRequirementId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid? DocumentVersionId { get; set; }
    public string Status { get; set; } = "Submitted";
    public Guid? ReviewerUserId { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public string? ReviewReason { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public VerificationApplication Application { get; set; } = null!;
    public VerificationApplicationRequirement ApplicationRequirement { get; set; } = null!;
    public BusinessDocument Document { get; set; } = null!;
}
