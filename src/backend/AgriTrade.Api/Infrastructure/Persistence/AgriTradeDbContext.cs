using AgriTrade.Api.Audit;
using AgriTrade.Api.Domain;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Organizations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Infrastructure.Persistence;

public sealed class AgriTradeDbContext(DbContextOptions<AgriTradeDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<FoundationHealthRecord> FoundationHealthRecords => Set<FoundationHealthRecord>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public DbSet<OrganizationBusinessRole> OrganizationBusinessRoles => Set<OrganizationBusinessRole>();
    public DbSet<OrganizationInvitation> OrganizationInvitations => Set<OrganizationInvitation>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<OrganizationMemberRole> OrganizationMemberRoles => Set<OrganizationMemberRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>().ToTable("users", "identity");
        modelBuilder.Entity<IdentityRole<Guid>>().ToTable("roles", "identity");
        modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles", "identity");
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", "identity");
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", "identity");
        modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims", "identity");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", "identity");

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.LastName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.AccountStatus).HasMaxLength(32).IsRequired();
            entity.Property(user => user.EmailVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(user => user.PreferredLanguage).HasMaxLength(16).IsRequired();
            entity.Property(user => user.PreferredTimezone).HasMaxLength(64).IsRequired();
            entity.HasIndex(user => user.NormalizedEmail).IsUnique();
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable("organizations", "organizations");
            entity.HasKey(org => org.Id);
            entity.Property(org => org.Reference).HasMaxLength(32).IsRequired();
            entity.Property(org => org.LegalName).HasMaxLength(255).IsRequired();
            entity.Property(org => org.TradingName).HasMaxLength(255).IsRequired();
            entity.Property(org => org.OrganizationType).HasMaxLength(64).IsRequired();
            entity.Property(org => org.Country).HasMaxLength(2).IsRequired();
            entity.Property(org => org.VerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(org => org.OrganizationStatus).HasMaxLength(32).IsRequired();
            entity.Property(org => org.RowVersion).IsConcurrencyToken();
            entity.HasIndex(org => org.Reference).IsUnique();
            entity.HasIndex(org => new { org.OrganizationStatus, org.CreatedAtUtc, org.Id });
            entity.HasIndex(org => new { org.VerificationStatus, org.CreatedAtUtc, org.Id });
            entity.HasIndex(org => org.LegalName);
        });

        modelBuilder.Entity<OrganizationMember>(entity =>
        {
            entity.ToTable("organization_members", "organizations");
            entity.HasKey(member => member.Id);
            entity.Property(member => member.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(member => new { member.OrganizationId, member.UserId }).IsUnique();
            entity.HasIndex(member => new { member.UserId, member.Status });
            entity.HasIndex(member => new { member.OrganizationId, member.Status });
            entity.HasOne(member => member.Organization).WithMany(org => org.Members).HasForeignKey(member => member.OrganizationId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(member => member.User).WithMany().HasForeignKey(member => member.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrganizationBusinessRole>(entity =>
        {
            entity.ToTable("organization_business_roles", "organizations");
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Role).HasMaxLength(64).IsRequired();
            entity.Property(role => role.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(role => new { role.OrganizationId, role.Role }).IsUnique();
            entity.HasOne(role => role.Organization).WithMany(org => org.BusinessRoles).HasForeignKey(role => role.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrganizationInvitation>(entity =>
        {
            entity.ToTable("organization_invitations", "organizations");
            entity.HasKey(invitation => invitation.Id);
            entity.Property(invitation => invitation.EmailNormalized).HasMaxLength(256).IsRequired();
            entity.Property(invitation => invitation.AccessRole).HasMaxLength(64).IsRequired();
            entity.Property(invitation => invitation.Status).HasMaxLength(32).IsRequired();
            entity.Property(invitation => invitation.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(invitation => new { invitation.OrganizationId, invitation.EmailNormalized, invitation.Status });
            entity.HasIndex(invitation => invitation.ExpiresAtUtc);
            entity.HasOne(invitation => invitation.Organization).WithMany().HasForeignKey(invitation => invitation.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.ToTable("audit_events", "audit");
            entity.HasKey(audit => audit.Id);
            entity.Property(audit => audit.EventType).HasMaxLength(64).IsRequired();
            entity.Property(audit => audit.EntityType).HasMaxLength(64).IsRequired();
            entity.Property(audit => audit.EntityId).HasMaxLength(64).IsRequired();
            entity.Property(audit => audit.Result).HasMaxLength(32).IsRequired();
            entity.Property(audit => audit.CorrelationId).HasMaxLength(64);
            entity.HasIndex(audit => new { audit.OrganizationId, audit.OccurredAtUtc, audit.Id });
            entity.HasIndex(audit => new { audit.ActorUserId, audit.OccurredAtUtc, audit.Id });
        });

        var health = modelBuilder.Entity<FoundationHealthRecord>();
        health.ToTable("foundation_health_records", "public");
        health.HasKey(record => record.Id);
        health.Property(record => record.Id).ValueGeneratedNever();
        health.Property(record => record.CheckedAtUtc).IsRequired();
        health.Property(record => record.Status).HasMaxLength(32).IsRequired();
        health.HasIndex(record => record.CheckedAtUtc);

        modelBuilder.Entity<OrganizationMemberRole>(entity =>
        {
            entity.ToTable("organization_member_roles", "organizations");
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Role).HasMaxLength(64).IsRequired();
            entity.HasIndex(role => new { role.OrganizationMemberId, role.Role }).IsUnique();
            entity.HasOne(role => role.OrganizationMember).WithMany().HasForeignKey(role => role.OrganizationMemberId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
