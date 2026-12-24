using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AgriTrade.Api.Marketplace.Application;
using AgriTrade.Api.Marketplace.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;

namespace AgriTrade.Api.Controllers;

[ApiController]
[Route("api/v1/marketplace")]
[EnableRateLimiting("marketplace-search")]
[MarketplaceProblems]
public sealed class MarketplaceController(MarketplaceSearchService search) : ControllerBase
{
    private bool IsSignedIn => User.Identity?.IsAuthenticated == true;

    [HttpGet("listings")]
    public async Task<ActionResult<ListingSearchResponse>> Search([FromQuery] ListingSearchCriteria criteria, [FromQuery] ListingSearchRequest page, CancellationToken cancellationToken)
        => Ok(await search.SearchAsync(criteria, page, IsSignedIn, cancellationToken));

    [HttpGet("filters")]
    public async Task<ActionResult<FilterOptions>> Filters(CancellationToken cancellationToken)
        => Ok(await search.FilterOptionsAsync(IsSignedIn, cancellationToken));

    [HttpGet("listings/{listingId:guid}")]
    public async Task<ActionResult<ListingCard>> Listing(Guid listingId, CancellationToken cancellationToken)
    {
        var card = (await search.CardsAsync([listingId], IsSignedIn, cancellationToken)).SingleOrDefault();
        return card is null ? Problem(statusCode: StatusCodes.Status404NotFound, detail: "Listing not found.") : Ok(card);
    }

    [HttpGet("compare")]
    public async Task<ActionResult<CompareResponse>> Compare([FromQuery(Name = "id")] Guid[] ids, CancellationToken cancellationToken)
        => Ok(await search.CompareAsync(ids, IsSignedIn, cancellationToken));

    [HttpGet("suppliers")]
    public async Task<ActionResult<SupplierPage>> Suppliers([FromQuery, MaxLength(100)] string? q, [FromQuery, MaxLength(100)] string? country,
        [FromQuery, MaxLength(512)] string? cursor, [FromQuery, Range(1, ListingSearchRequest.MaxPageSize)] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await search.SuppliersAsync(q, country, cursor, pageSize, IsSignedIn, cancellationToken));

    [HttpGet("suppliers/{supplierId:guid}")]
    public async Task<ActionResult<SupplierCard>> Supplier(Guid supplierId, CancellationToken cancellationToken)
    {
        var card = (await search.SupplierCardsAsync([supplierId], IsSignedIn, cancellationToken)).SingleOrDefault();
        return card is null ? Problem(statusCode: StatusCodes.Status404NotFound, detail: "Supplier not found.") : Ok(card);
    }

    [HttpGet("search")]
    public async Task<ActionResult<GlobalSearchResponse>> Global([FromQuery] string? q, CancellationToken cancellationToken)
        => Ok(await search.GlobalAsync(q, Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null, cancellationToken));
}

/// <summary>Maps marketplace failures to RFC 9457 problem details.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class MarketplaceProblemsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not MarketplaceException exception) return;
        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        context.Result = new ObjectResult(factory.CreateProblemDetails(context.HttpContext, exception.StatusCode, detail: exception.Message)) { StatusCode = exception.StatusCode };
        context.ExceptionHandled = true;
    }
}
