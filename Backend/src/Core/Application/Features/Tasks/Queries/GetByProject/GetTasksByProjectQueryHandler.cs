using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Queries.GetByProject;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, List<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    public GetTasksByProjectQueryHandler(ITaskRepository taskRepository) => _taskRepository = taskRepository;
    public Task<List<TaskDto>> Handle(GetTasksByProjectQuery request, CancellationToken ct)
        => _taskRepository.GetByProjectAsync(request.ProjectId, request.UserId, ct);
}
