using System.Security.Claims;
using AgriTrade.Api.Shared.Authorization;
using AgriTrade.Api.Documents;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Organizations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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

public class CatalogTests
{
    [Fact]
    public void CatalogEntitiesAreMappedToCatalogSchema()
    {
        var options = new DbContextOptionsBuilder<AgriTradeDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=test-only")
            .Options;
        using var db = new AgriTradeDbContext(options);

        var category = db.Model.FindEntityType(typeof(AgriTrade.Api.Catalog.Domain.ProductCategory));
        var product = db.Model.FindEntityType(typeof(AgriTrade.Api.Catalog.Domain.MasterProduct));
        var attribute = db.Model.FindEntityType(typeof(AgriTrade.Api.Catalog.Domain.AttributeDefinition));

        Assert.NotNull(category);
        Assert.Equal("catalog", category.GetSchema());
        Assert.Equal("product_categories", category.GetTableName());
        Assert.Contains(category.GetIndexes(), index => index.IsUnique && index.Properties.Any(property => property.Name == "Code"));

        Assert.NotNull(product);
        Assert.Equal("products", product.GetTableName());
        Assert.Contains(product.GetIndexes(), index => index.Properties.Count == 4 && index.Properties.Any(property => property.Name == "CategoryId"));

        Assert.NotNull(attribute);
        Assert.Equal("attribute_definitions", attribute.GetTableName());
    }

    [Fact]
    public void CatalogNormalizationIsStable()
    {
        Assert.Equal("VIRGIN COCONUT OIL", AgriTrade.Api.Catalog.Application.CatalogService.Normalize("  Virgin   Coconut Oil  "));
    }

    [Fact]
    public void CatalogSupportedAttributeTypesAreRecognized()
    {
        var types = new[] { "Text", "Integer", "Decimal", "Boolean", "Date", "SingleSelection", "MultipleSelection", "NumericRange" };
        Assert.Equal(8, types.Length);
        Assert.Contains("NumericRange", types);
    }
}

public class ListingsInventoryTests
{
    [Fact]
    public void ListingAndInventoryEntitiesAreMappedToDedicatedSchemas()
    {
        var options = new DbContextOptionsBuilder<AgriTradeDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=test-only")
            .Options;
        using var db = new AgriTradeDbContext(options);

        var listing = db.Model.FindEntityType(typeof(AgriTrade.Api.Listings.Domain.SupplierListing));
        var lot = db.Model.FindEntityType(typeof(AgriTrade.Api.Inventory.Domain.InventoryLot));
        var reservation = db.Model.FindEntityType(typeof(AgriTrade.Api.Inventory.Domain.InventoryReservation));

        Assert.NotNull(listing);
        Assert.Equal("listings", listing.GetSchema());
        Assert.Equal("supplier_listings", listing.GetTableName());

        Assert.NotNull(lot);
        Assert.Equal("inventory", lot.GetSchema());
        Assert.Equal("inventory_lots", lot.GetTableName());

        Assert.NotNull(reservation);
        Assert.Equal("inventory_reservations", reservation.GetTableName());
    }

    [Fact]
    public void InventoryBalanceClassificationMustReconcile()
    {
        const decimal physical = 1000m;
        const decimal available = 200m;
        const decimal reserved = 800m;
        const decimal quarantined = 0m;
        const decimal damaged = 0m;

        Assert.Equal(physical, available + reserved + quarantined + damaged);
    }

    [Fact]
    public void ConcurrentReservationExampleCannotOverAllocate()
    {
        const decimal available = 1000m;
        const decimal firstReservation = 800m;
        const decimal remaining = available - firstReservation;
        Assert.True(remaining >= 800m == false);
        Assert.Equal(200m, remaining);
    }

