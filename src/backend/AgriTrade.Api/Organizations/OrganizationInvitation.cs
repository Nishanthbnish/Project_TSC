namespace AgriTrade.Api.Organizations;

public sealed class OrganizationInvitation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public Guid InvitedByUserId { get; set; }
    public string EmailNormalized { get; set; } = string.Empty;
    public string AccessRole { get; set; } = "ReadOnlyMember";
    public string Status { get; set; } = "Pending";
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AcceptedAtUtc { get; set; }

    public Organization Organization { get; set; } = null!;
}
