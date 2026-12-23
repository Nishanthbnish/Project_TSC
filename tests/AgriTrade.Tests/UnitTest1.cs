using System.Security.Claims;
using AgriTrade.Api.Shared.Authorization;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Organizations;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Tests;

public class AgriTradeDbContextTests
{
    [Fact]
    public void FoundationHealthEntityIsMappedToPostgreSqlTable()
    {
        var options = new DbContextOptionsBuilder<AgriTradeDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=test-only")
            .Options;

        using var dbContext = new AgriTradeDbContext(options);
        var entity = dbContext.Model.FindEntityType(typeof(AgriTrade.Api.Domain.FoundationHealthRecord));

        Assert.NotNull(entity);
        Assert.Equal("foundation_health_records", entity.GetTableName());
        Assert.Single(entity.FindPrimaryKey()?.Properties ?? []);
        Assert.Contains(entity.GetIndexes(), index => index.Properties.Single().Name == "CheckedAtUtc");
    }

    [Fact]
    public void IdentityAndOrganizationEntitiesAreMappedWithIntegrityIndexes()
    {
        var options = new DbContextOptionsBuilder<AgriTradeDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=test-only")
            .Options;

        using var dbContext = new AgriTradeDbContext(options);

        var user = dbContext.Model.FindEntityType(typeof(ApplicationUser));
        var organization = dbContext.Model.FindEntityType(typeof(Organization));
        var member = dbContext.Model.FindEntityType(typeof(OrganizationMember));
        var audit = dbContext.Model.FindEntityType(typeof(AgriTrade.Api.Audit.AuditEvent));

        Assert.NotNull(user);
        Assert.Equal("users", user.GetTableName());
        Assert.Equal("identity", user.GetSchema());
        Assert.Contains(user.GetIndexes(), index => index.IsUnique && index.Properties.Single().Name == "NormalizedEmail");

        Assert.NotNull(organization);
        Assert.Equal("organizations", organization.GetTableName());
        Assert.Contains(organization.GetIndexes(), index => index.IsUnique && index.Properties.Single().Name == "Reference");

        Assert.NotNull(member);
        Assert.Equal("organization_members", member.GetTableName());
        Assert.Contains(member.GetIndexes(), index => index.IsUnique && index.Properties.Count == 2);

        Assert.NotNull(audit);
        Assert.Equal("audit_events", audit.GetTableName());
        Assert.Contains(audit.GetIndexes(), index => index.Properties.Count == 3);
    }
}

public class DevelopmentEmailDeliveryAdapterTests
{
    [Fact]
    public async Task LocalAdapterRetainsVerificationAndResetLinksForTesting()
    {
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<AgriTrade.Api.Identity.DevelopmentEmailDeliveryAdapter>.Instance;
        var adapter = new AgriTrade.Api.Identity.DevelopmentEmailDeliveryAdapter(logger);
        var user = new AgriTrade.Api.Identity.ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            Email = "verification@example.com",
            NormalizedEmail = "VERIFICATION@EXAMPLE.COM"
        };

        await adapter.SendEmailVerificationAsync(user, "http://localhost/verify/test", CancellationToken.None);
        await adapter.SendPasswordResetAsync(user, "http://localhost/reset/test", CancellationToken.None);

        Assert.True(adapter.TryGetVerificationLink(user.Email!, out var verificationLink));
        Assert.Equal("http://localhost/verify/test", verificationLink);
        Assert.True(adapter.TryGetResetLink(user.Email!, out var resetLink));
        Assert.Equal("http://localhost/reset/test", resetLink);
    }
}

public class InvitationTokenSecurityTests
{
    [Fact]
    public void MalformedInvitationTokenIsRejectedSafely()
    {
        Assert.False(InvitationTokenSecurity.Verify("not-hex", "00"));
        Assert.False(InvitationTokenSecurity.Verify("", "00"));
        Assert.False(InvitationTokenSecurity.Verify("00", ""));
    }

    [Fact]
    public void ValidInvitationTokenMatchesStoredHash()
    {
        var token = "a1b2c3";
        var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Convert.FromHexString(token))).ToLowerInvariant();

        Assert.True(InvitationTokenSecurity.Verify(token, hash));
        Assert.False(InvitationTokenSecurity.Verify("a1b2c4", hash));
    }
}

public class DocumentSecurityValidatorTests
{
    [Fact]
    public void ValidPdfSignatureAndMimeAreAccepted()
    {
        using var stream = new MemoryStream("%PDF-1.4\nfictional"u8.ToArray());

        Assert.True(DocumentSecurityValidator.Validate(stream, "fictional.pdf", "application/pdf", out var reason));
        Assert.True(string.IsNullOrEmpty(reason));
    }

    [Fact]
    public void ExecutableAndMimeMismatchAreRejected()
    {
        using var executable = new MemoryStream([0x4D, 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00]);
        Assert.False(DocumentSecurityValidator.Validate(executable, "malware.exe", "application/octet-stream", out var reason));
        Assert.NotEmpty(reason);

        using var mismatchedPdf = new MemoryStream("%PDF-1.4\nfictional"u8.ToArray());
        Assert.False(DocumentSecurityValidator.Validate(mismatchedPdf, "document.pdf", "image/png", out reason));
        Assert.NotEmpty(reason);
    }
}

public class SessionAndRolePolicyTests
{
    [Fact]
    public void MfaAssuranceRequiresBothMfaClaims()
    {
        var incomplete = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("amr", "mfa") }, "cookie"));
        Assert.False(SessionAssurance.HasCompletedMfa(incomplete));

        var complete = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("amr", "mfa"),
            new Claim("mfa_completed", "true")
        }, "cookie"));
        Assert.True(SessionAssurance.HasCompletedMfa(complete));
    }

    [Fact]
    public void OrganizationRolePolicyCanonicalizesOnlyDelegableRoles()
    {
        Assert.True(OrganizationRolePolicy.IsDelegableRole("compliancemanager"));
        Assert.Equal("ComplianceManager", OrganizationRolePolicy.Canonicalize("compliancemanager"));
        Assert.False(OrganizationRolePolicy.IsDelegableRole("OrganizationOwner"));
        Assert.Throws<ArgumentException>(() => OrganizationRolePolicy.Canonicalize("PlatformSuperAdministrator"));
    }

    [Fact]
    public void ExactDocumentVersionMappingsArePresent()
    {
        var options = new DbContextOptionsBuilder<AgriTradeDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=test-only")
            .Options;

        using var dbContext = new AgriTradeDbContext(options);
        var evidence = dbContext.Model.FindEntityType(typeof(AgriTrade.Api.Verification.VerificationEvidence));
        var scan = dbContext.Model.FindEntityType(typeof(AgriTrade.Api.Documents.DocumentScanResult));

        Assert.NotNull(evidence);
        Assert.NotNull(evidence.FindProperty("DocumentVersionId"));
        Assert.NotNull(scan);
        Assert.NotNull(scan.FindProperty("DocumentVersionId"));
    }
}
