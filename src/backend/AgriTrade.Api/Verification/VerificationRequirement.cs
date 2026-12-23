namespace AgriTrade.Api.Verification;

public sealed class VerificationRequirement
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "BusinessRegistration";
    public string Classification { get; set; } = "Mandatory";
    public string PublicationStatus { get; set; } = "Draft";
    public bool Blocking { get; set; } = true;
    public DateTimeOffset EffectiveFromUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EffectiveToUtc { get; set; }
    public string? OfficialSourceReference { get; set; }
    public bool IsDemonstration { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
