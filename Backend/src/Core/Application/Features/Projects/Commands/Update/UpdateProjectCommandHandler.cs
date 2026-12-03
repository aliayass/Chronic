using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using MediatR;

namespace Chronic.Application.Features.Projects.Commands.Update;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ProjectDto>
{
    private readonly IProjectRepository _repository;
    public UpdateProjectCommandHandler(IProjectRepository repository) => _repository = repository;

    public Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken ct)
        => _repository.UpdateAsync(request.Id, request.Name, request.Description, request.UserId, ct);
}
