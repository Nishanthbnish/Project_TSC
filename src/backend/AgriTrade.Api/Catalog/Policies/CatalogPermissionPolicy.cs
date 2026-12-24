using System.Security.Claims;
using AgriTrade.Api.Shared.Authorization;

namespace AgriTrade.Api.Catalog.Policies;

public static class CatalogPermissionPolicy
{
    public static bool CanAdministrate(ClaimsPrincipal principal)
    {
        if (!SessionAssurance.HasCompletedMfa(principal)) return false;

        return principal.IsInRole("PlatformSuperAdministrator")
            || principal.IsInRole("CatalogAdministrator");
    }

    public static bool CanReviewClassifications(ClaimsPrincipal principal)
    {
        if (!SessionAssurance.HasCompletedMfa(principal)) return false;
        return principal.IsInRole("PlatformSuperAdministrator")
            || principal.IsInRole("CatalogAdministrator")
            || principal.IsInRole("ComplianceAdministrator");
    }
}
