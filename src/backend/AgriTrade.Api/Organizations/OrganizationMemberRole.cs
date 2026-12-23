namespace AgriTrade.Api.Organizations;

public sealed class OrganizationMemberRole
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationMemberId { get; set; }
    public string Role { get; set; } = "ReadOnlyMember";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public OrganizationMember OrganizationMember { get; set; } = null!;
}
