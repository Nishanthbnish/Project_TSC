using System.Globalization;
using System.Text;
using AgriTrade.Api.Audit;
using AgriTrade.Api.Catalog.Contracts;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgriTrade.Api.Catalog.Application;

public sealed class CatalogService(AgriTradeDbContext db)
{
    public static string Normalize(string value)
    {
        var normalized = value.Trim().ToUpperInvariant();
        return string.Join(' ', normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.ProductCategories.AnyAsync(category => category.Code == code, cancellationToken))
            throw new CatalogConflictException("A category with this code already exists.");

        if (request.ParentCategoryId.HasValue)
        {
            var parent = await db.ProductCategories.AsNoTracking().FirstOrDefaultAsync(category => category.Id == request.ParentCategoryId.Value, cancellationToken);
            if (parent is null) throw new CatalogValidationException("The parent category does not exist.");
        }

        var category = new ProductCategory
        {
            Code = code,
            Name = request.Name.Trim(),
            ParentCategoryId = request.ParentCategoryId,
            Description = request.Description?.Trim(),
            DisplayOrder = request.DisplayOrder
        };

        db.ProductCategories.Add(category);
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            EventType = "CatalogCategoryCreated",
            EntityType = "ProductCategory",
            EntityId = category.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        return MapCategory(category);
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(Guid categoryId, UpdateCategoryRequest request, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var category = await db.ProductCategories.FirstOrDefaultAsync(item => item.Id == categoryId, cancellationToken);
        if (category is null) throw new CatalogNotFoundException("Category not found.");

        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.ProductCategories.AnyAsync(item => item.Id != categoryId && item.Code == code, cancellationToken))
            throw new CatalogConflictException("A category with this code already exists.");

        if (request.ParentCategoryId == categoryId)
            throw new CatalogValidationException("A category cannot be its own parent.");

        if (request.ParentCategoryId.HasValue)
        {
            var descendant = await IsDescendantAsync(categoryId, request.ParentCategoryId.Value, cancellationToken);
            if (descendant) throw new CatalogValidationException("A circular category hierarchy is not allowed.");
        }

        if (!request.IsActive)
        {
            var activeProduct = await db.MasterProducts.AnyAsync(product => product.CategoryId == categoryId && product.LifecycleStatus == "Active", cancellationToken);
            if (activeProduct) throw new CatalogConflictException("Active products prevent category deactivation.");
        }

        category.Code = code;
        category.Name = request.Name.Trim();
        category.ParentCategoryId = request.ParentCategoryId;
        category.Description = request.Description?.Trim();
        category.DisplayOrder = request.DisplayOrder;
        category.IsActive = request.IsActive;
        category.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            EventType = "CatalogCategoryUpdated",
            EntityType = "ProductCategory",
            EntityId = category.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        return MapCategory(category);
    }

    private async Task<bool> IsDescendantAsync(Guid categoryId, Guid candidateParentId, CancellationToken cancellationToken)
    {
        var currentId = candidateParentId;
        while (true)
        {
            var current = await db.ProductCategories.AsNoTracking().FirstOrDefaultAsync(category => category.Id == currentId, cancellationToken);
            if (current is null) throw new CatalogValidationException("The parent category does not exist.");
            if (current.Id == categoryId) return true;
            if (!current.ParentCategoryId.HasValue) return false;
            currentId = current.ParentCategoryId.Value;
        }
    }

