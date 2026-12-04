using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Chronic.Application.DTOs.Search;
using Chronic.Application.Features.Search;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chronic.WebAPI.Controllers;

/// <summary>Global arama: notlar, görevler, günlük, projeler ve sözlük tek uçta.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SearchController : ControllerBase
{
    private readonly IMediator _mediator;
    public SearchController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// <c>q</c> (2–100 karakter) ile büyük/küçük harf duyarsız arar; tür başına en fazla <c>limit</c>
    /// (1–20, varsayılan 5) sonuç döner.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<SearchResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery, Required, StringLength(100, MinimumLength = 2)] string q,
        [FromQuery, Range(1, 20)] int limit = 5)
        => Ok(await _mediator.Send(new SearchQuery(User.FindFirstValue(ClaimTypes.NameIdentifier)!, q, limit)));
}
