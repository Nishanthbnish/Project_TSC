using System.ComponentModel.DataAnnotations;

namespace AgriTrade.Api.Catalog.Contracts;

public sealed class CreateCategoryRequest
{
    [Required, MaxLength(32)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
    [Range(0, 100000)] public int DisplayOrder { get; set; }
}

public sealed class UpdateCategoryRequest
{
    [Required, MaxLength(32)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    [MaxLength(2000)] public string? Description { get; set; }
    [Range(0, 100000)] public int DisplayOrder { get; set; }
    [Required] public bool IsActive { get; set; }
}

public sealed class CategoryResponse
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public Guid? ParentCategoryId { get; init; }
    public string? Description { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset UpdatedAtUtc { get; init; }
}

public sealed class CreateProductRequest
{
    [Required, MaxLength(64)] public string Reference { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string CanonicalName { get; set; } = string.Empty;
    [MaxLength(255)] public string? ScientificName { get; set; }
    [Required] public Guid CategoryId { get; set; }
    [MaxLength(4000)] public string? Description { get; set; }
    [Required, MaxLength(32)] public string ProductType { get; set; } = "Commodity";
    public IReadOnlyCollection<string> Aliases { get; set; } = Array.Empty<string>();
}

public sealed class UpdateProductRequest
{
    [Required, MaxLength(255)] public string CanonicalName { get; set; } = string.Empty;
    [MaxLength(255)] public string? ScientificName { get; set; }
    [Required] public Guid CategoryId { get; set; }
    [MaxLength(4000)] public string? Description { get; set; }
    [Required, MaxLength(32)] public string ProductType { get; set; } = "Commodity";
}

public sealed class CreateVariantRequest
{
    [Required, MaxLength(64)] public string Reference { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string Name { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Description { get; set; }
}

public sealed class VariantResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class ProductResponse
{
    public Guid Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public string CanonicalName { get; init; } = string.Empty;
    public string? ScientificName { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string LifecycleStatus { get; init; } = string.Empty;
    public string ProductType { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public IReadOnlyCollection<string> Aliases { get; init; } = Array.Empty<string>();
    public IReadOnlyCollection<VariantResponse> Variants { get; init; } = Array.Empty<VariantResponse>();
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset UpdatedAtUtc { get; init; }
}

public sealed class ProductSearchResponse
{
    public IReadOnlyCollection<ProductResponse> Items { get; init; } = Array.Empty<ProductResponse>();
    public string? NextCursor { get; init; }
}

public sealed class ReviewProductRequest
{
    [Required, MaxLength(32)] public string Action { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Reason { get; set; }
}

public sealed class AttributeDefinitionRequest
{
    public Guid? CategoryId { get; set; }
    [Required, MaxLength(64)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string DisplayName { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string DataType { get; set; } = string.Empty;
    public Guid? UnitOfMeasureId { get; set; }
    public bool IsMandatory { get; set; }
    public bool IsFilterable { get; set; }
    public bool IsSearchable { get; set; }
    public decimal? MinimumValue { get; set; }
    public decimal? MaximumValue { get; set; }
    [Range(0, 100000)] public int DisplayOrder { get; set; }
}

public sealed class AttributeDefinitionResponse
{
    public Guid Id { get; init; }
    public Guid? CategoryId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string DataType { get; init; } = string.Empty;
    public Guid? UnitOfMeasureId { get; init; }
    public bool IsMandatory { get; init; }
    public bool IsFilterable { get; init; }
    public bool IsSearchable { get; init; }
    public decimal? MinimumValue { get; init; }
    public decimal? MaximumValue { get; init; }
}
