using MediatR;

namespace Chronic.Application.Features.Notes.Commands.Delete;

public record DeleteNoteCommand(Guid Id, string UserId) : IRequest;
