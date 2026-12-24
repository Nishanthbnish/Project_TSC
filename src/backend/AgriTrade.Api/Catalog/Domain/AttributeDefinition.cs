namespace AgriTrade.Api.Catalog.Domain;

public sealed class AttributeDefinition
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid? CategoryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public Guid? UnitOfMeasureId { get; set; }
    public bool IsMandatory { get; set; }
    public bool IsFilterable { get; set; }
    public bool IsSearchable { get; set; }
    public decimal? MinimumValue { get; set; }
    public decimal? MaximumValue { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public int Version { get; set; } = 1;
    public DateTimeOffset EffectiveFromUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EffectiveToUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public ProductCategory? Category { get; set; }
    public UnitOfMeasure? UnitOfMeasure { get; set; }
}
