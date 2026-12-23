namespace AgriTrade.Api.Organizations;

public sealed class Organization
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string TradingName { get; set; } = string.Empty;
    public string OrganizationType { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? StateOrProvince { get; set; }
    public string? DistrictOrCity { get; set; }
    public string? RegisteredAddress { get; set; }
    public string? PostalCode { get; set; }
    public string? BusinessEmail { get; set; }
    public string? BusinessPhone { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public string? Gstin { get; set; }
    public string? Pan { get; set; }
    public string? CorporateRegistrationNumber { get; set; }
    public string? Iec { get; set; }
    public string OrganizationStatus { get; set; } = "Active";
    public string VerificationStatus { get; set; } = "NotSubmitted";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public uint RowVersion { get; set; }

    public ICollection<OrganizationMember> Members { get; set; } = new List<OrganizationMember>();
    public ICollection<OrganizationBusinessRole> BusinessRoles { get; set; } = new List<OrganizationBusinessRole>();
}
