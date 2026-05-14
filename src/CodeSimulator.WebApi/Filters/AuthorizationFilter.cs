using CodeSimulator.BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;

namespace CodeSimulator.WebApi.Filters;

public sealed class AuthorizationFilter(IKeyEntityValidator validator)
    : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var headers = context.HttpContext.Request.Headers;

        if(!headers.TryGetValue(HeaderNames.Authorization, out var headerValue))
        {
            context.Result = Unauthorized();
            return;
        }

        var apiKey = headerValue.ToString();

        if(!validator.IsValid(apiKey))
        {
            context.Result = Unauthorized();
        }
    }

    private static ObjectResult Unauthorized() =>
        new(new
        {
            InnerCode = "Unauthenticated",
            Message = "Absent or invalid API key."
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
}
