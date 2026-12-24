namespace AgriTrade.Api.Catalog.Domain;

public sealed class AttributeOption
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid AttributeDefinitionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public AttributeDefinition AttributeDefinition { get; set; } = null!;
}
