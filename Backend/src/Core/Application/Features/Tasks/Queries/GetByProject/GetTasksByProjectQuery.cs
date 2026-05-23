using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Queries.GetByProject;

public record GetTasksByProjectQuery(Guid ProjectId) : IRequest<List<TaskDto>>;
