using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace NotesService.Tests.Infrastructure;

/// <summary>Signs real JWTs with a test-only key, so tests go through the real JWT bearer validation.</summary>
public static class TestTokens
{
    public const string Issuer = "notes-service-tests";
    public const string Audience = "notes-service";

    // Test-only key. The app never ships a key; locally it uses `dotnet user-jwts`.
    public static readonly string SigningKeyBase64 =
        Convert.ToBase64String(Encoding.UTF8.GetBytes("test-only-signing-key-for-notes-service-0123456789"));

    /// <param name="userId">The "sub" claim; null leaves it out.</param>
    public static string Create(string? userId, DateTime? expires = null, string? signingKeyBase64 = null)
    {
        var expiresAt = expires ?? DateTime.UtcNow.AddHours(1);
        var key = new SymmetricSecurityKey(Convert.FromBase64String(signingKeyBase64 ?? SigningKeyBase64));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Subject = new ClaimsIdentity(userId is null ? [] : [new Claim(JwtRegisteredClaimNames.Sub, userId)]),
            NotBefore = expiresAt.AddHours(-2),
            IssuedAt = expiresAt.AddHours(-2),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
