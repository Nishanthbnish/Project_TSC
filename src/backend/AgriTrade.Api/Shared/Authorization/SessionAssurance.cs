using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace AgriTrade.Api.Shared.Authorization;

public static class SessionAssurance
{
    public static bool HasCompletedMfa(ClaimsPrincipal principal)
    {
        return principal.HasClaim("amr", "mfa")
            && principal.HasClaim("mfa_completed", "true");
    }

    /// <summary>
    /// Security-stamp revalidation rebuilds the principal from the store, which would drop the session's MFA evidence.
    /// It only runs after the stamp was verified, so the evidence of the same session is carried over.
    /// </summary>
    public static Task PreserveMfaClaims(SecurityStampRefreshingPrincipalContext context)
    {
        if (context.CurrentPrincipal is { } current && HasCompletedMfa(current)
            && context.NewPrincipal?.Identity is ClaimsIdentity identity && !HasCompletedMfa(context.NewPrincipal))
        {
            identity.AddClaim(new Claim("amr", "mfa"));
            identity.AddClaim(new Claim("mfa_completed", "true"));
        }
        return Task.CompletedTask;
    }
}
