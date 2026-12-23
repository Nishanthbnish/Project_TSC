using AgriTrade.Api.Audit;
using AgriTrade.Api.Domain;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Organizations;
using AgriTrade.Api.Verification;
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
    public DbSet<BusinessDocument> Documents => Set<BusinessDocument>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();
    public DbSet<DocumentScanResult> DocumentScanResults => Set<DocumentScanResult>();
    public DbSet<VerificationRequirement> VerificationRequirements => Set<VerificationRequirement>();
    public DbSet<VerificationRequirementVersion> VerificationRequirementVersions => Set<VerificationRequirementVersion>();
    public DbSet<VerificationApplication> VerificationApplications => Set<VerificationApplication>();
    public DbSet<VerificationApplicationRequirement> VerificationApplicationRequirements => Set<VerificationApplicationRequirement>();
    public DbSet<VerificationEvidence> VerificationEvidence => Set<VerificationEvidence>();
    public DbSet<VerificationDecision> VerificationDecisions => Set<VerificationDecision>();
    public DbSet<VerificationStateHistory> VerificationStateHistory => Set<VerificationStateHistory>();
    public DbSet<VerificationInformationRequest> VerificationInformationRequests => Set<VerificationInformationRequest>();
    public DbSet<TradingEligibilityEvaluation> TradingEligibilityEvaluations => Set<TradingEligibilityEvaluation>();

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

        modelBuilder.Entity<BusinessDocument>(entity =>
        {
            entity.ToTable("documents", "documents");
            entity.HasKey(document => document.Id);
            entity.Property(document => document.Category).HasMaxLength(64).IsRequired();
            entity.Property(document => document.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(document => document.StorageKey).HasMaxLength(255).IsRequired();
            entity.Property(document => document.MimeType).HasMaxLength(128).IsRequired();
            entity.Property(document => document.Sha256Hash).HasMaxLength(64).IsRequired();
            entity.Property(document => document.ScanStatus).HasMaxLength(32).IsRequired();
            entity.Property(document => document.VerificationStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(document => new { document.OrganizationId, document.Category, document.ExpiryDate });
            entity.HasIndex(document => new { document.OrganizationId, document.UploadedAtUtc, document.Id });
            entity.HasOne<Organization>().WithMany().HasForeignKey(document => document.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentVersion>(entity =>
        {
            entity.ToTable("document_versions", "documents");
            entity.HasKey(version => version.Id);
            entity.HasIndex(version => new { version.DocumentId, version.VersionNumber }).IsUnique();
            entity.Property(version => version.StorageKey).HasMaxLength(255).IsRequired();
            entity.Property(version => version.Sha256Hash).HasMaxLength(64).IsRequired();
            entity.HasOne(version => version.Document).WithMany().HasForeignKey(version => version.DocumentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentScanResult>(entity =>
        {
            entity.ToTable("document_scan_results", "documents");
            entity.HasKey(result => result.Id);
            entity.HasIndex(result => new { result.DocumentId, result.DocumentVersionId, result.ScannedAtUtc });
            entity.HasOne(result => result.Document).WithMany().HasForeignKey(result => result.DocumentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VerificationRequirement>(entity =>
        {
            entity.ToTable("verification_requirements", "verification");
            entity.HasKey(requirement => requirement.Id);
            entity.Property(requirement => requirement.Code).HasMaxLength(64).IsRequired();
            entity.Property(requirement => requirement.Name).HasMaxLength(255).IsRequired();
            entity.Property(requirement => requirement.Category).HasMaxLength(64).IsRequired();
            entity.Property(requirement => requirement.Classification).HasMaxLength(32).IsRequired();
            entity.HasIndex(requirement => requirement.Code).IsUnique();
        });

        modelBuilder.Entity<VerificationRequirementVersion>(entity =>
        {
            entity.ToTable("verification_requirement_versions", "verification");
            entity.HasKey(version => version.Id);
            entity.HasIndex(version => new { version.RequirementId, version.VersionNumber }).IsUnique();
            entity.Property(version => version.RequiredEvidenceType).HasMaxLength(64).IsRequired();
            entity.HasOne(version => version.Requirement).WithMany().HasForeignKey(version => version.RequirementId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VerificationApplication>(entity =>
        {
            entity.ToTable("verification_applications", "verification");
            entity.HasKey(application => application.Id);
            entity.Property(application => application.Reference).HasMaxLength(32).IsRequired();
            entity.Property(application => application.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(application => application.Reference).IsUnique();
            entity.HasIndex(application => new { application.OrganizationId, application.Status, application.CreatedAtUtc, application.Id });
            entity.HasIndex(application => new { application.AssignedReviewerUserId, application.Status, application.SubmittedAtUtc });
            entity.HasOne<Organization>().WithMany().HasForeignKey(application => application.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(application => application.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VerificationApplicationRequirement>(entity =>
        {
            entity.ToTable("verification_application_requirements", "verification");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.ApplicationId, item.RequirementVersionId }).IsUnique();
            entity.HasOne(item => item.Application).WithMany(application => application.ApplicationRequirements).HasForeignKey(item => item.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.RequirementVersion).WithMany().HasForeignKey(item => item.RequirementVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VerificationEvidence>(entity =>
        {
            entity.ToTable("verification_evidence", "verification");
            entity.HasKey(evidence => evidence.Id);
            entity.Property(evidence => evidence.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(evidence => new { evidence.ApplicationId, evidence.DocumentVersionId, evidence.Status });
            entity.HasOne(evidence => evidence.Application).WithMany(application => application.Evidence).HasForeignKey(evidence => evidence.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(evidence => evidence.ApplicationRequirement).WithMany().HasForeignKey(evidence => evidence.ApplicationRequirementId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(evidence => evidence.Document).WithMany().HasForeignKey(evidence => evidence.DocumentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VerificationDecision>(entity =>
        {
            entity.ToTable("verification_decisions", "verification");
            entity.HasKey(decision => decision.Id);
            entity.Property(decision => decision.Decision).HasMaxLength(32).IsRequired();
            entity.HasIndex(decision => new { decision.ApplicationId, decision.DecisionAtUtc, decision.Id });
            entity.HasOne(decision => decision.Application).WithMany().HasForeignKey(decision => decision.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VerificationStateHistory>(entity =>
        {
            entity.ToTable("verification_state_history", "verification");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.NewStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(history => new { history.ApplicationId, history.OccurredAtUtc, history.Id });
            entity.HasOne(history => history.Application).WithMany(application => application.StateHistory).HasForeignKey(history => history.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VerificationInformationRequest>(entity =>
        {
            entity.ToTable("verification_information_requests", "verification");
            entity.HasKey(request => request.Id);
            entity.Property(request => request.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(request => new { request.ApplicationId, request.Status, request.RequestedAtUtc });
            entity.HasOne(request => request.Application).WithMany().HasForeignKey(request => request.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TradingEligibilityEvaluation>(entity =>
        {
            entity.ToTable("trading_eligibility_evaluations", "verification");
            entity.HasKey(evaluation => evaluation.Id);
            entity.Property(evaluation => evaluation.Capability).HasMaxLength(64).IsRequired();
            entity.HasIndex(evaluation => new { evaluation.OrganizationId, evaluation.Capability, evaluation.EvaluatedAtUtc });
            entity.HasOne<Organization>().WithMany().HasForeignKey(evaluation => evaluation.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
