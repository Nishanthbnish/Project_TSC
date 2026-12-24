namespace AgriTrade.Api.Catalog.Domain;

public sealed class UnitConversion
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid FromUnitId { get; set; }
    public Guid ToUnitId { get; set; }
    public decimal MultiplicationFactor { get; set; }
    public bool IsActive { get; set; } = true;

    public UnitOfMeasure FromUnit { get; set; } = null!;
    public UnitOfMeasure ToUnit { get; set; } = null!;
}
