using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Create;

public record CreateTaskCommand(string Title, string Description, Guid? ProjectId, string UserId, string Priority = "Medium", DateTime? DueDate = null) : IRequest<TaskDto>;
