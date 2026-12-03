using Chronic.Application.DTOs.Journals;
using Chronic.Application.Interfaces.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Queries.GetById;

public class GetJournalByIdQueryHandler : IRequestHandler<GetJournalByIdQuery, JournalDto?>
{
    private readonly IJournalRepository _journalRepository;
    public GetJournalByIdQueryHandler(IJournalRepository journalRepository) => _journalRepository = journalRepository;

    public Task<JournalDto?> Handle(GetJournalByIdQuery request, CancellationToken ct)
        => _journalRepository.GetByIdAsync(request.Id, request.UserId, ct);
}
