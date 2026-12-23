using System.Collections.Concurrent;
using Microsoft.Extensions.Options;

namespace AgriTrade.Api.Identity;

public sealed class DevelopmentEmailDeliveryAdapter(
    ILogger<DevelopmentEmailDeliveryAdapter> logger) : IEmailDeliveryAdapter
{
    private readonly ConcurrentDictionary<string, string> verificationLinks = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> resetLinks = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> invitationLinks = new(StringComparer.OrdinalIgnoreCase);

    public Task SendEmailVerificationAsync(ApplicationUser user, string verificationLink, CancellationToken cancellationToken)
    {
        verificationLinks[user.Email ?? string.Empty] = verificationLink;
        logger.LogInformation("Development email verification prepared for {Email}: {VerificationLink}", user.Email, verificationLink);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(ApplicationUser user, string resetLink, CancellationToken cancellationToken)
    {
        resetLinks[user.Email ?? string.Empty] = resetLink;
        logger.LogInformation("Development password reset prepared for {Email}: {ResetLink}", user.Email, resetLink);
        return Task.CompletedTask;
    }

    public Task SendOrganizationInvitationAsync(string email, string invitationLink, CancellationToken cancellationToken)
    {
        invitationLinks[email] = invitationLink;
        logger.LogInformation("Development organization invitation prepared for {Email}: {InvitationLink}", email, invitationLink);
        return Task.CompletedTask;
    }

    public bool TryGetVerificationLink(string email, out string? link)
        => verificationLinks.TryGetValue(email, out link);

    public bool TryGetResetLink(string email, out string? link)
        => resetLinks.TryGetValue(email, out link);

    public bool TryGetInvitationLink(string email, out string? link)
        => invitationLinks.TryGetValue(email, out link);
}
