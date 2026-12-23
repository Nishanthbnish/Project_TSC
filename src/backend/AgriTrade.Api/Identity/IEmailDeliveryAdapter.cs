namespace AgriTrade.Api.Identity;

public interface IEmailDeliveryAdapter
{
    Task SendEmailVerificationAsync(ApplicationUser user, string verificationLink, CancellationToken cancellationToken);
    Task SendPasswordResetAsync(ApplicationUser user, string resetLink, CancellationToken cancellationToken);
    Task SendOrganizationInvitationAsync(string email, string invitationLink, CancellationToken cancellationToken);
}
