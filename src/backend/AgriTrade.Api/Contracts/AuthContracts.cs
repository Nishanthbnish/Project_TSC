using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Contracts;

public sealed class RegisterRequest
{
    [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MinLength(12), MaxLength(128)] public string Password { get; set; } = string.Empty;
    [MaxLength(16)] public string PreferredLanguage { get; set; } = "en-IN";
    [MaxLength(64)] public string PreferredTimezone { get; set; } = "Asia/Kolkata";
}

public sealed class LoginRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(128)] public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public sealed record SessionResponse(Guid UserId, string Email, string FirstName, string LastName, Guid? OrganizationId, string? OrganizationReference, IReadOnlyCollection<string> Roles);
