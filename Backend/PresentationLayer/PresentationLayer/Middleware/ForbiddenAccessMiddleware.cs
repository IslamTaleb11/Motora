using BusinessLayer.Exceptions;

namespace PresentationLayer.Middleware;

/// <summary>
/// Converts <see cref="ForbiddenAccessException"/> into a JSON 403 response so
/// services can enforce own-scope ownership without leaking resource data.
/// </summary>
public sealed class ForbiddenAccessMiddleware
{
    private readonly RequestDelegate _next;

    public ForbiddenAccessMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ForbiddenAccessException ex)
        {
            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { message = ex.Message });
        }
    }
}
