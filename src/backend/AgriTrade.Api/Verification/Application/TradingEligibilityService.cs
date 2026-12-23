using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Verification.Application;

public sealed class TradingEligibilityService(AgriTradeDbContext db)
{
    public async Task<bool> IsEligibleAsync(Guid organizationId, string capability, CancellationToken cancellationToken)
    {
        var organization = await db.Organizations.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == organizationId, cancellationToken);
        if (organization is null || organization.OrganizationStatus != "Active") return false;

        var membershipCount = await db.OrganizationMembers.AsNoTracking()
            .CountAsync(item => item.OrganizationId == organizationId && item.Status == "Active", cancellationToken);
        if (membershipCount == 0) return false;

        var approved = await db.VerificationApplications.AsNoTracking()
            .Where(item => item.OrganizationId == organizationId && item.Status == "Approved")
            .OrderByDescending(item => item.DecisionAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
        if (approved is null) return false;

        var newerBlockingStatus = await db.VerificationApplications.AsNoTracking()
            .AnyAsync(item => item.OrganizationId == organizationId
                && item.DecisionAtUtc > approved.DecisionAtUtc
                && (item.Status == "Suspended" || item.Status == "Rejected" || item.Status == "Expired"), cancellationToken);
        if (newerBlockingStatus) return false;

        var blockingEvidence = await db.VerificationEvidence.AsNoTracking()
            .Include(item => item.Document)
            .Where(item => item.ApplicationId == approved.Id && item.ApplicationRequirement.Blocking)
            .AnyAsync(item => item.Status != "Approved"
                || item.Document.ScanStatus == "Pending"
                || item.Document.ScanStatus == "Quarantined"
                || item.Document.ScanStatus == "Failed"
                || item.Document.VerificationStatus != "Approved"
                || (item.Document.ExpiryDate.HasValue && item.Document.ExpiryDate.Value < DateOnly.FromDateTime(DateTime.UtcNow)), cancellationToken);

        if (blockingEvidence) return false;

        var capabilityRole = capability switch
        {
            "PublishSupplierListing" => "Supplier",
            "RespondToRfq" => "Supplier",
            "CreatePurchaseRequirement" => "Buyer",
            _ => null
        };

        if (capabilityRole is not null)
        {
            var hasRole = await db.OrganizationBusinessRoles.AsNoTracking()
                .AnyAsync(item => item.OrganizationId == organizationId && item.Role == capabilityRole && item.Status == "Approved", cancellationToken);
            if (!hasRole) return false;
        }

        return true;
    }
}
