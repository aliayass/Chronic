using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Update;

public class ToggleTaskCommandHandler : IRequestHandler<ToggleTaskCommand, TaskDto>
{
    private readonly ITaskRepository _repository;

    public ToggleTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskDto> Handle(ToggleTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        var newStatus = task.Status == "Done" ? "Todo" : "Done";

        return await _repository.UpdateStatusAsync(request.Id, newStatus, request.UserId, cancellationToken);
    }
}
