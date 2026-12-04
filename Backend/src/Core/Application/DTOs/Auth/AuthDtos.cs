using System.ComponentModel.DataAnnotations;

namespace Chronic.Application.DTOs.Auth;

public record RegisterDto(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Password);

public record LoginDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(128)] string Password);

/// <summary>
/// login/register/refresh yanıtı. Web istemcide <see cref="RefreshToken"/> null'dır (token httpOnly
/// <c>chronic_rt</c> çerezindedir); <c>X-Client: mobile</c> istemcide gövdede döner.
/// </summary>
public record AuthResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string? RefreshToken,
    string Email,
    string FullName);

/// <summary>
/// Uygulama katmanının ürettiği oturum: access + refresh token ve son kullanma zamanları.
/// Controller bunu istemci tipine göre <see cref="AuthResponseDto"/> + çereze dönüştürür.
/// </summary>
public record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    string Email,
    string FullName);

/// <summary>Oturumu açan istemci: "web" (çerez) veya "mobile" (gövde) + User-Agent.</summary>
public record ClientInfo(string ClientType, string? UserAgent);

public static class ClientTypes
{
    public const string Web = "web";
    public const string Mobile = "mobile";
}

/// <summary>POST /api/auth/refresh ve /logout gövdesi (opsiyonel; web çerezi kullanır).</summary>
public record RefreshTokenRequestDto([StringLength(512)] string? RefreshToken);

public record CurrentUserDto(string Email, string FullName);

public record ForgotPasswordDto([Required, EmailAddress, StringLength(256)] string Email);

public record ResetPasswordDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(2048)] string Token,
    [Required, StringLength(128, MinimumLength = 8)] string NewPassword);
