using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Queries.GetById;

/// <summary>Tek not (yalnızca sahibi); yoksa / başkasınınsa KeyNotFoundException → 404.</summary>
public record GetNoteByIdQuery(Guid Id, string UserId) : IRequest<NoteDto>;

public class GetNoteByIdQueryHandler : IRequestHandler<GetNoteByIdQuery, NoteDto>
{
    private readonly INoteRepository _notes;
    public GetNoteByIdQueryHandler(INoteRepository notes) => _notes = notes;

    public Task<NoteDto> Handle(GetNoteByIdQuery request, CancellationToken ct)
        => _notes.GetByIdAsync(request.Id, request.UserId, ct);
}
