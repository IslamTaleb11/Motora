using System.Security.Claims;

namespace PresentationLayer.Middleware;

// Blocks authenticated users whose email is not verified.
// Verified = JWT contains the "email_verified_at" claim (added at login/register).
// Unauthenticated requests and anonymous endpoints (login/register) pass through.
public class EmailVerifiedMiddleware
{
    private readonly RequestDelegate _next;

    public EmailVerifiedMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var allowsUnverifiedEmail = context.GetEndpoint()
            ?.Metadata.GetMetadata<AllowUnverifiedEmailAttribute>() != null;

        if (!allowsUnverifiedEmail &&
            context.User.Identity?.IsAuthenticated == true &&
            string.IsNullOrWhiteSpace(context.User.FindFirstValue("email_verified_at")))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { message = "Email not verified" });
            return;
        }

        await _next(context);
    }
}
