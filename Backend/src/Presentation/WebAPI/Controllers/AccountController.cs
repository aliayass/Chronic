using System.Security.Claims;
using Chronic.Application.DTOs.Account;
using Chronic.Application.Features.Account.Commands;
using Chronic.Application.Features.Account.Queries;
using Chronic.WebAPI.Middleware;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Chronic.WebAPI.Controllers;

/// <summary>Hesap: profil, verileri dışa aktarma (JSON) ve hesabın kalıcı silinmesi.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly bool _secureCookie;

    public AccountController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _secureCookie = configuration.GetValue("Auth:RefreshCookie:Secure", true);
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Profil bilgisi</summary>
    [HttpGet]
    [ProducesResponseType(typeof(AccountProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
        => Ok(await _mediator.Send(new GetAccountProfileQuery(GetUserId())));

    /// <summary>Ad / soyad güncelle</summary>
    [HttpPut]
    [ProducesResponseType(typeof(AccountProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] UpdateProfileDto dto)
        => Ok(await _mediator.Send(new UpdateProfileCommand(GetUserId(), dto.FirstName, dto.LastName)));

    /// <summary>Tüm verilerin JSON kopyası (notlar, projeler, görevler, günlük, sözlük)</summary>
    [HttpGet("export")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType(typeof(AccountExportDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Export()
        => Ok(await _mediator.Send(new ExportAccountQuery(GetUserId())));

    /// <summary>Hesabı ve tüm verileri kalıcı olarak sil — şifreyle onaylanır, geri alınamaz</summary>
    [HttpDelete]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete([FromBody] DeleteAccountDto dto)
    {
        try
        {
            await _mediator.Send(new DeleteAccountCommand(GetUserId(), dto.Password));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: ProblemTitles.For(StatusCodes.Status400BadRequest));
        }

        Response.Cookies.Delete(AuthController.RefreshCookieName, AuthController.CreateRefreshCookieOptions(_secureCookie, maxAge: null));
        return NoContent();
    }
}