    public async Task<IReadOnlyCollection<CategoryResponse>> GetCategoriesAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var query = db.ProductCategories.AsNoTracking().AsQueryable();
        if (activeOnly) query = query.Where(category => category.IsActive);
        return await query.OrderBy(category => category.DisplayOrder).ThenBy(category => category.Code)
            .Select(category => new CategoryResponse
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                ParentCategoryId = category.ParentCategoryId,
                Description = category.Description,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                CreatedAtUtc = category.CreatedAtUtc,
                UpdatedAtUtc = category.UpdatedAtUtc
            }).ToArrayAsync(cancellationToken);
    }

    public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var category = await db.ProductCategories.AsNoTracking().FirstOrDefaultAsync(item => item.Id == request.CategoryId, cancellationToken);
        if (category is null) throw new CatalogValidationException("The product category does not exist.");
        if (!category.IsActive) throw new CatalogValidationException("The product category is inactive.");

        var normalizedName = Normalize(request.CanonicalName);
        var normalizedAliases = request.Aliases.Where(alias => !string.IsNullOrWhiteSpace(alias)).Select(alias => Normalize(alias)).Distinct().ToArray();
        if (await db.MasterProducts.AnyAsync(product => product.NormalizedName == normalizedName, cancellationToken))
            throw new CatalogConflictException("A master product with this canonical name already exists.");

        var sequence = await db.Database.SqlQueryRaw<long>("SELECT nextval('catalog.product_reference_seq') AS \"Value\"").SingleAsync(cancellationToken);
        var product = new MasterProduct
        {
            Reference = $"PRD-{DateTimeOffset.UtcNow:yyyy}-{sequence:000000}",
            CanonicalName = request.CanonicalName.Trim(),
            NormalizedName = normalizedName,
            ScientificName = request.ScientificName?.Trim(),
            CategoryId = request.CategoryId,
            Description = request.Description?.Trim(),
            LifecycleStatus = "Draft",
            ProductType = request.ProductType.Trim(),
            IsActive = false,
            CreatedByUserId = actorId,
            UpdatedByUserId = actorId
        };

        db.MasterProducts.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var alias in normalizedAliases)
        {
            db.ProductAliases.Add(new ProductAlias
            {
                ProductId = product.Id,
                Alias = alias,
                NormalizedAlias = alias
            });
        }
        db.ProductStatusHistory.Add(new ProductStatusHistory
        {
            ProductId = product.Id,
            PreviousStatus = null,
            NewStatus = "Draft",
            ActorUserId = actorId,
            Reason = "Master product draft created",
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            EventType = "CatalogProductCreated",
            EntityType = "MasterProduct",
            EntityId = product.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        return await MapProductAsync(product.Id, cancellationToken);
    }

    public async Task<ProductResponse> UpdateProductAsync(Guid productId, UpdateProductRequest request, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var product = await db.MasterProducts.FirstOrDefaultAsync(item => item.Id == productId, cancellationToken);
        if (product is null) throw new CatalogNotFoundException("Product not found.");
        if (product.LifecycleStatus is not ("Draft" or "UnderReview" or "Rejected" or "Inactive"))
            throw new CatalogConflictException("Only draft, review, rejected or inactive products can be edited.");

        var category = await db.ProductCategories.AsNoTracking().FirstOrDefaultAsync(item => item.Id == request.CategoryId, cancellationToken);
        if (category is null || !category.IsActive) throw new CatalogValidationException("A valid active category is required.");

        var normalizedName = Normalize(request.CanonicalName);
        if (await db.MasterProducts.AnyAsync(item => item.Id != productId && item.NormalizedName == normalizedName, cancellationToken))
            throw new CatalogConflictException("A master product with this canonical name already exists.");

        product.CanonicalName = request.CanonicalName.Trim();
        product.NormalizedName = normalizedName;
        product.ScientificName = request.ScientificName?.Trim();
        product.CategoryId = request.CategoryId;
        product.Description = request.Description?.Trim();
        product.ProductType = request.ProductType.Trim();
        product.UpdatedByUserId = actorId;
        product.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            EventType = "CatalogProductUpdated",
            EntityType = "MasterProduct",
            EntityId = product.Id.ToString(),
            Result = "Succeeded",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        return await MapProductAsync(product.Id, cancellationToken);
    }

    public async Task<ProductResponse> ReviewProductAsync(Guid productId, string action, string? reason, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var product = await db.MasterProducts.FirstOrDefaultAsync(item => item.Id == productId, cancellationToken);
        if (product is null) throw new CatalogNotFoundException("Product not found.");

        var normalizedAction = action.Trim();
        string? targetStatus = normalizedAction switch
        {
            "SubmitForReview" when product.LifecycleStatus == "Draft" => "UnderReview",
            "Reject" when product.LifecycleStatus == "UnderReview" => "Rejected",
            "Activate" when product.LifecycleStatus is ("Draft" or "UnderReview" or "Rejected" or "Inactive") => "Active",
            "Deactivate" when product.LifecycleStatus == "Active" => "Inactive",
            "Archive" when product.LifecycleStatus is ("Inactive" or "Rejected") => "Archived",
            _ => null
        };
        if (targetStatus is null) throw new CatalogConflictException("The product lifecycle transition is not permitted.");

        var previous = product.LifecycleStatus;
        product.LifecycleStatus = targetStatus;
        product.IsActive = targetStatus == "Active";
        product.UpdatedByUserId = actorId;
        product.UpdatedAtUtc = DateTimeOffset.UtcNow;

        db.ProductStatusHistory.Add(new ProductStatusHistory
        {
            ProductId = product.Id,
            PreviousStatus = previous,
            NewStatus = targetStatus,
            ActorUserId = actorId,
            Reason = reason,
            CorrelationId = correlationId
        });
        db.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorId,
            EventType = "CatalogProductStatusChanged",
            EntityType = "MasterProduct",
            EntityId = product.Id.ToString(),
            Result = "Succeeded",
            Details = $"{previous}->{targetStatus}",
            CorrelationId = correlationId
        });
        await db.SaveChangesAsync(cancellationToken);
        return await MapProductAsync(product.Id, cancellationToken);
    }

    public async Task<VariantResponse> CreateVariantAsync(Guid productId, CreateVariantRequest request, CancellationToken cancellationToken)
    {
        var product = await db.MasterProducts.AsNoTracking().FirstOrDefaultAsync(item => item.Id == productId, cancellationToken);
        if (product is null) throw new CatalogNotFoundException("Product not found.");
        var reference = request.Reference.Trim().ToUpperInvariant();
        if (await db.ProductVariants.AnyAsync(item => item.Reference == reference, cancellationToken))
            throw new CatalogConflictException("A variant with this reference already exists.");

        var variant = new ProductVariant
        {
            ProductId = productId,
            Reference = reference,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Status = "Draft"
        };
        db.ProductVariants.Add(variant);
        await db.SaveChangesAsync(cancellationToken);
        return new VariantResponse { Id = variant.Id, Reference = variant.Reference, Name = variant.Name, Description = variant.Description, Status = variant.Status };
    }

    public async Task<VariantResponse> SetVariantStatusAsync(Guid productId, Guid variantId, string action, Guid actorId, string correlationId, CancellationToken cancellationToken)
    {
        var variant = await db.ProductVariants.FirstOrDefaultAsync(item => item.Id == variantId && item.ProductId == productId, cancellationToken);
        if (variant is null) throw new CatalogNotFoundException("Variant not found.");
        var target = action.Trim() switch
        {
            "Activate" when variant.Status is "Draft" or "Inactive" => "Active",
            "Deactivate" when variant.Status == "Active" => "Inactive",
            _ => throw new CatalogConflictException("The variant lifecycle transition is not permitted.")
        };
        var previous = variant.Status;
        variant.Status = target;
        variant.UpdatedAtUtc = DateTimeOffset.UtcNow;
        db.AuditEvents.Add(new AuditEvent { ActorUserId = actorId, EventType = "CatalogVariantStatusChanged", EntityType = "ProductVariant", EntityId = variant.Id.ToString(), Result = "Succeeded", Details = $"{previous}->{target}", CorrelationId = correlationId });
        await db.SaveChangesAsync(cancellationToken);
        return new VariantResponse { Id = variant.Id, Reference = variant.Reference, Name = variant.Name, Description = variant.Description, Status = variant.Status };
    }

    public async Task<AttributeDefinitionResponse> CreateAttributeAsync(AttributeDefinitionRequest request, CancellationToken cancellationToken)
    {
        var allowedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Text", "Integer", "Decimal", "Boolean", "Date", "SingleSelection", "MultipleSelection", "NumericRange" };
        if (!allowedTypes.Contains(request.DataType.Trim())) throw new CatalogValidationException("Unsupported attribute data type.");
        if (request.CategoryId.HasValue && !await db.ProductCategories.AnyAsync(item => item.Id == request.CategoryId.Value, cancellationToken))
            throw new CatalogValidationException("The attribute category does not exist.");
        if (request.UnitOfMeasureId.HasValue && !await db.UnitsOfMeasure.AnyAsync(item => item.Id == request.UnitOfMeasureId.Value, cancellationToken))
            throw new CatalogValidationException("The unit of measure does not exist.");

        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.AttributeDefinitions.AnyAsync(item => item.Code == code && item.CategoryId == request.CategoryId, cancellationToken))
            throw new CatalogConflictException("An attribute definition with this code already exists in the category scope.");

        var definition = new AttributeDefinition
        {
            CategoryId = request.CategoryId,
            Code = code,
            DisplayName = request.DisplayName.Trim(),
            DataType = allowedTypes.Single(type => type.Equals(request.DataType.Trim(), StringComparison.OrdinalIgnoreCase)),
            UnitOfMeasureId = request.UnitOfMeasureId,
            IsMandatory = request.IsMandatory,
            IsFilterable = request.IsFilterable,
            IsSearchable = request.IsSearchable,
            MinimumValue = request.MinimumValue,
            MaximumValue = request.MaximumValue,
            DisplayOrder = request.DisplayOrder
        };
        if (definition.MinimumValue.HasValue && definition.MaximumValue.HasValue && definition.MinimumValue > definition.MaximumValue)
            throw new CatalogValidationException("Minimum value cannot exceed maximum value.");

        db.AttributeDefinitions.Add(definition);
        await db.SaveChangesAsync(cancellationToken);
        return MapAttribute(definition);
    }

    public async Task<ProductSearchResponse> SearchAsync(string? query, string? reference, Guid? categoryId, string? status, DateTimeOffset? createdFrom, DateTimeOffset? createdTo, int pageSize, string? cursor, CancellationToken cancellationToken)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);

        if (!string.IsNullOrWhiteSpace(reference))
        {
            var exact = await db.MasterProducts.AsNoTracking().Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Reference == reference.Trim().ToUpperInvariant(), cancellationToken);
            if (exact is null) return new ProductSearchResponse();
            return new ProductSearchResponse { Items = new[] { await MapProductAsync(exact.Id, cancellationToken) } };
        }

        var records = db.MasterProducts.AsNoTracking().Include(product => product.Category)
            .Where(product => product.IsActive && product.LifecycleStatus == "Active");
        if (categoryId.HasValue) records = records.Where(product => product.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(status) && status.Equals("Active", StringComparison.OrdinalIgnoreCase)) records = records.Where(product => product.IsActive);
        if (createdFrom.HasValue) records = records.Where(product => product.CreatedAtUtc >= createdFrom.Value);
        if (createdTo.HasValue) records = records.Where(product => product.CreatedAtUtc < createdTo.Value);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var normalized = Normalize(query);
            records = records.Where(product => product.NormalizedName.Contains(normalized) || product.Reference.Contains(query.Trim().ToUpperInvariant()) || product.Category.Code.Contains(query.Trim().ToUpperInvariant()));
        }

        if (!string.IsNullOrWhiteSpace(cursor))
        {
            var cursorValue = DecodeCursor(cursor);
            records = records.Where(product => product.CreatedAtUtc < cursorValue.CreatedAtUtc
                || (product.CreatedAtUtc == cursorValue.CreatedAtUtc && product.Id.CompareTo(cursorValue.Id) < 0));
        }

        var items = await records.OrderByDescending(product => product.CreatedAtUtc).ThenByDescending(product => product.Id)
            .Take(pageSize + 1).ToListAsync(cancellationToken);
        var hasMore = items.Count > pageSize;
        if (hasMore) items.RemoveAt(items.Count - 1);

        var responses = new List<ProductResponse>(items.Count);
        foreach (var item in items) responses.Add(await MapProductAsync(item.Id, cancellationToken));

        var next = hasMore && items.Count > 0 ? EncodeCursor(items[^1].CreatedAtUtc, items[^1].Id) : null;
        return new ProductSearchResponse { Items = responses, NextCursor = next };
    }

    public async Task<ProductResponse?> GetProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        var exists = await db.MasterProducts.AsNoTracking().AnyAsync(product => product.Id == productId, cancellationToken);
        return exists ? await MapProductAsync(productId, cancellationToken) : null;
    }

    private async Task<ProductResponse> MapProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await db.MasterProducts.AsNoTracking().Include(item => item.Category).FirstAsync(item => item.Id == productId, cancellationToken);
        var aliases = await db.ProductAliases.AsNoTracking().Where(alias => alias.ProductId == productId && alias.IsActive).Select(alias => alias.Alias).ToArrayAsync(cancellationToken);
        var variants = await db.ProductVariants.AsNoTracking().Where(variant => variant.ProductId == productId).OrderBy(variant => variant.Reference).Select(variant => new VariantResponse
        {
            Id = variant.Id,
            Reference = variant.Reference,
            Name = variant.Name,
            Description = variant.Description,
            Status = variant.Status
        }).ToArrayAsync(cancellationToken);
        return new ProductResponse
        {
            Id = product.Id,
            Reference = product.Reference,
            CanonicalName = product.CanonicalName,
            ScientificName = product.ScientificName,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            Description = product.Description,
            LifecycleStatus = product.LifecycleStatus,
            ProductType = product.ProductType,
            IsActive = product.IsActive,
            Aliases = aliases,
            Variants = variants,
            CreatedAtUtc = product.CreatedAtUtc,
            UpdatedAtUtc = product.UpdatedAtUtc
        };
    }

    private static CategoryResponse MapCategory(ProductCategory category) => new()
    {
        Id = category.Id,
        Code = category.Code,
        Name = category.Name,
        ParentCategoryId = category.ParentCategoryId,
        Description = category.Description,
        DisplayOrder = category.DisplayOrder,
        IsActive = category.IsActive,
        CreatedAtUtc = category.CreatedAtUtc,
        UpdatedAtUtc = category.UpdatedAtUtc
    };

    private static AttributeDefinitionResponse MapAttribute(AttributeDefinition definition) => new()
    {
        Id = definition.Id,
        CategoryId = definition.CategoryId,
        Code = definition.Code,
        DisplayName = definition.DisplayName,
        DataType = definition.DataType,
        UnitOfMeasureId = definition.UnitOfMeasureId,
        IsMandatory = definition.IsMandatory,
        IsFilterable = definition.IsFilterable,
        IsSearchable = definition.IsSearchable,
        MinimumValue = definition.MinimumValue,
        MaximumValue = definition.MaximumValue
    };

    private static string EncodeCursor(DateTimeOffset timestamp, Guid id)
        => Convert.ToBase64String(Encoding.UTF8.GetBytes($"{timestamp.ToUnixTimeMilliseconds()}|{id:D}"));

    private static (DateTimeOffset CreatedAtUtc, Guid Id) DecodeCursor(string cursor)
    {
        try
        {
            var value = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            var parts = value.Split('|');
            if (parts.Length != 2 || !long.TryParse(parts[0], CultureInfo.InvariantCulture, out var milliseconds) || !Guid.TryParse(parts[1], out var id))
                throw new CatalogValidationException("Invalid search cursor.");
            return (DateTimeOffset.FromUnixTimeMilliseconds(milliseconds), id);
        }
        catch (FormatException)
        {
            throw new CatalogValidationException("Invalid search cursor.");
        }
    }
}

public abstract class CatalogExceptionBase(string message) : Exception(message);
public sealed class CatalogValidationException(string message) : CatalogExceptionBase(message);
public sealed class CatalogConflictException(string message) : CatalogExceptionBase(message);
public sealed class CatalogNotFoundException(string message) : CatalogExceptionBase(message);
