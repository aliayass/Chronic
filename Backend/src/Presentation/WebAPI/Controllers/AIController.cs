using Chronic.Application.DTOs.AI;
using Chronic.Application.Features.AI.Commands.EvaluateJournal;
using Chronic.Application.Features.AI.Commands.ExtractJournalTags;
using Chronic.Application.Features.AI.Commands.ExplainCode;
using Chronic.Application.Features.AI.Commands.NoteChat;
using Chronic.Application.Features.AI.Commands.SuggestTags;
using Chronic.Application.Features.AI.Commands.Summarize;
using Chronic.Application.Features.AI.Queries.DailyRecap;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Chronic.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[EnableRateLimiting(RateLimitPolicies.AI)]
public class AIController : ControllerBase
{
    private readonly IMediator _mediator;
    public AIController(IMediator mediator) => _mediator = mediator;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("summarize")]
    public async Task<IActionResult> Summarize([FromBody] AISummarizeRequestDto dto)
        => Ok(await _mediator.Send(new SummarizeCommand(dto.Content)));

    [HttpPost("explain-code")]
    public async Task<IActionResult> ExplainCode([FromBody] AIExplainCodeRequestDto dto)
        => Ok(await _mediator.Send(new ExplainCodeCommand(dto.Code, dto.Language)));

    [HttpPost("suggest-tags")]
    public async Task<IActionResult> SuggestTags([FromBody] AISuggestTagsRequestDto dto)
        => Ok(await _mediator.Send(new SuggestTagsCommand(dto.Content)));

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AINoteChatRequestDto dto)
        => Ok(await _mediator.Send(new NoteChatCommand(dto.Title ?? "", dto.NoteText ?? "", dto.History ?? new(), dto.Message)));

    [HttpGet("daily-recap")]
    public async Task<IActionResult> DailyRecap([FromQuery] DateTime? date = null)
        => Ok(await _mediator.Send(new GetDailyRecapQuery(GetUserId(), date)));

    [HttpPost("evaluate-journal")]
    public async Task<IActionResult> EvaluateJournal([FromBody] AIEvaluateJournalRequestDto dto)
        => Ok(await _mediator.Send(new EvaluateJournalCommand(dto.Title, dto.Content, dto.Mood)));

    [HttpPost("extract-journal-tags")]
    public async Task<IActionResult> ExtractJournalTags([FromBody] AIExtractJournalTagsRequestDto dto)
        => Ok(await _mediator.Send(new ExtractJournalTagsCommand(dto.Title, dto.Content)));
}
