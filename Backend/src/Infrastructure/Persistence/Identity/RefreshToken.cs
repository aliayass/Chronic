namespace Chronic.Persistence.Identity;

/// <summary>
/// Kalıcı oturum (refresh token). Ham token yalnızca istemciye bir kez verilir; burada yalnızca
/// SHA-256 özeti saklanır. Aynı girişten türeyen tüm token'lar aynı <see cref="FamilyId"/>'yi paylaşır
/// (rotation zinciri) — yeniden kullanım tespitinde tüm aile iptal edilir.
/// </summary>
public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    /// <summary>Ham token'ın SHA-256 özeti (hex, 64 karakter).</summary>
    public string TokenHash { get; set; } = string.Empty;

    public Guid FamilyId { get; set; }

    /// <summary>"web" veya "mobile".</summary>
    public string ClientType { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    /// <summary>"rotated", "logout", "reuse-detected" veya "password-reset".</summary>
    public string? RevokedReason { get; set; }

    public string? ReplacedByTokenHash { get; set; }

    /// <summary>İleride "aktif oturumlar" ekranı için (en fazla 512 karakter).</summary>
    public string? UserAgent { get; set; }

    public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;
}

public static class RefreshTokenRevokeReasons
{
    public const string Rotated = "rotated";
    public const string Logout = "logout";
    public const string ReuseDetected = "reuse-detected";
    public const string PasswordReset = "password-reset";
}
