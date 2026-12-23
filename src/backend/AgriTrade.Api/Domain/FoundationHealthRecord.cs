namespace AgriTrade.Api.Domain;

public sealed class FoundationHealthRecord
{
    public Guid Id { get; private set; }

    public DateTimeOffset CheckedAtUtc { get; private set; }

    public string Status { get; private set; } = string.Empty;

    private FoundationHealthRecord()
    {
    }

    public FoundationHealthRecord(string status)
    {
        Id = Guid.NewGuid();
        CheckedAtUtc = DateTimeOffset.UtcNow;
        Status = status;
    }
}
