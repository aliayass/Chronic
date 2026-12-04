namespace Chronic.Application.Interfaces.Auth;

/// <summary>İmzalı access token ve onun JWT <c>exp</c> değeri (UTC).</summary>
public record AccessTokenResult(string Token, DateTime ExpiresAt);

public interface IJwtService
{
    AccessTokenResult GenerateToken(string userId, string email, string role);

    /// <summary>64 kriptografik rastgele bayt, base64url (çerez/URL güvenli, padding yok).</summary>
    string GenerateRefreshToken();
}
