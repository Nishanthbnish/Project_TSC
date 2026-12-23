namespace AgriTrade.Api.Verification;

public sealed class VerificationStateHistory
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ApplicationId { get; set; }
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public Guid ActorUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? CorrelationId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public VerificationApplication Application { get; set; } = null!;
}
