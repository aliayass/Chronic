using System.Security.Claims;
using Chronic.Application.DTOs.Auth;
using Chronic.Application.DTOs.Account;
using Chronic.Application.Features.Auth.Commands.ChangePassword;
using Chronic.Application.Features.Auth.Commands.ForgotPassword;
using Chronic.Application.Features.Auth.Commands.Login;
using Chronic.Application.Features.Auth.Commands.Logout;
using Chronic.Application.Features.Auth.Commands.RefreshToken;
using Chronic.Application.Features.Auth.Commands.Register;
using Chronic.Application.Features.Auth.Commands.ResetPassword;
using Chronic.Application.Features.Auth.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;
using Chronic.WebAPI.Middleware;

namespace Chronic.WebAPI.Controllers;

/// <summary>
/// Kimlik doğrulama. İstemci tipi <c>X-Client: mobile</c> başlığıyla belirlenir:
/// mobil istemci refresh token'ı JSON gövdesinde alır; diğer tüm istemciler (web) httpOnly
/// <c>chronic_rt</c> çerezinde alır ve gövdedeki <c>refreshToken</c> null'dır.
/// Controller yalnızca HTTP işleriyle (başlık/çerez/gövde) ilgilenir; token mantığı IAuthService'tedir.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitPolicies.Auth)]
public class AuthController : ControllerBase
{
    public const string RefreshCookieName = "chronic_rt";
    // Çerez yalnızca /api/auth/* isteklerinde gönderilir (refresh/logout); diğer API çağrılarına eklenmez.
    public const string RefreshCookiePath = "/api/auth";
    public const string ClientHeader = "X-Client";

    private readonly IMediator _mediator;
    private readonly bool _secureCookie;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _secureCookie = configuration.GetValue("Auth:RefreshCookie:Secure", true);
    }

    /// <summary>Yeni kullanıcı kaydı — oturum açar (access + refresh token)</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var client = GetClientInfo();
        try
        {
            var result = await _mediator.Send(new RegisterCommand(dto.FirstName, dto.LastName, dto.Email, dto.Password, client));
            return CreatedAtAction(nameof(Register), ToResponse(result, client));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: ProblemTitles.For(StatusCodes.Status400BadRequest));
        }
    }

    /// <summary>Kullanıcı girişi — access token + refresh token (web: çerez, mobil: gövde)</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var client = GetClientInfo();
        try
        {
            var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password, client));
            return Ok(ToResponse(result, client));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized, title: ProblemTitles.For(StatusCodes.Status401Unauthorized));
        }
    }

    /// <summary>
    /// Refresh token ile yeni access token al (rotation). Token kaynağı: gövdedeki <c>refreshToken</c>
    /// doluysa o, değilse <c>chronic_rt</c> çerezi.
    /// </summary>
    [HttpPost("refresh")]
    [EnableRateLimiting(RateLimitPolicies.Session)]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshTokenRequestDto? dto)
    {
        var client = GetClientInfo();
        try
        {
            var result = await _mediator.Send(new RefreshTokenCommand(ResolveRefreshToken(dto), client));
            return Ok(ToResponse(result, client));
        }
        catch (UnauthorizedAccessException ex)
        {
            if (client.ClientType == ClientTypes.Web)
                DeleteRefreshCookie();
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized, title: ProblemTitles.For(StatusCodes.Status401Unauthorized));
        }
    }

    /// <summary>Oturumu kapat — refresh token iptal edilir (bulunamazsa da 204), çerez silinir</summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Session)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshTokenRequestDto? dto)
    {
        await _mediator.Send(new LogoutCommand(ResolveRefreshToken(dto)));
        DeleteRefreshCookie();
        return NoContent();
    }

    /// <summary>Access token sahibinin e-posta ve ad-soyad bilgisi</summary>
    [HttpGet("me")]
    [Authorize]
    [EnableRateLimiting(RateLimitPolicies.Session)]
    [ProducesResponseType(typeof(CurrentUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
        => Ok(await _mediator.Send(new GetCurrentUserQuery(User.FindFirstValue(ClaimTypes.NameIdentifier)!)));

    /// <summary>Şifre sıfırlama e-postası gönder — her zaman 200 döner</summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        await _mediator.Send(new ForgotPasswordCommand(dto.Email));
        return Ok(new { message = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi." });
    }

    /// <summary>Yeni şifreyi kaydet — kullanıcının tüm oturumları (refresh token'ları) kapatılır</summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        try
        {
            await _mediator.Send(new ResetPasswordCommand(dto.Email, dto.Token, dto.NewPassword));
            return Ok(new { message = "Şifreniz başarıyla sıfırlandı." });
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: ProblemTitles.For(StatusCodes.Status400BadRequest));
        }
    }

    /// <summary>
    /// Şifre değiştir — mevcut şifre doğrulanır, tüm oturumlar kapatılır ve bu istemci için
    /// yeni oturum döner (web: yeni çerez, mobil: gövdede yeni refresh token).
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var client = GetClientInfo();
        try
        {
            var result = await _mediator.Send(new ChangePasswordCommand(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto.CurrentPassword, dto.NewPassword, client));
            return Ok(ToResponse(result, client));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: ProblemTitles.For(StatusCodes.Status400BadRequest));
        }
    }

    private ClientInfo GetClientInfo()
    {
        var isMobile = string.Equals(Request.Headers[ClientHeader].ToString().Trim(), ClientTypes.Mobile, StringComparison.OrdinalIgnoreCase);
        var userAgent = Request.Headers.UserAgent.ToString();
        return new ClientInfo(isMobile ? ClientTypes.Mobile : ClientTypes.Web, string.IsNullOrWhiteSpace(userAgent) ? null : userAgent);
    }

    private string? ResolveRefreshToken(RefreshTokenRequestDto? dto)
        => !string.IsNullOrWhiteSpace(dto?.RefreshToken) ? dto.RefreshToken : Request.Cookies[RefreshCookieName];

    /// <summary>Web: refresh token çereze yazılır, gövdede null. Mobil: gövdede döner, çerez yazılmaz.</summary>
    private AuthResponseDto ToResponse(AuthResult result, ClientInfo client)
    {
        var isMobile = client.ClientType == ClientTypes.Mobile;
        if (!isMobile)
        {
            var maxAge = result.RefreshTokenExpiresAt - DateTime.UtcNow;
            Response.Cookies.Append(RefreshCookieName, result.RefreshToken,
                CreateCookieOptions(maxAge > TimeSpan.Zero ? maxAge : TimeSpan.Zero));
        }

        return new AuthResponseDto(
            result.AccessToken,
            result.AccessTokenExpiresAt,
            isMobile ? result.RefreshToken : null,
            result.Email,
            result.FullName);
    }

    private void DeleteRefreshCookie()
        => Response.Cookies.Delete(RefreshCookieName, CreateCookieOptions(maxAge: null));

    private CookieOptions CreateCookieOptions(TimeSpan? maxAge) => CreateRefreshCookieOptions(_secureCookie, maxAge);

    /// <summary>Refresh çerezi seçenekleri — başka controller'lar da (hesap silme) çerezi aynı seçeneklerle siler.</summary>
    public static CookieOptions CreateRefreshCookieOptions(bool secure, TimeSpan? maxAge) => new()
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Path = RefreshCookiePath,
        MaxAge = maxAge,
        IsEssential = true
    };
}
