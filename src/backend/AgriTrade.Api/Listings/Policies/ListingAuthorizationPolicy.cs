using System.Security.Claims;
using AgriTrade.Api.Shared.Authorization;

namespace AgriTrade.Api.Listings.Policies;

public static class ListingAuthorizationPolicy
{
    public static bool CanManageListing(ClaimsPrincipal principal)
        => SessionAssurance.HasCompletedMfa(principal);
}
