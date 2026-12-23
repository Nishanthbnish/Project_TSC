using System.Security.Claims;

namespace AgriTrade.Api.Shared.Authorization;

public static class SessionAssurance
{
    public static bool HasCompletedMfa(ClaimsPrincipal principal)
    {
        return principal.HasClaim("amr", "mfa")
            && principal.HasClaim("mfa_completed", "true");
    }
}
