using System.ComponentModel.DataAnnotations;
using AgriTrade.Api.Catalog.Application;
using AgriTrade.Api.Catalog.Contracts;
using AgriTrade.Api.Catalog.Domain;
using AgriTrade.Api.Catalog.Policies;
using AgriTrade.Api.Identity;
using AgriTrade.Api.Infrastructure.Persistence;
using AgriTrade.Api.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Route("api/v1/catalog")]
public sealed class CatalogController(
    CatalogService catalog,
    AgriTradeDbContext db,
    UserManager<ApplicationUser> userManager,
    IDocumentStorage documentStorage) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> Categories([FromQuery] bool activeOnly = true, CancellationToken cancellationToken = default)
        => Ok(await catalog.GetCategoriesAsync(activeOnly, cancellationToken));

    [Authorize]
    [HttpPost("categories")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.CreateCategoryAsync(request, user.Id, HttpContext.TraceIdentifier, cancellationToken);
            return Created($"/api/v1/catalog/categories/{result.Id}", result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPut("categories/{categoryId:guid}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.UpdateCategoryAsync(categoryId, request, user.Id, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [HttpGet("products")]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] string? reference,
        [FromQuery] Guid? categoryId,
        [FromQuery] string? status,
        [FromQuery] DateTimeOffset? createdFrom,
        [FromQuery] DateTimeOffset? createdTo,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await catalog.SearchAsync(q, reference, categoryId, status, createdFrom, createdTo, pageSize, cursor, cancellationToken);
            return Ok(result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [HttpGet("products/{productId:guid}")]
    public async Task<IActionResult> GetProduct(Guid productId, CancellationToken cancellationToken)
    {
        var product = await catalog.GetProductAsync(productId, cancellationToken);
        if (product is null) return NotFound();
        if (!product.IsActive && User.Identity?.IsAuthenticated != true) return NotFound();
        return Ok(product);
    }

    [Authorize]
    [HttpPost("products")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.CreateProductAsync(request, user.Id, HttpContext.TraceIdentifier, cancellationToken);
            return Created($"/api/v1/catalog/products/{result.Id}", result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPut("products/{productId:guid}")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> UpdateProduct(Guid productId, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.UpdateProductAsync(productId, request, user.Id, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPost("products/{productId:guid}/review")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> ReviewProduct(Guid productId, [FromBody] ReviewProductRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.ReviewProductAsync(productId, request.Action, request.Reason, user.Id, HttpContext.TraceIdentifier, cancellationToken);
            return Ok(result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPost("products/{productId:guid}/variants")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateVariant(Guid productId, [FromBody] CreateVariantRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.CreateVariantAsync(productId, request, cancellationToken);
            return Created($"/api/v1/catalog/products/{productId}/variants/{result.Id}", result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPost("products/{productId:guid}/variants/{variantId:guid}/status")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> SetVariantStatus(Guid productId, Guid variantId, [FromBody] ReviewProductRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            return Ok(await catalog.SetVariantStatusAsync(productId, variantId, request.Action, user.Id, HttpContext.TraceIdentifier, cancellationToken));
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [Authorize]
    [HttpPost("attributes")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("identity-sensitive")]
    public async Task<IActionResult> CreateAttribute([FromBody] AttributeDefinitionRequest request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });
        try
        {
            var result = await catalog.CreateAttributeAsync(request, cancellationToken);
            return Created($"/api/v1/catalog/attributes/{result.Id}", result);
        }
        catch (CatalogExceptionBase exception) { return CatalogProblem(exception); }
    }

    [HttpGet("attributes")]
    public async Task<IActionResult> Attributes([FromQuery] Guid? categoryId, CancellationToken cancellationToken)
    {
        var query = db.AttributeDefinitions.AsNoTracking().Where(attribute => attribute.IsActive);
        if (categoryId.HasValue) query = query.Where(attribute => attribute.CategoryId == null || attribute.CategoryId == categoryId.Value);
        var items = await query.OrderBy(attribute => attribute.DisplayOrder).ThenBy(attribute => attribute.Code)
            .Select(attribute => new AttributeDefinitionResponse
            {
                Id = attribute.Id,
                CategoryId = attribute.CategoryId,
                Code = attribute.Code,
                DisplayName = attribute.DisplayName,
                DataType = attribute.DataType,
                UnitOfMeasureId = attribute.UnitOfMeasureId,
                IsMandatory = attribute.IsMandatory,
                IsFilterable = attribute.IsFilterable,
                IsSearchable = attribute.IsSearchable,
                MinimumValue = attribute.MinimumValue,
                MaximumValue = attribute.MaximumValue
            }).ToArrayAsync(cancellationToken);
        return Ok(items);
    }

    [Authorize]
    [HttpPost("products/{productId:guid}/media")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadMedia(Guid productId, [FromForm, Required] IFormFile file, [FromForm] string? alternativeText, [FromForm] bool isPrimary = false, [FromForm] int displayOrder = 0, CancellationToken cancellationToken = default)
    {
        var user = await CurrentUserAsync(cancellationToken);
        if (user is null) return Unauthorized();
        if (!CatalogPermissionPolicy.CanAdministrate(User)) return StatusCode(403, new { status = "Catalog administration MFA is required." });

        var product = await db.MasterProducts.FirstOrDefaultAsync(item => item.Id == productId, cancellationToken);
        if (product is null) return NotFound();
        if (file.Length is 0 or > 10 * 1024 * 1024) return BadRequest(new { status = "Image must be between 1 byte and 10 MB." });
        if (file.ContentType is not ("image/jpeg" or "image/png") || Path.GetExtension(file.FileName).ToLowerInvariant() is not (".jpg" or ".jpeg" or ".png"))
            return BadRequest(new { status = "Only JPEG and PNG images are allowed." });

        await using var stream = file.OpenReadStream();
        Span<byte> header = stackalloc byte[8];
        if (stream.Length < 8) return BadRequest(new { status = "Image signature is invalid." });
        stream.ReadExactly(header);
        stream.Position = 0;
        var jpeg = header[0..3].SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF });
        var png = header.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        if (!jpeg && !png) return BadRequest(new { status = "Image signature is invalid." });

        var storageKey = await documentStorage.SaveAsync(stream, file.FileName, file.ContentType, Guid.Empty, cancellationToken);
        try
        {
            if (isPrimary)
            {
                var existingPrimary = await db.ProductMedia.Where(item => item.ProductId == productId && item.IsPrimary).ToListAsync(cancellationToken);
                foreach (var media in existingPrimary) media.IsPrimary = false;
            }

            var record = new ProductMedia
            {
                ProductId = productId,
                StorageKey = storageKey,
                OriginalFileName = file.FileName,
                MimeType = file.ContentType,
                FileSizeBytes = file.Length,
                AlternativeText = alternativeText?.Trim(),
                IsPrimary = isPrimary,
                DisplayOrder = displayOrder,
                ModerationStatus = "Approved",
                UploadedByUserId = user.Id
            };
            db.ProductMedia.Add(record);
            await db.SaveChangesAsync(cancellationToken);
            return Ok(new { mediaId = record.Id, moderationStatus = record.ModerationStatus, isPrimary = record.IsPrimary });
        }
        catch
        {
            await documentStorage.DeleteAsync(storageKey, cancellationToken);
            throw;
        }
    }

    [HttpGet("media/{mediaId:guid}")]
    public async Task<IActionResult> GetMedia(Guid mediaId, CancellationToken cancellationToken)
    {
        var media = await db.ProductMedia.AsNoTracking().Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == mediaId && item.ModerationStatus == "Approved" && item.Product.IsActive, cancellationToken);
        if (media is null) return NotFound();
        var stream = await documentStorage.OpenReadAsync(media.StorageKey, cancellationToken);
        if (stream is null) return NotFound();
        return File(stream, media.MimeType, enableRangeProcessing: true);
    }

    private async Task<ApplicationUser?> CurrentUserAsync(CancellationToken cancellationToken)
        => await userManager.GetUserAsync(User);

    private IActionResult CatalogProblem(Exception exception)
    {
        if (exception is CatalogValidationException) return BadRequest(new { status = exception.Message });
        if (exception is CatalogConflictException) return Conflict(new { status = exception.Message });
        if (exception is CatalogNotFoundException) return NotFound();
        return Problem(exception.Message);
    }
}
