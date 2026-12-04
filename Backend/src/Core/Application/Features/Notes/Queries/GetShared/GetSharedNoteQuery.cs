using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Queries.GetShared;

/// <summary>Paylaşım anahtarıyla not (anonim); yoksa null.</summary>
public record GetSharedNoteQuery(string Token) : IRequest<SharedNoteDto?>;

public class GetSharedNoteQueryHandler : IRequestHandler<GetSharedNoteQuery, SharedNoteDto?>
{
    private readonly INoteRepository _notes;
    public GetSharedNoteQueryHandler(INoteRepository notes) => _notes = notes;

    public Task<SharedNoteDto?> Handle(GetSharedNoteQuery request, CancellationToken ct)
        => _notes.GetSharedAsync(request.Token, ct);
}
