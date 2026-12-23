using AgriTrade.Api.Identity;

namespace AgriTrade.Api.Organizations;

public sealed class OrganizationMember
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public Guid UserId { get; set; }
    public bool IsOwner { get; set; }
    public string Status { get; set; } = "Active";
    public DateTimeOffset JoinedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SuspendedAtUtc { get; set; }

    public Organization Organization { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
