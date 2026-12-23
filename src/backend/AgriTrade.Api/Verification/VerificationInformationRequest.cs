namespace AgriTrade.Api.Verification;

public sealed class VerificationInformationRequest
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ApplicationId { get; set; }
    public Guid RequestedByUserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public DateTimeOffset RequestedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? RespondedAtUtc { get; set; }

    public VerificationApplication Application { get; set; } = null!;
}
