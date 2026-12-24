namespace AgriTrade.Api.Catalog.Domain;

public sealed class UnitOfMeasure
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Dimension { get; set; } = string.Empty;
    public int DecimalPlaces { get; set; } = 3;
    public bool IsActive { get; set; } = true;
}
