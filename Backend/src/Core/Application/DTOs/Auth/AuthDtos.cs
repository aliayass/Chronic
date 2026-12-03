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

public record AuthResponseDto(string AccessToken, string RefreshToken, string Email, string FullName);

public record ForgotPasswordDto([Required, EmailAddress, StringLength(256)] string Email);

public record ResetPasswordDto(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(2048)] string Token,
    [Required, StringLength(128, MinimumLength = 8)] string NewPassword);
