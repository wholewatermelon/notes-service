using System.Security.Claims;

namespace NotesService.Auth;

public static class CurrentUser
{
    /// <summary>The caller's user ID: the JWT "sub" claim. Only call this on authenticated requests.</summary>
    public static string GetUserId(this ClaimsPrincipal user) =>
        user.FindFirstValue("sub")
        ?? throw new InvalidOperationException("The authenticated user has no 'sub' claim.");
}
