using System.Security.Claims;
using TaskTracker.Domain.Exceptions;

namespace TaskTrackerApplication.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        string? rawId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(rawId, out int userId))
        {
            throw new UnauthorizedException("Invalid or missing user identifier claim.");
        }

        return userId;
    }

    public static string GetUserName(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
}
