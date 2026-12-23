namespace AgriTrade.Api.Verification;

public sealed class VerificationDecision
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ApplicationId { get; set; }
    public Guid ReviewerUserId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? VerificationMethod { get; set; }
    public string? OfficialSourceReference { get; set; }
    public DateTimeOffset DecisionAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string? CorrelationId { get; set; }

    public VerificationApplication Application { get; set; } = null!;
}
