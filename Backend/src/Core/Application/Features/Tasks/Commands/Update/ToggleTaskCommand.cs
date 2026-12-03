using Chronic.Application.DTOs.Projects;
using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Update;

public record ToggleTaskCommand(Guid Id, string UserId) : IRequest<TaskDto>;
