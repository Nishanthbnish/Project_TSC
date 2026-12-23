using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Contracts;

public sealed class CreateOrganizationRequest
{
    [Required, MaxLength(255)] public string LegalName { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string TradingName { get; set; } = string.Empty;
    [Required, MaxLength(64)] public string OrganizationType { get; set; } = string.Empty;
    [Required, RegularExpression("^[A-Z]{2}$")] public string Country { get; set; } = "IN";
    [MaxLength(100)] public string? StateOrProvince { get; set; }
    [MaxLength(100)] public string? DistrictOrCity { get; set; }
    [MaxLength(500)] public string? RegisteredAddress { get; set; }
    [MaxLength(20)] public string? PostalCode { get; set; }
    [EmailAddress, MaxLength(256)] public string? BusinessEmail { get; set; }
    [MaxLength(32)] public string? BusinessPhone { get; set; }
    [MaxLength(255)] public string? Website { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
    [MaxLength(15)] public string? Gstin { get; set; }
    [MaxLength(10)] public string? Pan { get; set; }
    [MaxLength(100)] public string? CorporateRegistrationNumber { get; set; }
    [MaxLength(15)] public string? Iec { get; set; }
    [Required, MinLength(1)] public IReadOnlyCollection<string> BusinessRoles { get; set; } = Array.Empty<string>();
}

public sealed class UpdateOrganizationRequest
{
    [Required, MaxLength(255)] public string TradingName { get; set; } = string.Empty;
    [MaxLength(100)] public string? StateOrProvince { get; set; }
    [MaxLength(100)] public string? DistrictOrCity { get; set; }
    [MaxLength(500)] public string? RegisteredAddress { get; set; }
    [MaxLength(20)] public string? PostalCode { get; set; }
    [EmailAddress, MaxLength(256)] public string? BusinessEmail { get; set; }
    [MaxLength(32)] public string? BusinessPhone { get; set; }
    [MaxLength(255)] public string? Website { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
}

public sealed record OrganizationResponse(
    Guid Id,
    string Reference,
    string LegalName,
    string TradingName,
    string OrganizationType,
    string Country,
    string? StateOrProvince,
    string? DistrictOrCity,
    string? RegisteredAddress,
    string? PostalCode,
    string? BusinessEmail,
    string? BusinessPhone,
    string? Website,
    string? Description,
    string OrganizationStatus,
    string VerificationStatus,
    IReadOnlyCollection<string> BusinessRoles,
    bool IsOwner,
    string MembershipStatus);

public sealed class SwitchOrganizationRequest
{
    [Required] public Guid OrganizationId { get; set; }
}
