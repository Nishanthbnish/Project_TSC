using AgriTrade.Api.Audit;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Domain;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Domain;
using AgriTrade.Api.Marketplace.Domain;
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
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<MasterProduct> MasterProducts => Set<MasterProduct>();
    public DbSet<ProductAlias> ProductAliases => Set<ProductAlias>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<AttributeDefinition> AttributeDefinitions => Set<AttributeDefinition>();
    public DbSet<AttributeOption> AttributeOptions => Set<AttributeOption>();
    public DbSet<ProductAttributeValue> ProductAttributeValues => Set<ProductAttributeValue>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<UnitConversion> UnitConversions => Set<UnitConversion>();
    public DbSet<ProductClassification> ProductClassifications => Set<ProductClassification>();
    public DbSet<ProductPackagingOption> ProductPackagingOptions => Set<ProductPackagingOption>();
    public DbSet<ProductMedia> ProductMedia => Set<ProductMedia>();
    public DbSet<ProductStatusHistory> ProductStatusHistory => Set<ProductStatusHistory>();
    public DbSet<SupplierListing> SupplierListings => Set<SupplierListing>();
    public DbSet<ListingSpecification> ListingSpecifications => Set<ListingSpecification>();
    public DbSet<ListingPriceTier> ListingPriceTiers => Set<ListingPriceTier>();
    public DbSet<ListingMarket> ListingMarkets => Set<ListingMarket>();
    public DbSet<ListingStatusHistory> ListingStatusHistory => Set<ListingStatusHistory>();
    public DbSet<ListingLotAllocation> ListingLotAllocations => Set<ListingLotAllocation>();
    public DbSet<CurrencyReference> Currencies => Set<CurrencyReference>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<InventoryLot> InventoryLots => Set<InventoryLot>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<InventoryReservation> InventoryReservations => Set<InventoryReservation>();
    public DbSet<InventoryQualityReview> InventoryQualityReviews => Set<InventoryQualityReview>();

    public DbSet<SavedListing> SavedListings => Set<SavedListing>();
    public DbSet<SavedSupplier> SavedSuppliers => Set<SavedSupplier>();
    public DbSet<Shortlist> Shortlists => Set<Shortlist>();
    public DbSet<ShortlistItem> ShortlistItems => Set<ShortlistItem>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();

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

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("product_categories", "catalog");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Code).HasMaxLength(32).IsRequired();
            entity.Property(category => category.Name).HasMaxLength(255).IsRequired();
            entity.Property(category => category.RowVersion).IsConcurrencyToken();
            entity.HasIndex(category => category.Code).IsUnique();
            entity.HasIndex(category => new { category.ParentCategoryId, category.IsActive, category.DisplayOrder });
            entity.HasOne(category => category.ParentCategory).WithMany().HasForeignKey(category => category.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MasterProduct>(entity =>
        {
            entity.ToTable("products", "catalog");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Reference).HasMaxLength(32).IsRequired();
            entity.Property(product => product.CanonicalName).HasMaxLength(255).IsRequired();
            entity.Property(product => product.NormalizedName).HasMaxLength(255).IsRequired();
            entity.Property(product => product.LifecycleStatus).HasMaxLength(32).IsRequired();
            entity.Property(product => product.ProductType).HasMaxLength(32).IsRequired();
            entity.Property(product => product.RowVersion).IsConcurrencyToken();
            entity.HasIndex(product => product.Reference).IsUnique();
            entity.HasIndex(product => product.NormalizedName).IsUnique();
            entity.HasIndex(product => new { product.CategoryId, product.LifecycleStatus, product.CreatedAtUtc, product.Id });
            entity.HasOne(product => product.Category).WithMany().HasForeignKey(product => product.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductAlias>(entity =>
        {
            entity.ToTable("product_aliases", "catalog");
            entity.HasKey(alias => alias.Id);
            entity.Property(alias => alias.Alias).HasMaxLength(255).IsRequired();
            entity.Property(alias => alias.NormalizedAlias).HasMaxLength(255).IsRequired();
            entity.HasIndex(alias => new { alias.ProductId, alias.NormalizedAlias }).IsUnique();
            entity.HasIndex(alias => alias.NormalizedAlias);
            entity.HasOne(alias => alias.Product).WithMany().HasForeignKey(alias => alias.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.ToTable("product_variants", "catalog");
            entity.HasKey(variant => variant.Id);
            entity.Property(variant => variant.Reference).HasMaxLength(64).IsRequired();
            entity.Property(variant => variant.Name).HasMaxLength(255).IsRequired();
            entity.Property(variant => variant.Status).HasMaxLength(32).IsRequired();
            entity.Property(variant => variant.RowVersion).IsConcurrencyToken();
            entity.HasIndex(variant => variant.Reference).IsUnique();
            entity.HasIndex(variant => new { variant.ProductId, variant.Status, variant.Id });
            entity.HasOne(variant => variant.Product).WithMany().HasForeignKey(variant => variant.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UnitOfMeasure>(entity =>
        {
            entity.ToTable("units_of_measure", "catalog");
            entity.HasKey(unit => unit.Id);
            entity.Property(unit => unit.Code).HasMaxLength(32).IsRequired();
            entity.Property(unit => unit.Name).HasMaxLength(255).IsRequired();
            entity.Property(unit => unit.Dimension).HasMaxLength(32).IsRequired();
            entity.HasIndex(unit => unit.Code).IsUnique();
        });

        modelBuilder.Entity<UnitConversion>(entity =>
        {
            entity.ToTable("unit_conversions", "catalog");
            entity.HasKey(conversion => conversion.Id);
            entity.Property(conversion => conversion.MultiplicationFactor).HasPrecision(24, 12);
            entity.HasIndex(conversion => new { conversion.FromUnitId, conversion.ToUnitId }).IsUnique();
            entity.HasOne(conversion => conversion.FromUnit).WithMany().HasForeignKey(conversion => conversion.FromUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(conversion => conversion.ToUnit).WithMany().HasForeignKey(conversion => conversion.ToUnitId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttributeDefinition>(entity =>
        {
            entity.ToTable("attribute_definitions", "catalog");
            entity.HasKey(attribute => attribute.Id);
            entity.Property(attribute => attribute.Code).HasMaxLength(64).IsRequired();
            entity.Property(attribute => attribute.DisplayName).HasMaxLength(255).IsRequired();
            entity.Property(attribute => attribute.DataType).HasMaxLength(32).IsRequired();
            entity.Property(attribute => attribute.MinimumValue).HasPrecision(24, 6);
            entity.Property(attribute => attribute.MaximumValue).HasPrecision(24, 6);
            entity.HasIndex(attribute => new { attribute.CategoryId, attribute.Code }).IsUnique();
            entity.HasOne(attribute => attribute.Category).WithMany().HasForeignKey(attribute => attribute.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(attribute => attribute.UnitOfMeasure).WithMany().HasForeignKey(attribute => attribute.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttributeOption>(entity =>
        {
            entity.ToTable("attribute_options", "catalog");
            entity.HasKey(option => option.Id);
            entity.Property(option => option.Code).HasMaxLength(64).IsRequired();
            entity.Property(option => option.DisplayName).HasMaxLength(255).IsRequired();
            entity.HasIndex(option => new { option.AttributeDefinitionId, option.Code }).IsUnique();
            entity.HasOne(option => option.AttributeDefinition).WithMany().HasForeignKey(option => option.AttributeDefinitionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductAttributeValue>(entity =>
        {
            entity.ToTable("product_attribute_values", "catalog");
            entity.HasKey(value => value.Id);
            entity.Property(value => value.DecimalValue).HasPrecision(24, 6);
            entity.Property(value => value.MinimumNumericValue).HasPrecision(24, 6);
            entity.Property(value => value.MaximumNumericValue).HasPrecision(24, 6);
            entity.HasIndex(value => new { value.ProductId, value.VariantId, value.AttributeDefinitionId });
            entity.HasOne(value => value.Product).WithMany().HasForeignKey(value => value.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(value => value.Variant).WithMany().HasForeignKey(value => value.VariantId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(value => value.AttributeDefinition).WithMany().HasForeignKey(value => value.AttributeDefinitionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(value => value.Option).WithMany().HasForeignKey(value => value.OptionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductClassification>(entity =>
        {
            entity.ToTable("product_classifications", "catalog");
            entity.HasKey(classification => classification.Id);
            entity.Property(classification => classification.SystemCode).HasMaxLength(32).IsRequired();
            entity.Property(classification => classification.ClassificationCode).HasMaxLength(64).IsRequired();
            entity.Property(classification => classification.ReviewStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(classification => new { classification.SystemCode, classification.ClassificationCode, classification.Jurisdiction, classification.EffectiveFrom });
            entity.HasOne(classification => classification.Product).WithMany().HasForeignKey(classification => classification.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductPackagingOption>(entity =>
        {
            entity.ToTable("product_packaging_options", "catalog");
            entity.HasKey(packaging => packaging.Id);
            entity.Property(packaging => packaging.PackagingType).HasMaxLength(64).IsRequired();
            entity.Property(packaging => packaging.Capacity).HasPrecision(24, 6);
            entity.Property(packaging => packaging.NetWeight).HasPrecision(24, 6);
            entity.Property(packaging => packaging.GrossWeight).HasPrecision(24, 6);
            entity.HasIndex(packaging => new { packaging.ProductId, packaging.IsActive, packaging.PackagingType });
            entity.HasOne(packaging => packaging.Product).WithMany().HasForeignKey(packaging => packaging.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(packaging => packaging.CapacityUnit).WithMany().HasForeignKey(packaging => packaging.CapacityUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(packaging => packaging.WeightUnit).WithMany().HasForeignKey(packaging => packaging.WeightUnitId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductMedia>(entity =>
        {
            entity.ToTable("product_media", "catalog");
            entity.HasKey(media => media.Id);
            entity.Property(media => media.StorageKey).HasMaxLength(255).IsRequired();
            entity.Property(media => media.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(media => media.MimeType).HasMaxLength(128).IsRequired();
            entity.Property(media => media.ModerationStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(media => new { media.ProductId, media.DisplayOrder, media.Id });
            entity.HasOne(media => media.Product).WithMany().HasForeignKey(media => media.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductStatusHistory>(entity =>
        {
            entity.ToTable("product_status_history", "catalog");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.NewStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(history => new { history.ProductId, history.OccurredAtUtc, history.Id });
            entity.HasOne(history => history.Product).WithMany().HasForeignKey(history => history.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CurrencyReference>(entity =>
        {
            entity.ToTable("currencies", "listings");
            entity.HasKey(currency => currency.Id);
            entity.Property(currency => currency.Code).HasMaxLength(3).IsRequired();
            entity.Property(currency => currency.Name).HasMaxLength(255).IsRequired();
            entity.Property(currency => currency.NumericCode).HasMaxLength(3).IsRequired();
            entity.HasIndex(currency => currency.Code).IsUnique();
        });

        modelBuilder.Entity<SupplierListing>(entity =>
        {
            entity.ToTable("supplier_listings", "listings");
            entity.HasKey(listing => listing.Id);
            entity.Property(listing => listing.Reference).HasMaxLength(32).IsRequired();
            entity.Property(listing => listing.SupplierSku).HasMaxLength(64);
            entity.Property(listing => listing.Title).HasMaxLength(255).IsRequired();
            entity.Property(listing => listing.Status).HasMaxLength(32).IsRequired();
            entity.Property(listing => listing.MinimumOrderQuantity).HasPrecision(24, 6);
            entity.Property(listing => listing.MaximumOrderQuantity).HasPrecision(24, 6);
            entity.Property(listing => listing.SupplyCapacity).HasPrecision(24, 6);
            entity.Property(listing => listing.RowVersion).IsConcurrencyToken();
            entity.HasIndex(listing => listing.Reference).IsUnique();
            entity.HasIndex(listing => new { listing.OrganizationId, listing.SupplierSku }).IsUnique();
            entity.HasIndex(listing => new { listing.OrganizationId, listing.Status, listing.CreatedAtUtc, listing.Id });
            entity.HasIndex(listing => new { listing.ProductVariantId, listing.Status, listing.PublishedAtUtc, listing.Id });
            entity.HasOne(listing => listing.Organization).WithMany().HasForeignKey(listing => listing.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(listing => listing.ProductVariant).WithMany().HasForeignKey(listing => listing.ProductVariantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(listing => listing.UnitOfMeasure).WithMany().HasForeignKey(listing => listing.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ListingSpecification>(entity =>
        {
            entity.ToTable("listing_specifications", "listings");
            entity.HasKey(specification => specification.Id);
            entity.Property(specification => specification.DecimalValue).HasPrecision(24, 6);
            entity.Property(specification => specification.MinimumNumericValue).HasPrecision(24, 6);
            entity.Property(specification => specification.MaximumNumericValue).HasPrecision(24, 6);
            entity.HasIndex(specification => new { specification.ListingId, specification.AttributeDefinitionId }).IsUnique();
            entity.HasOne(specification => specification.Listing).WithMany().HasForeignKey(specification => specification.ListingId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(specification => specification.AttributeDefinition).WithMany().HasForeignKey(specification => specification.AttributeDefinitionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(specification => specification.Option).WithMany().HasForeignKey(specification => specification.OptionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ListingPriceTier>(entity =>
        {
            entity.ToTable("listing_price_tiers", "listings");
            entity.HasKey(tier => tier.Id);
            entity.Property(tier => tier.PricingModel).HasMaxLength(32).IsRequired();
            entity.Property(tier => tier.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(tier => tier.UnitPrice).HasPrecision(24, 6);
            entity.Property(tier => tier.MinimumQuantity).HasPrecision(24, 6);
            entity.Property(tier => tier.MaximumQuantity).HasPrecision(24, 6);
            entity.HasIndex(tier => new { tier.ListingId, tier.EffectiveFrom, tier.EffectiveTo, tier.CurrencyCode });
            entity.HasOne(tier => tier.Listing).WithMany().HasForeignKey(tier => tier.ListingId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListingMarket>(entity =>
        {
            entity.ToTable("listing_markets", "listings");
            entity.HasKey(market => market.Id);
            entity.Property(market => market.MarketCode).HasMaxLength(16).IsRequired();
            entity.Property(market => market.SupportedCurrencyCode).HasMaxLength(3).IsRequired();
            entity.HasIndex(market => new { market.ListingId, market.MarketCode }).IsUnique();
            entity.HasOne(market => market.Listing).WithMany().HasForeignKey(market => market.ListingId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListingStatusHistory>(entity =>
        {
            entity.ToTable("listing_status_history", "listings");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.NewStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(history => new { history.ListingId, history.OccurredAtUtc, history.Id });
            entity.HasOne(history => history.Listing).WithMany().HasForeignKey(history => history.ListingId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListingLotAllocation>(entity =>
        {
            entity.ToTable("listing_lot_allocations", "listings");
            entity.HasKey(allocation => allocation.Id);
            entity.Property(allocation => allocation.AllocatedQuantity).HasPrecision(24, 6);
            entity.HasIndex(allocation => new { allocation.ListingId, allocation.InventoryLotId }).IsUnique();
            entity.HasOne(allocation => allocation.Listing).WithMany().HasForeignKey(allocation => allocation.ListingId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(allocation => allocation.InventoryLot).WithMany().HasForeignKey(allocation => allocation.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("warehouses", "inventory");
            entity.HasKey(warehouse => warehouse.Id);
            entity.Property(warehouse => warehouse.Reference).HasMaxLength(32).IsRequired();
            entity.Property(warehouse => warehouse.Name).HasMaxLength(255).IsRequired();
            entity.Property(warehouse => warehouse.WarehouseType).HasMaxLength(32).IsRequired();
            entity.Property(warehouse => warehouse.Country).HasMaxLength(2).IsRequired();
            entity.Property(warehouse => warehouse.RowVersion).IsConcurrencyToken();
            entity.HasIndex(warehouse => warehouse.Reference).IsUnique();
            entity.HasIndex(warehouse => new { warehouse.OrganizationId, warehouse.OperationalStatus, warehouse.Name });
            entity.HasOne(warehouse => warehouse.Organization).WithMany().HasForeignKey(warehouse => warehouse.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryLot>(entity =>
        {
            entity.ToTable("inventory_lots", "inventory");
            entity.HasKey(lot => lot.Id);
            entity.Property(lot => lot.Reference).HasMaxLength(32).IsRequired();
            entity.Property(lot => lot.SupplierBatchNumber).HasMaxLength(64);
            entity.Property(lot => lot.QualityStatus).HasMaxLength(32).IsRequired();
            entity.Property(lot => lot.InventoryStatus).HasMaxLength(32).IsRequired();
            entity.Property(lot => lot.PhysicalQuantity).HasPrecision(24, 6);
            entity.Property(lot => lot.ReservedQuantity).HasPrecision(24, 6);
            entity.Property(lot => lot.QuarantinedQuantity).HasPrecision(24, 6);
            entity.Property(lot => lot.DamagedQuantity).HasPrecision(24, 6);
            entity.Property(lot => lot.AvailableQuantity).HasPrecision(24, 6);
            entity.Property(lot => lot.RowVersion).IsConcurrencyToken();
            entity.HasIndex(lot => lot.Reference).IsUnique();
            entity.HasIndex(lot => new { lot.OrganizationId, lot.SupplierBatchNumber });
            entity.HasIndex(lot => new { lot.OrganizationId, lot.WarehouseId, lot.ProductVariantId, lot.InventoryStatus });
            entity.HasIndex(lot => new { lot.ExpiryDate, lot.InventoryStatus });
            entity.HasOne(lot => lot.Organization).WithMany().HasForeignKey(lot => lot.OrganizationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(lot => lot.ProductVariant).WithMany().HasForeignKey(lot => lot.ProductVariantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(lot => lot.Warehouse).WithMany().HasForeignKey(lot => lot.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(lot => lot.StockUnit).WithMany().HasForeignKey(lot => lot.StockUnitId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryMovement>(entity =>
        {
            entity.ToTable("inventory_movements", "inventory");
            entity.HasKey(movement => movement.Id);
            entity.Property(movement => movement.MovementType).HasMaxLength(32).IsRequired();
            entity.Property(movement => movement.Quantity).HasPrecision(24, 6);
            entity.Property(movement => movement.IdempotencyKey).HasMaxLength(128);
            entity.HasIndex(movement => new { movement.InventoryLotId, movement.OccurredAtUtc, movement.Id });
            entity.HasIndex(movement => new { movement.OrganizationId, movement.IdempotencyKey }).IsUnique();
            entity.HasOne(movement => movement.InventoryLot).WithMany().HasForeignKey(movement => movement.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(movement => movement.UnitOfMeasure).WithMany().HasForeignKey(movement => movement.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryReservation>(entity =>
        {
            entity.ToTable("inventory_reservations", "inventory");
            entity.HasKey(reservation => reservation.Id);
            entity.Property(reservation => reservation.ReservedQuantity).HasPrecision(24, 6);
            entity.Property(reservation => reservation.Status).HasMaxLength(32).IsRequired();
            entity.Property(reservation => reservation.IdempotencyKey).HasMaxLength(128);
            entity.HasIndex(reservation => new { reservation.OrganizationId, reservation.InventoryLotId, reservation.Status, reservation.ExpiresAtUtc });
            entity.HasIndex(reservation => new { reservation.OrganizationId, reservation.IdempotencyKey }).IsUnique();
            entity.HasOne(reservation => reservation.InventoryLot).WithMany().HasForeignKey(reservation => reservation.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
        });

        ConfigureMarketplace(modelBuilder);

        modelBuilder.Entity<InventoryQualityReview>(entity =>
        {
            entity.ToTable("quality_reviews", "inventory");
            entity.HasKey(review => review.Id);
            entity.Property(review => review.ReviewType).HasMaxLength(32).IsRequired();
            entity.Property(review => review.PreviousStatus).HasMaxLength(32).IsRequired();
            entity.Property(review => review.NewStatus).HasMaxLength(32).IsRequired();
            entity.Property(review => review.Reason).HasMaxLength(2000).IsRequired();
            entity.Property(review => review.EvidenceReference).HasMaxLength(256);
            entity.HasIndex(review => new { review.InventoryLotId, review.ReviewedAtUtc, review.Id });
            entity.HasOne(review => review.InventoryLot).WithMany().HasForeignKey(review => review.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(review => review.ReviewerUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureMarketplace(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.Entity<SupplierListing>().HasIndex(item => item.Title, "IX_supplier_listings_title_trgm").HasMethod("gin").HasOperators("gin_trgm_ops");
        modelBuilder.Entity<MasterProduct>().HasIndex(item => item.CanonicalName, "IX_master_products_canonical_name_trgm").HasMethod("gin").HasOperators("gin_trgm_ops");
        modelBuilder.Entity<ProductAlias>().HasIndex(item => item.Alias, "IX_product_aliases_alias_trgm").HasMethod("gin").HasOperators("gin_trgm_ops");
        modelBuilder.Entity<Organization>().HasIndex(item => item.TradingName, "IX_organizations_trading_name_trgm").HasMethod("gin").HasOperators("gin_trgm_ops");
        modelBuilder.Entity<SupplierListing>().HasIndex(item => new { item.Status, item.PublishedAtUtc, item.Id });

        modelBuilder.Entity<SavedListing>(entity =>
        {
            entity.ToTable("saved_listings", "marketplace");
            entity.HasIndex(item => new { item.UserId, item.ListingId }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<SupplierListing>().WithMany().HasForeignKey(item => item.ListingId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<SavedSupplier>(entity =>
        {
            entity.ToTable("saved_suppliers", "marketplace");
            entity.HasIndex(item => new { item.UserId, item.OrganizationId }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Organization>().WithMany().HasForeignKey(item => item.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Shortlist>(entity =>
        {
            entity.ToTable("shortlists", "marketplace");
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(item => new { item.UserId, item.Name }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(item => item.Items).WithOne().HasForeignKey(item => item.ShortlistId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ShortlistItem>(entity =>
        {
            entity.ToTable("shortlist_items", "marketplace");
            entity.HasIndex(item => new { item.ShortlistId, item.ListingId }).IsUnique();
            entity.HasOne<SupplierListing>().WithMany().HasForeignKey(item => item.ListingId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<SavedSearch>(entity =>
        {
            entity.ToTable("saved_searches", "marketplace");
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.CriteriaJson).HasColumnType("jsonb").IsRequired();
            entity.HasIndex(item => new { item.UserId, item.Name }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
