namespace AgriTrade.Api.Inventory.Domain;

/// <summary>Internal commercial release states. They are not laboratory certification or regulatory approval.</summary>
public static class LotQualityStatus
{
    public const string PendingReview = "PendingReview";
    public const string Released = "Released";
    public const string Quarantined = "Quarantined";
    public const string Rejected = "Rejected";
    public const string Expired = "Expired";

    public static readonly string[] All = [PendingReview, Released, Quarantined, Rejected, Expired];

    public static bool CanTransition(string from, string to) => from switch
    {
        PendingReview => to is Released or Quarantined or Rejected or Expired,
        Released => to is Quarantined or Rejected or Expired,
        Quarantined => to is Released or Rejected or Expired,
        _ => false
    };
}

/// <summary>Append-only decision record. The full quality module (Milestone 12) can add review types here.</summary>
public sealed class InventoryQualityReview
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid OrganizationId { get; set; }
    public Guid InventoryLotId { get; set; }
    public string ReviewType { get; set; } = "InternalRelease";
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public Guid ReviewerUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? EvidenceReference { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTimeOffset ReviewedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public InventoryLot InventoryLot { get; set; } = null!;
}
