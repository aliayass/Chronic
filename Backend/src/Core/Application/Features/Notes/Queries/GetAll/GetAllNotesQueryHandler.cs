using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Queries.GetAll;

public class GetAllNotesQueryHandler : IRequestHandler<GetAllNotesQuery, List<NoteDto>>
{
    private readonly INoteRepository _noteRepository;
    public GetAllNotesQueryHandler(INoteRepository noteRepository) => _noteRepository = noteRepository;
    public Task<List<NoteDto>> Handle(GetAllNotesQuery request, CancellationToken ct)
        => _noteRepository.GetAllByUserAsync(request.UserId, ct);
}
