using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Commands.Share;

/// <summary>Notun herkese açık bağlantısını açar/kapatır (yalnızca sahibi).</summary>
public record SetNoteSharingCommand(Guid Id, string UserId, bool Shared) : IRequest<NoteDto>;

public class SetNoteSharingCommandHandler : IRequestHandler<SetNoteSharingCommand, NoteDto>
{
    private readonly INoteRepository _notes;
    public SetNoteSharingCommandHandler(INoteRepository notes) => _notes = notes;

    public Task<NoteDto> Handle(SetNoteSharingCommand request, CancellationToken ct)
        => _notes.SetSharingAsync(request.Id, request.UserId, request.Shared, ct);
}
