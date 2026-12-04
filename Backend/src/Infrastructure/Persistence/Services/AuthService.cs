using System.Security.Cryptography;
using System.Text;
using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using Chronic.Application.Interfaces.Email;
using Chronic.Persistence.Contexts;
using Chronic.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Chronic.Persistence.Services;

public class AuthService : IAuthService
{
    // Refresh başarısız olduğunda istemciye verilen tek, genel mesaj (neden ayrımı yapılmaz).
    private const string SessionExpiredMessage = "Oturum süresi doldu. Lütfen tekrar giriş yapın.";
    private const int MaxUserAgentLength = 512;

    // Süresi bu kadar önce dolmuş token'lar yeni token verilirken temizlenir.
    private static readonly TimeSpan ExpiredTokenRetention = TimeSpan.FromDays(7);

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly ApplicationDbContext _db;
    private readonly string _frontendUrl;
    private readonly TimeSpan _refreshTokenLifetime;
    private readonly TimeSpan _reuseGracePeriod;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        IEmailService emailService,
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _emailService = emailService;
        _db = db;
        _frontendUrl = configuration["App:FrontendUrl"] ?? "http://localhost:3000";
        _refreshTokenLifetime = TimeSpan.FromDays(ReadInt(configuration, "Jwt:RefreshTokenDays", 30, min: 1));
        _reuseGracePeriod = TimeSpan.FromSeconds(ReadInt(configuration, "Jwt:RefreshReuseGraceSeconds", 30, min: 0));
    }

    public async Task<AuthResult> RegisterAsync(string firstName, string lastName, string email, string password, ClientInfo client, CancellationToken ct = default)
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
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        return await IssueSessionAsync(user, client, Guid.NewGuid(), rotateFrom: null, ct);
    }

    public async Task<AuthResult> LoginAsync(string email, string password, ClientInfo client, CancellationToken ct = default)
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

        // Her giriş yeni bir token ailesi (oturum) başlatır.
        return await IssueSessionAsync(user, client, Guid.NewGuid(), rotateFrom: null, ct);
    }

    public async Task<AuthResult> RefreshAsync(string? refreshToken, ClientInfo client, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthorizedAccessException(SessionExpiredMessage);

        var hash = HashToken(refreshToken);
        var stored = await _db.RefreshTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.TokenHash == hash, ct)
            ?? throw new UnauthorizedAccessException(SessionExpiredMessage);

        var now = DateTime.UtcNow;

        if (stored.RevokedAt is not null)
        {
            // Rotation'dan hemen sonra aynı token tekrar gelebilir: mobilde yanıtı kaybolan istek
            // yeniden denenir, web'de birden fazla sekme aynı anda yeniler. Kısa bir tolerans
            // penceresinde bu meşru kabul edilir ve aynı ailede yeni bir token verilir.
            var withinGrace = stored.RevokedReason == RefreshTokenRevokeReasons.Rotated
                && now - stored.RevokedAt.Value <= _reuseGracePeriod;

            // Tolerans yalnızca aile hâlâ "canlı" ise geçerlidir: aile bu arada yeniden kullanım tespiti,
            // şifre sıfırlama veya çıkış ile kapatıldıysa (RevokeAsync yalnızca aktif satırları günceller,
            // eski "rotated" satırlar olduğu gibi kalır) eski token oturumu yeniden canlandıramaz.
            if (withinGrace && await IsFamilyTerminatedAsync(stored.FamilyId, ct))
                throw new UnauthorizedAccessException(SessionExpiredMessage);

            if (!withinGrace)
            {
                // Yeniden kullanım: token çalınmış olabilir — tüm aile iptal edilir, kullanıcı yeniden giriş yapar.
                await RevokeAsync(_db.RefreshTokens.Where(t => t.FamilyId == stored.FamilyId),
                    RefreshTokenRevokeReasons.ReuseDetected, now, ct);
                throw new UnauthorizedAccessException(SessionExpiredMessage);
            }
        }

        if (stored.ExpiresAt <= now)
            throw new UnauthorizedAccessException(SessionExpiredMessage);

        var user = stored.User;
        if (user is null || await _userManager.IsLockedOutAsync(user))
            throw new UnauthorizedAccessException(SessionExpiredMessage);

        return await IssueSessionAsync(user, client, stored.FamilyId, rotateFrom: stored, ct);
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var hash = HashToken(refreshToken);
        await RevokeAsync(_db.RefreshTokens.Where(t => t.TokenHash == hash),
            RefreshTokenRevokeReasons.Logout, DateTime.UtcNow, ct);
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(string userId, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException(SessionExpiredMessage);

        return new CurrentUserDto(user.Email!, FullName(user));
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
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        // Şifre değişti: tüm cihazlardaki oturumlar kapatılır.
        await RevokeAsync(_db.RefreshTokens.Where(t => t.UserId == user.Id),
            RefreshTokenRevokeReasons.PasswordReset, DateTime.UtcNow, ct);
    }

    public async Task<AuthResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword, ClientInfo client, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException(SessionExpiredMessage);

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        // Şifre değişti: diğer cihazlardaki oturumlar kapatılır, bu istemciye yeni oturum verilir.
        await RevokeAsync(_db.RefreshTokens.Where(t => t.UserId == user.Id),
            RefreshTokenRevokeReasons.PasswordReset, DateTime.UtcNow, ct);

        return await IssueSessionAsync(user, client, Guid.NewGuid(), rotateFrom: null, ct);
    }

    /// <summary>
    /// Access token + yeni refresh token üretir ve token'ın özetini saklar. <paramref name="rotateFrom"/>
    /// verilmişse (ve henüz iptal edilmemişse) "rotated" olarak iptal edilip yenisine bağlanır.
    /// </summary>
    private async Task<AuthResult> IssueSessionAsync(
        ApplicationUser user, ClientInfo client, Guid familyId, RefreshToken? rotateFrom, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";
        var accessToken = _jwtService.GenerateToken(user.Id, user.Email!, role);

        var rawRefreshToken = _jwtService.GenerateRefreshToken();
        var entity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawRefreshToken),
            FamilyId = familyId,
            ClientType = client.ClientType == ClientTypes.Mobile ? ClientTypes.Mobile : ClientTypes.Web,
            CreatedAt = now,
            ExpiresAt = now.Add(_refreshTokenLifetime),
            UserAgent = Truncate(client.UserAgent, MaxUserAgentLength)
        };
        _db.RefreshTokens.Add(entity);

        if (rotateFrom is { RevokedAt: null })
        {
            rotateFrom.RevokedAt = now;
            rotateFrom.RevokedReason = RefreshTokenRevokeReasons.Rotated;
            rotateFrom.ReplacedByTokenHash = entity.TokenHash;
        }

        // Temizlik: kullanıcının süresi uzun zaman önce dolmuş token'ları silinir.
        var cutoff = now - ExpiredTokenRetention;
        var stale = await _db.RefreshTokens
            .Where(t => t.UserId == user.Id && t.ExpiresAt < cutoff)
            .ToListAsync(ct);
        _db.RefreshTokens.RemoveRange(stale);

        await _db.SaveChangesAsync(ct);

        return new AuthResult(accessToken.Token, accessToken.ExpiresAt, rawRefreshToken, entity.ExpiresAt,
            user.Email!, FullName(user));
    }

    /// <summary>Sorgudaki henüz iptal edilmemiş token'ları verilen sebeple iptal eder.</summary>
    private async Task RevokeAsync(IQueryable<RefreshToken> query, string reason, DateTime now, CancellationToken ct)
    {
        var active = await query.Where(t => t.RevokedAt == null).ToListAsync(ct);
        if (active.Count == 0) return;

        foreach (var token in active)
        {
            token.RevokedAt = now;
            token.RevokedReason = reason;
        }
        await _db.SaveChangesAsync(ct);
    }

    /// <summary>Ailede oturumu sonlandıran bir iptal (reuse-detected / password-reset / logout) var mı?</summary>
    private Task<bool> IsFamilyTerminatedAsync(Guid familyId, CancellationToken ct)
        => _db.RefreshTokens.AnyAsync(t => t.FamilyId == familyId
            && (t.RevokedReason == RefreshTokenRevokeReasons.ReuseDetected
                || t.RevokedReason == RefreshTokenRevokeReasons.PasswordReset
                || t.RevokedReason == RefreshTokenRevokeReasons.Logout), ct);

    /// <summary>DB'de ham token değil yalnızca SHA-256 özeti (küçük harf hex) tutulur.</summary>
    private static string HashToken(string token)
        => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string FullName(ApplicationUser user) => $"{user.FirstName} {user.LastName}";

    private static string? Truncate(string? value, int maxLength)
        => string.IsNullOrEmpty(value) || value.Length <= maxLength ? value : value[..maxLength];

    private static int ReadInt(IConfiguration configuration, string key, int fallback, int min)
        => int.TryParse(configuration[key], out var value) && value >= min ? value : fallback;
}
