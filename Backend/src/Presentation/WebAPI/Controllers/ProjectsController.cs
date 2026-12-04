using Chronic.Application.DTOs.Projects;
using Chronic.Application.Features.Projects.Commands.Create;
using Chronic.Application.Features.Projects.Commands.Update;
using Chronic.Application.Features.Projects.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Chronic.WebAPI.Middleware;

namespace Chronic.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProjectsController(IMediator mediator) => _mediator = mediator;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _mediator.Send(new GetAllProjectsQuery(GetUserId())));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
    {
        var result = await _mediator.Send(new CreateProjectCommand(dto.Name, dto.Description, GetUserId()));
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectDto dto)
    {
        try
        {
            var result = await _mediator.Send(new UpdateProjectCommand(id, dto.Name, dto.Description, GetUserId()));
            return Ok(result);
        }
        catch (KeyNotFoundException ex) { return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound)); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _mediator.Send(new Chronic.Application.Features.Projects.Commands.Delete.DeleteProjectCommand(id, GetUserId()));
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound)); }
    }
}
