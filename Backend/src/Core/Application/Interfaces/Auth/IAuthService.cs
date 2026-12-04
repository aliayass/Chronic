using Chronic.Application.DTOs.Auth;

namespace Chronic.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string firstName, string lastName, string email, string password, ClientInfo client, CancellationToken ct = default);
    Task<AuthResult> LoginAsync(string email, string password, ClientInfo client, CancellationToken ct = default);

    /// <summary>
    /// Refresh token'ı doğrular ve döndürür. Geçersiz/süresi dolmuş/iptal edilmiş token için
    /// <see cref="UnauthorizedAccessException"/> fırlatır (yeniden kullanımda tüm aile iptal edilir).
    /// </summary>
    Task<AuthResult> RefreshAsync(string? refreshToken, ClientInfo client, CancellationToken ct = default);

    /// <summary>Token bulunursa iptal eder; bulunamazsa hata vermez.</summary>
    Task LogoutAsync(string? refreshToken, CancellationToken ct = default);

    Task<CurrentUserDto> GetCurrentUserAsync(string userId, CancellationToken ct = default);
    Task ForgotPasswordAsync(string email, CancellationToken ct = default);
    Task ResetPasswordAsync(string email, string token, string newPassword, CancellationToken ct = default);

    /// <summary>
    /// Mevcut şifreyi doğrulayıp yenisini kaydeder; kullanıcının tüm oturumları iptal edilir ve
    /// bu istemci için yeni bir oturum döner. Mevcut şifre yanlışsa <see cref="InvalidOperationException"/>.
    /// </summary>
    Task<AuthResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword, ClientInfo client, CancellationToken ct = default);
}
