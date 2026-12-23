namespace AgriTrade.Api.Verification;

public sealed class VerificationRequirementVersion
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid RequirementId { get; set; }
    public int VersionNumber { get; set; }
    public string ApplicableCountriesJson { get; set; } = "[]";
    public string ApplicableOrganizationTypesJson { get; set; } = "[]";
    public string ApplicableBusinessRolesJson { get; set; } = "[]";
    public string ApplicabilityConditionsJson { get; set; } = "{}";
    public string RequiredEvidenceType { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "Draft";
    public DateTimeOffset EffectiveFromUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EffectiveToUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public VerificationRequirement Requirement { get; set; } = null!;
}
