using Chronic.Application.DTOs.Projects;
using Chronic.Application.Features.Tasks.Commands.Create;
using Chronic.Application.Features.Tasks.Commands.Delete;
using Chronic.Application.Features.Tasks.Commands.UpdateStatus;
using Chronic.Application.Features.Tasks.Queries.GetAllByUser;
using Chronic.Application.Features.Tasks.Queries.GetByProject;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Chronic.WebAPI.Middleware;

namespace Chronic.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    public TasksController(IMediator mediator) => _mediator = mediator;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _mediator.Send(new GetAllTasksByUserQuery(GetUserId())));

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId)
        => Ok(await _mediator.Send(new GetTasksByProjectQuery(projectId, GetUserId())));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var result = await _mediator.Send(new CreateTaskCommand(dto.Title, dto.Description ?? string.Empty, dto.ProjectId, GetUserId(), dto.Priority, dto.DueDate));
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskDto dto)
    {
        var result = await _mediator.Send(new Chronic.Application.Features.Tasks.Commands.Update.UpdateTaskCommand(id, GetUserId(), dto.Title, dto.Description, dto.Status, dto.Priority, dto.DueDate));
        return Ok(result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
    {
        try
        {
            var result = await _mediator.Send(new UpdateTaskStatusCommand(id, dto.Status, GetUserId()));
            return Ok(result);
        }
        catch (KeyNotFoundException ex) { return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound)); }
    }

    [HttpPatch("{id:guid}/project")]
    public async Task<IActionResult> Move(Guid id, [FromBody] MoveTaskDto dto)
        => Ok(await _mediator.Send(new Chronic.Application.Features.Tasks.Commands.Move.MoveTaskCommand(id, dto.ProjectId, GetUserId())));

    [HttpPatch("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var result = await _mediator.Send(new Chronic.Application.Features.Tasks.Commands.Update.ToggleTaskCommand(id, GetUserId()));
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _mediator.Send(new DeleteTaskCommand(id, GetUserId()));
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: ProblemTitles.For(StatusCodes.Status404NotFound)); }
    }
}
