using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Commands.TogglePin;

public class TogglePinNoteCommandHandler : IRequestHandler<TogglePinNoteCommand, NoteDto>
{
    private readonly INoteRepository _noteRepository;
    public TogglePinNoteCommandHandler(INoteRepository noteRepository) => _noteRepository = noteRepository;
    public Task<NoteDto> Handle(TogglePinNoteCommand request, CancellationToken ct)
        => _noteRepository.TogglePinAsync(request.Id, request.UserId, ct);
}