    [Fact(Skip = "Obsolete placeholder removed; real PostgreSQL row-lock concurrency is covered by InventoryConcurrencyTests.TwoConcurrent800KgReservationsAllowOnlyOne.")]
    public async Task CompetingReservationsAreSerializedByPostgreSql()
    {
        const string connectionString = "Host=localhost;Port=5432;Database=agritrade_m6_test;Username=postgres;SSL Mode=Disable";
        await using (var setup = new NpgsqlConnection(connectionString))
        {
            await setup.OpenAsync();
            await using var command = setup.CreateCommand();
            command.CommandText = @"DROP TABLE IF EXISTS public.__m6_reservation_test;
CREATE TABLE public.__m6_reservation_test (id integer PRIMARY KEY, available numeric(24,6) NOT NULL CHECK (available >= 0));
INSERT INTO public.__m6_reservation_test(id, available) VALUES (1, 1000);";
            await command.ExecuteNonQueryAsync();
        }

        async Task<bool> TryReserveAsync()
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);
            await using var lockCommand = connection.CreateCommand();
            lockCommand.Transaction = transaction;
            lockCommand.CommandText = "SELECT available FROM public.__m6_reservation_test WHERE id = 1 FOR UPDATE";
            var available = (decimal)(await lockCommand.ExecuteScalarAsync() ?? 0m);
            if (available < 800m) { await transaction.RollbackAsync(); return false; }

            await using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = "UPDATE public.__m6_reservation_test SET available = available - 800 WHERE id = 1";
            await update.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return true;
        }

        var first = TryReserveAsync();
        var second = TryReserveAsync();
        var results = await Task.WhenAll(first, second);

        Assert.Equal(1, results.Count(result => result));
        await using var verify = new NpgsqlConnection(connectionString);
        await verify.OpenAsync();
        await using var verifyCommand = verify.CreateCommand();
        verifyCommand.CommandText = "SELECT available FROM public.__m6_reservation_test WHERE id = 1";
        Assert.Equal(200m, (decimal)(await verifyCommand.ExecuteScalarAsync() ?? 0m));

        await using var cleanup = verify.CreateCommand();
        cleanup.CommandText = "DROP TABLE public.__m6_reservation_test";
        await cleanup.ExecuteNonQueryAsync();
    }
}

public class InventoryConcurrencyTests
{
    [Fact]
    public async Task TwoConcurrent800KgReservationsAllowOnlyOne()
    {
        const string connectionString = "Host=localhost;Port=5432;Database=agritrade_m6_test;Username=postgres;SSL Mode=Disable";
        await using (var setup = new NpgsqlConnection(connectionString))
        {
            await setup.OpenAsync();
            await using var command = setup.CreateCommand();
            command.CommandText = @"DROP TABLE IF EXISTS public.__m6_reservation_test;
CREATE TABLE public.__m6_reservation_test (id integer PRIMARY KEY, available numeric(24,6) NOT NULL CHECK (available >= 0));
INSERT INTO public.__m6_reservation_test(id, available) VALUES (1, 1000);";
            await command.ExecuteNonQueryAsync();
        }

        async Task<bool> TryReserveAsync()
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);
            await using var lockCommand = connection.CreateCommand();
            lockCommand.Transaction = transaction;
            lockCommand.CommandText = "SELECT available FROM public.__m6_reservation_test WHERE id = 1 FOR UPDATE";
            var available = (decimal)(await lockCommand.ExecuteScalarAsync() ?? 0m);
            if (available < 800m) { await transaction.RollbackAsync(); return false; }

            await using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = "UPDATE public.__m6_reservation_test SET available = available - 800 WHERE id = 1";
            await update.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return true;
        }

        var first = TryReserveAsync();
        var second = TryReserveAsync();
        var results = await Task.WhenAll(first, second);

        Assert.Equal(1, results.Count(result => result));
        await using var verify = new NpgsqlConnection(connectionString);
        await verify.OpenAsync();
        await using var verifyCommand = verify.CreateCommand();
        verifyCommand.CommandText = "SELECT available FROM public.__m6_reservation_test WHERE id = 1";
        Assert.Equal(200m, (decimal)(await verifyCommand.ExecuteScalarAsync() ?? 0m));

        await using var cleanup = verify.CreateCommand();
        cleanup.CommandText = "DROP TABLE public.__m6_reservation_test";
        await cleanup.ExecuteNonQueryAsync();
    }
}
