namespace AgriTrade.Api.Verification;

public sealed class VerificationApplication
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public Guid SubmittedByUserId { get; set; }
    public Guid? AssignedReviewerUserId { get; set; }
    public string Status { get; set; } = "Draft";
    public int ConcurrencyVersion { get; set; } = 1;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public DateTimeOffset? DecisionAtUtc { get; set; }

    public ICollection<VerificationApplicationRequirement> ApplicationRequirements { get; set; } = new List<VerificationApplicationRequirement>();
    public ICollection<VerificationEvidence> Evidence { get; set; } = new List<VerificationEvidence>();
    public ICollection<VerificationStateHistory> StateHistory { get; set; } = new List<VerificationStateHistory>();
}
