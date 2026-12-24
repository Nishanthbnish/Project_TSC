namespace AgriTrade.Api.Marketplace.Application;

public sealed class MarketplaceException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static MarketplaceException Invalid(string message) => new(StatusCodes.Status400BadRequest, message);
    public static MarketplaceException NotFound(string message) => new(StatusCodes.Status404NotFound, message);
    public static MarketplaceException Conflict(string message) => new(StatusCodes.Status409Conflict, message);
}
