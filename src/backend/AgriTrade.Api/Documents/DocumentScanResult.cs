namespace AgriTrade.Api.Documents;

public sealed class DocumentScanResult
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid DocumentId { get; set; }
    public Guid? DocumentVersionId { get; set; }
    public string ScannerName { get; set; } = "DevelopmentTestScanner";
    public string Result { get; set; } = "DevelopmentPassed";
    public string? Details { get; set; }
    public bool ProductionScanner { get; set; }
    public DateTimeOffset ScannedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public BusinessDocument Document { get; set; } = null!;
}
