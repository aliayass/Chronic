using Chronic.Application.DTOs.Notes;
using Chronic.Application.Features.Notes.Queries.GetShared;
using Chronic.WebAPI.Middleware;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Chronic.WebAPI.Controllers;

/// <summary>Paylaşılan notların herkese açık, salt okunur görünümü (giriş gerekmez).</summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitPolicies.Session)]
public class SharedController : ControllerBase
{
    private readonly IMediator _mediator;
    public SharedController(IMediator mediator) => _mediator = mediator;

    /// <summary>Anahtarla paylaşılan not; paylaşım kapatıldıysa, not silindiyse ya da anahtar yanlışsa 404</summary>
    [HttpGet("{token}")]
    [ProducesResponseType(typeof(SharedNoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(string token)
    {
        var note = await _mediator.Send(new GetSharedNoteQuery(token));
        if (note is null)
            return Problem(detail: "Bu bağlantı geçersiz ya da paylaşım kapatılmış.", statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound));

        // Paylaşım her an kapatılabilir: ara katmanlarda saklanmasın.
        Response.Headers.CacheControl = "no-store";
        return Ok(note);
    }
}
