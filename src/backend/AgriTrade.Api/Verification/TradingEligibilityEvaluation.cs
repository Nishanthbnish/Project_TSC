namespace AgriTrade.Api.Verification;

public sealed class TradingEligibilityEvaluation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public string Capability { get; set; } = string.Empty;
    public bool Eligible { get; set; }
    public string ReasonsJson { get; set; } = "[]";
    public Guid? VerificationApplicationId { get; set; }
    public DateTimeOffset EvaluatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
