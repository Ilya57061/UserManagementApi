using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Task4.Application.Abstractions;
using Task4.Domain.Enums;

namespace Task4.Middleware;

public sealed class UserActiveMiddleware : IMiddleware
{
    private readonly IUserRepository _users;

    public UserActiveMiddleware(IUserRepository users)
    {
        _users = users;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        if (path.StartsWith("/api/auth/login", StringComparison.Ordinal) ||
            path.StartsWith("/api/auth/register", StringComparison.Ordinal) ||
            path.StartsWith("/api/auth/confirm", StringComparison.Ordinal))
        {
            await next(context);

            return;
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            await next(context);

            return;
        }

        var userIdRaw = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdRaw, out var userId))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { code = "INVALID_TOKEN" });

            return;
        }

        var user = await _users.GetByIdAsync(userId, context.RequestAborted);
        if (user is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { code = "USER_DELETED" });

            return;
        }

        if (user.Status == UserStatus.Blocked)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { code = "USER_BLOCKED" });

            return;
        }

        await next(context);
    }
}