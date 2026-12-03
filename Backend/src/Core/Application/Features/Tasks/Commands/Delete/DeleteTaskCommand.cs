using MediatR;

namespace Chronic.Application.Features.Tasks.Commands.Delete;

public record DeleteTaskCommand(Guid Id, string UserId) : IRequest;
