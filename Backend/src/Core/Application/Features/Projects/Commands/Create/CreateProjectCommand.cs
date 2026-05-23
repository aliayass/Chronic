using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Projects.Commands.Create;

public record CreateProjectCommand(string Name, string Description, string UserId) : IRequest<ProjectDto>;
