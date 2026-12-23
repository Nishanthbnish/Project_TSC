using Microsoft.AspNetCore.Mvc;

namespace AgriTrade.Api.Contracts;

public static class ProblemDetailsFactoryExtensions
{
    public static ProblemDetails Problem(string title, string detail, int status)
    {
        return new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = status,
            Type = $"https://httpstatuses.com/{status}"
        };
    }
}
