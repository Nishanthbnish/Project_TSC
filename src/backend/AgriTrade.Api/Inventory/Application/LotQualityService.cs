using AgriTrade.Api.Audit;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Inventory.Contracts;
using AgriTrade.Api.Inventory.Domain;
using AgriTrade.Api.Listings.Application;
using AgriTrade.Api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Inventory.Application;

public sealed class LotQualityService(AgriTradeDbContext db)
{
    public async Task<QualityReviewResponse> DecideAsync(Guid organizationId, Guid lotId, Guid userId, QualityDecisionRequest request, string correlationId, CancellationToken cancellationToken)
    {
        if (!await OrganizationAccess.HasRoleAsync(db, organizationId, userId, OrganizationAccess.QualityReviewers, cancellationToken))
            throw new InventoryForbiddenException("The user does not have an inventory or quality role in this organization.");

        var status = LotQualityStatus.All.FirstOrDefault(item => item.Equals(request.Status.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new InventoryValidationException($"Unsupported quality status. Allowed: {string.Join(", ", LotQualityStatus.All)}.");
        var reason = request.Reason.Trim();
        if (reason.Length == 0) throw new InventoryValidationException("A reason is required.");
        var evidence = string.IsNullOrWhiteSpace(request.EvidenceReference) ? null : request.EvidenceReference.Trim();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var lot = await db.InventoryLots.FromSqlInterpolated($"SELECT * FROM inventory.inventory_lots WHERE \"Id\"={lotId} AND \"OrganizationId\"={organizationId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new InventoryForbiddenException("Inventory lot not found or not authorized for this organization.");

        var previous = lot.QualityStatus;
        if (!LotQualityStatus.CanTransition(previous, status))
            throw new InventoryConflictException($"A lot cannot move from {previous} to {status}.");
        if (status == LotQualityStatus.Released)
        {
            if (lot.ExpiryDate.HasValue && lot.ExpiryDate.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
                throw new InventoryConflictException("An expired lot cannot be released.");
            if (previous == LotQualityStatus.Quarantined && evidence is null)
                throw new InventoryValidationException("Releasing a quarantined lot requires a supporting evidence reference.");
        }

        lot.QualityStatus = status;
        lot.UpdatedAtUtc = DateTimeOffset.UtcNow;
        if (status != LotQualityStatus.Released)
            await LotAllocations.TrimAsync(db, lot, 0m, userId, $"Lot moved to {status}", correlationId, cancellationToken);

        var review = new InventoryQualityReview
        {
            OrganizationId = organizationId,
            InventoryLotId = lot.Id,
            PreviousStatus = previous,
            NewStatus = status,
            ReviewerUserId = userId,
            Reason = reason,
            EvidenceReference = evidence,
            CorrelationId = correlationId
        };
        db.InventoryQualityReviews.Add(review);
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = userId,
            OrganizationId = organizationId,
            EventType = "InventoryQualityDecision",
            EntityType = "InventoryLot",
            EntityId = lot.Id.ToString(),
            Result = "Succeeded",
            Details = $"{previous}->{status}",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Map(review);
    }

    public async Task<IReadOnlyList<QualityReviewResponse>> HistoryAsync(Guid organizationId, Guid lotId, Guid userId, CancellationToken cancellationToken)
    {
        if (!await OrganizationAccess.HasRoleAsync(db, organizationId, userId, OrganizationAccess.QualityReviewers, cancellationToken))
            throw new InventoryForbiddenException("The user does not have an inventory or quality role in this organization.");
        var reviews = await db.InventoryQualityReviews.AsNoTracking()
            .Where(item => item.OrganizationId == organizationId && item.InventoryLotId == lotId)
            .OrderByDescending(item => item.ReviewedAtUtc).ThenByDescending(item => item.Id).Take(100)
            .ToListAsync(cancellationToken);
        return reviews.Select(Map).ToList();
    }

    private static QualityReviewResponse Map(InventoryQualityReview review) => new(review.Id, review.InventoryLotId, review.PreviousStatus,
        review.NewStatus, review.ReviewerUserId, review.Reason, review.EvidenceReference, review.ReviewedAtUtc);
}
