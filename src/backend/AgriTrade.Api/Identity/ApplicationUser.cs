using Microsoft.AspNetCore.Identity;

namespace AgriTrade.Api.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AccountStatus { get; set; } = "Active";
    public string EmailVerificationStatus { get; set; } = "Pending";
    public string PreferredLanguage { get; set; } = "en-IN";
    public string PreferredTimezone { get; set; } = "Asia/Kolkata";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastSuccessfulLoginAtUtc { get; set; }
}
