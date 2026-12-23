using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Contracts;

public sealed class EmailVerificationRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
}

public sealed class VerifyEmailRequest
{
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public string Token { get; set; } = string.Empty;
}

public sealed class PasswordResetRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
}

public sealed class ConfirmPasswordResetRequest
{
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public string Token { get; set; } = string.Empty;
    [Required, MinLength(12), MaxLength(128)] public string NewPassword { get; set; } = string.Empty;
}

public sealed class MfaVerifyRequest
{
    [Required, MinLength(6), MaxLength(12)] public string Code { get; set; } = string.Empty;
}

public sealed class LoginMfaRequest
{
    [Required, MinLength(6), MaxLength(12)] public string Code { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public sealed record MfaSetupResponse(string SharedKey, string AuthenticatorUri);
public sealed record MfaStatusResponse(bool Enabled, bool HasRecoveryCodes);
