using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using Chronic.Application.Interfaces.Email;
using Chronic.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Chronic.Persistence.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly string _frontendUrl;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _emailService = emailService;
        _frontendUrl = configuration["App:FrontendUrl"] ?? "http://localhost:3000";
    }

    public async Task<AuthResponseDto> RegisterAsync(string firstName, string lastName, string email, string password)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
            throw new InvalidOperationException("Bu e-posta adresi zaten kullanılıyor.");

        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            FirstName = firstName,
            LastName = lastName
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";
        var accessToken = _jwtService.GenerateToken(user.Id, user.Email!, role);
        var refreshToken = _jwtService.GenerateRefreshToken();

        return new AuthResponseDto(accessToken, refreshToken, user.Email!, $"{user.FirstName} {user.LastName}");
    }

    public async Task<AuthResponseDto> LoginAsync(string email, string password)
    {
        // Kullanıcı yok / şifre yanlış ayrımı yapılmaz: e-posta numaralandırmasını önler.
        const string invalidCredentials = "E-posta veya şifre hatalı.";

        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new UnauthorizedAccessException(invalidCredentials);

        // lockoutOnFailure: art arda hatalı denemelerde hesap geçici olarak kilitlenir (brute-force koruması).
        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (result.IsLockedOut)
            throw new UnauthorizedAccessException("Çok fazla hatalı deneme. Lütfen birkaç dakika sonra tekrar deneyin.");
        if (!result.Succeeded)
            throw new UnauthorizedAccessException(invalidCredentials);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";
        var accessToken = _jwtService.GenerateToken(user.Id, user.Email!, role);
        var refreshToken = _jwtService.GenerateRefreshToken();

        return new AuthResponseDto(accessToken, refreshToken, user.Email!, $"{user.FirstName} {user.LastName}");
    }

    public async Task ForgotPasswordAsync(string email, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null) return;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var encodedEmail = Uri.EscapeDataString(email);
        var resetLink = $"{_frontendUrl}/reset-password?token={encodedToken}&email={encodedEmail}";

        await _emailService.SendPasswordResetEmailAsync(email, resetLink, ct);
    }

    public async Task ResetPasswordAsync(string email, string token, string newPassword, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new InvalidOperationException("Geçersiz şifre sıfırlama talebi.");

        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
