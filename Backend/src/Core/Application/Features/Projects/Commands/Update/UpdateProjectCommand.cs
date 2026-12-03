using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Projects.Commands.Update;

public record UpdateProjectCommand(Guid Id, string Name, string Description, string UserId) : IRequest<ProjectDto>;
