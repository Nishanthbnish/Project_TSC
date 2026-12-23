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
