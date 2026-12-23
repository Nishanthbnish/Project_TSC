using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Contracts;

public sealed record OrganizationMemberResponse(Guid Id, Guid UserId, string Email, string Name, bool IsOwner, string Status, string[] AccessRoles);

public sealed class InviteMemberRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(64)] public string AccessRole { get; set; } = "ReadOnlyMember";
}

public sealed class UpdateMemberRequest
{
    [Required, MaxLength(32)] public string Status { get; set; } = "Active";
    public IReadOnlyCollection<string> AccessRoles { get; set; } = Array.Empty<string>();
}

public sealed class AcceptOrganizationInvitationRequest
{
    [Required, MaxLength(128)] public string Token { get; set; } = string.Empty;
}
