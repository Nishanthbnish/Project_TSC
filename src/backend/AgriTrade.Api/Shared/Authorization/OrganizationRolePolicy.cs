namespace AgriTrade.Api.Shared.Authorization;

public static class OrganizationRolePolicy
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        "OrganizationAdministrator", "ProcurementManager", "SalesManager", "InventoryManager",
        "ComplianceManager", "QualityManager", "FinanceManager", "ReadOnlyMember"
    };

    public static bool IsDelegableRole(string role) => Allowed.Contains(role);

    public static string Canonicalize(string role)
    {
        foreach (var allowed in Allowed)
        {
            if (allowed.Equals(role, StringComparison.OrdinalIgnoreCase)) return allowed;
        }
        throw new ArgumentException("Unsupported organization access role.", nameof(role));
    }
}
