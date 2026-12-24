namespace AgriTrade.Api.Listings.Domain;

public sealed class CurrencyReference
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NumericCode { get; set; } = string.Empty;
    public int MinorUnitDigits { get; set; }
    public bool IsActive { get; set; } = true;
}
