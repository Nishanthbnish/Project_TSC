namespace AgriTrade.Api.Organizations;

public sealed class OrganizationBusinessRole
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = "PendingVerification";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public Organization Organization { get; set; } = null!;
}
