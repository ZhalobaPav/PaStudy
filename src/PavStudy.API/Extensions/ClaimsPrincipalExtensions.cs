using System.Security.Claims;

namespace PavStudy.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Use only on routes with RequireAuthorization(), where the id claim is always present.</summary>
    public static string GetUserId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Authenticated user has no id claim.");
    }
}
