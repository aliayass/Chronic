using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Projects.Queries.GetAll;

public record GetAllProjectsQuery(string UserId) : IRequest<List<ProjectDto>>;
