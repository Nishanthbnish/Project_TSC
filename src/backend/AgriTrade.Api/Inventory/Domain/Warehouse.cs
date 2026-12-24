using AgriTrade.Api.Organizations;

namespace AgriTrade.Api.Inventory.Domain;

public sealed class Warehouse
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Reference { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WarehouseType { get; set; } = "General";
    public string Country { get; set; } = "IN";
    public string? StateOrProvince { get; set; }
    public string? DistrictOrCity { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public string? StorageCapabilities { get; set; }
    public string? ContactInformation { get; set; }
    public string OperationalStatus { get; set; } = "Active";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public long RowVersion { get; set; }

    public Organization Organization { get; set; } = null!;
}
