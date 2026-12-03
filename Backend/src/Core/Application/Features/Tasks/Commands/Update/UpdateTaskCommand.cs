using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Update;

public record UpdateTaskCommand(Guid Id, string UserId, string Title, string Description, string Status, string Priority = "Medium", DateTime? DueDate = null) : IRequest<TaskDto>;
