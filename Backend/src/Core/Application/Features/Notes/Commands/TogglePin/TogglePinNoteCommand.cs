using Chronic.Application.DTOs.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Commands.TogglePin;

public record TogglePinNoteCommand(Guid Id, string UserId) : IRequest<NoteDto>;
