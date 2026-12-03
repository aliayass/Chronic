using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.UpdateStatus;

public record UpdateTaskStatusCommand(Guid Id, string Status, string UserId) : IRequest<TaskDto>;
