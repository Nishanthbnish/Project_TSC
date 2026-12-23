using AgriTrade.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Infrastructure.Persistence;

public sealed class AgriTradeDbContext(DbContextOptions<AgriTradeDbContext> options)
    : DbContext(options)
{
    public DbSet<FoundationHealthRecord> FoundationHealthRecords => Set<FoundationHealthRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var health = modelBuilder.Entity<FoundationHealthRecord>();
        health.ToTable("foundation_health_records");
        health.HasKey(record => record.Id);
        health.Property(record => record.Id).ValueGeneratedNever();
        health.Property(record => record.CheckedAtUtc).IsRequired();
        health.Property(record => record.Status).HasMaxLength(32).IsRequired();
        health.HasIndex(record => record.CheckedAtUtc);
    }
}
