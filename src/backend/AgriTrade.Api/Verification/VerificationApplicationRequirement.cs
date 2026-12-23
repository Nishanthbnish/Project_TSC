namespace AgriTrade.Api.Verification;

public sealed class VerificationApplicationRequirement
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ApplicationId { get; set; }
    public Guid RequirementVersionId { get; set; }
    public string Status { get; set; } = "NotSubmitted";
    public bool Blocking { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public VerificationApplication Application { get; set; } = null!;
    public VerificationRequirementVersion RequirementVersion { get; set; } = null!;
}
