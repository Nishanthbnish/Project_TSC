using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Shared.Authorization;

public static class OrganizationAccess
{
    public static readonly string[] ListingManagers = ["OrganizationAdministrator", "SalesManager"];
    public static readonly string[] InventoryManagers = ["OrganizationAdministrator", "InventoryManager"];
    public static readonly string[] ReservationManagers = ["OrganizationAdministrator", "InventoryManager", "SalesManager"];
    public static readonly string[] AllocationManagers = ["OrganizationAdministrator", "InventoryManager", "SalesManager"];
    public static readonly string[] QualityReviewers = ["OrganizationAdministrator", "InventoryManager", "QualityManager"];

    /// <summary>True when the user is an active member who is the owner or holds one of the roles.</summary>
    public static Task<bool> HasRoleAsync(AgriTradeDbContext db, Guid organizationId, Guid userId, string[] roles, CancellationToken cancellationToken)
        => db.OrganizationMembers.AsNoTracking().AnyAsync(member =>
            member.OrganizationId == organizationId && member.UserId == userId && member.Status == "Active"
            && (member.IsOwner || db.OrganizationMemberRoles.Any(role => role.OrganizationMemberId == member.Id && roles.Contains(role.Role))),
            cancellationToken);
}