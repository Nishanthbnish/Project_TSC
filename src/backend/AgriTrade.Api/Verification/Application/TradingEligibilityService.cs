using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Verification.Application;

public sealed class TradingEligibilityService(AgriTradeDbContext db, IConfiguration configuration, IHostEnvironment environment)
{
    public static readonly string[] SupplierRoles = ["Supplier", "Farmer", "AgriculturalAggregator", "Manufacturer", "FoodProcessor", "Wholesaler", "Distributor", "Exporter"];

    // Demonstration requirements never grant eligibility outside an explicitly opted-in Development environment.
    public bool AllowDemonstration => environment.IsDevelopment() && configuration.GetValue<bool>("Marketplace:AllowDemonstrationEligibility");

    public Task<bool> IsEligibleAsync(Guid organizationId, string capability, CancellationToken cancellationToken)
        => EligibleOrganizationIds(capability).AnyAsync(id => id == organizationId, cancellationToken);

    /// <summary>Composable query of currently eligible organizations; the single source of eligibility truth.</summary>
    public IQueryable<Guid> EligibleOrganizationIds(string capability) => EligibleOrganizationIds(capability, AllowDemonstration);

    public IQueryable<Guid> EligibleOrganizationIds(string capability, bool allowDemonstration)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var organizations = db.Organizations.Where(organization => organization.OrganizationStatus == "Active"
            && db.OrganizationMembers.Any(member => member.OrganizationId == organization.Id && member.Status == "Active")
            && db.VerificationApplications.Any(approved => approved.OrganizationId == organization.Id && approved.Status == "Approved"
                && !db.VerificationApplications.Any(newer => newer.OrganizationId == organization.Id
                    && newer.DecisionAtUtc > approved.DecisionAtUtc
                    && (newer.Status == "Approved" || newer.Status == "Suspended" || newer.Status == "Rejected" || newer.Status == "Expired"))
                && !db.VerificationEvidence.Any(evidence => evidence.ApplicationId == approved.Id && evidence.ApplicationRequirement.Blocking
                    && (evidence.Status != "Approved"
                        || evidence.Document.ScanStatus == "Pending"
                        || evidence.Document.ScanStatus == "Quarantined"
                        || evidence.Document.ScanStatus == "Failed"
                        || evidence.Document.VerificationStatus != "Approved"
                        || (evidence.Document.ExpiryDate != null && evidence.Document.ExpiryDate < today)))
                && !db.VerificationApplicationRequirements.Any(requirement => requirement.ApplicationId == approved.Id && requirement.Blocking
                    && !db.VerificationEvidence.Any(evidence => evidence.ApplicationRequirementId == requirement.Id && evidence.Status == "Approved"))
                && (allowDemonstration || db.VerificationApplicationRequirements.Any(requirement => requirement.ApplicationId == approved.Id
                    && requirement.Blocking && !requirement.RequirementVersion.Requirement.IsDemonstration))));

        string[]? roles = capability switch
        {
            "PublishSupplierListing" or "RespondToRfq" => SupplierRoles,
            "CreatePurchaseRequirement" or "BuyerMarketplaceAccess" => ["Buyer"],
            _ => null
        };
        if (roles is not null)
        {
            organizations = organizations.Where(organization => db.OrganizationBusinessRoles.Any(role =>
                role.OrganizationId == organization.Id && role.Status == "Approved" && roles.Contains(role.Role)));
        }

        return organizations.Select(organization => organization.Id);
    }
}
public static class DemonstrationEligibilityGuard
{
    public static void Validate(IConfiguration configuration, IHostEnvironment environment)
    {
        if (!environment.IsDevelopment() && configuration.GetValue<bool>("Marketplace:AllowDemonstrationEligibility"))
            throw new InvalidOperationException("Marketplace:AllowDemonstrationEligibility is permitted only in the Development environment.");
    }
}
