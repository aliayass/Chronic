using System.Security.Claims;
using Chronic.Application.DTOs.Dictionary;
using Chronic.Application.Features.Dictionary.Commands.Create;
using Chronic.Application.Features.Dictionary.Commands.Delete;
using Chronic.Application.Features.Dictionary.Commands.Update;
using Chronic.Application.Features.Dictionary.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chronic.WebAPI.Controllers;

/// <summary>
/// Kullanıcı başına teknik sözlük. Liste, kullanıcının kendi terimleriyle birlikte sahipsiz
/// ortak terimleri (<c>isShared: true</c>) de döner; ortak terimler salt okunurdur.
/// Başkasına ait veya ortak terim üzerinde değişiklik denemesi 404 döner (varlık sızdırılmaz).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DictionaryController : ControllerBase
{
    private readonly IMediator _mediator;
    public DictionaryController(IMediator mediator) => _mediator = mediator;

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    [ProducesResponseType(typeof(List<DictionaryTermDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(await _mediator.Send(new GetAllDictionaryTermsQuery(GetUserId())));

    [HttpPost]
    [ProducesResponseType(typeof(DictionaryTermDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDictionaryTermDto dto)
    {
        var result = await _mediator.Send(new CreateDictionaryTermCommand(GetUserId(), dto.Term, dto.Definition, dto.Category ?? string.Empty));
        return Created($"/api/dictionary/{result.Id}", result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DictionaryTermDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDictionaryTermDto dto)
    {
        var result = await _mediator.Send(new UpdateDictionaryTermCommand(id, GetUserId(), dto.Term, dto.Definition, dto.Category ?? string.Empty));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
        => await _mediator.Send(new DeleteDictionaryTermCommand(id, GetUserId())) ? NoContent() : NotFound();
}
