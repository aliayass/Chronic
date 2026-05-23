using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Queries.GetAllByUser;

public record GetAllTasksByUserQuery(string UserId) : IRequest<List<TaskDto>>;
