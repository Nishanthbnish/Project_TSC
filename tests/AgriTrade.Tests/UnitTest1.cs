using AgriTrade.Api.Infrastructure.Persistence;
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
}
