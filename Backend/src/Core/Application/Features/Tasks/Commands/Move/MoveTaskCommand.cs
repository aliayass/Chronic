using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Move;

/// <summary>Görevi başka projeye taşır; <see cref="ProjectId"/> null ise Gelen kutusuna alır.</summary>
public record MoveTaskCommand(Guid Id, Guid? ProjectId, string UserId) : IRequest<TaskDto>;

public class MoveTaskCommandHandler : IRequestHandler<MoveTaskCommand, TaskDto>
{
    private readonly ITaskRepository _taskRepository;
    public MoveTaskCommandHandler(ITaskRepository taskRepository) => _taskRepository = taskRepository;

    public Task<TaskDto> Handle(MoveTaskCommand request, CancellationToken ct)
        => _taskRepository.MoveAsync(request.Id, request.ProjectId, request.UserId, ct);
}
