using Chronic.Application.DTOs.Journals;
using Chronic.Application.Features.Journals.Commands.Create;
using Chronic.Application.Features.Journals.Commands.Delete;
using Chronic.Application.Features.Journals.Commands.Update;
using Chronic.Application.Features.Journals.Queries.GetAll;
using Chronic.Application.Features.Journals.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Chronic.WebAPI.Middleware;

namespace Chronic.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JournalsController : ControllerBase
{
    private readonly IMediator _mediator;

    public JournalsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Kullanıcının tüm günlük girdilerini listele</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<JournalDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllJournalsQuery(GetUserId()));
        return Ok(result);
    }

    /// <summary>Tek günlük girdisi (yalnızca sahibi)</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JournalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetJournalByIdQuery(id, GetUserId()));
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Yeni günlük girdisi oluştur</summary>
    [HttpPost]
    [ProducesResponseType(typeof(JournalDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateJournalDto dto)
    {
        var result = await _mediator.Send(new CreateJournalCommand(dto.Title, dto.Content, dto.Mood, GetUserId(), dto.Tags ?? ""));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Günlük girdisini güncelle</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(JournalDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateJournalDto dto)
    {
        try
        {
            var result = await _mediator.Send(new UpdateJournalCommand(id, dto.Title, dto.Content, dto.Mood, GetUserId(), dto.Tags ?? ""));
            return Ok(result);
        }
        catch (KeyNotFoundException ex) { return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound)); }
    }

    /// <summary>Günlük girdisini sil</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _mediator.Send(new DeleteJournalCommand(id, GetUserId()));
        return deleted ? NoContent() : NotFound();
    }
}
