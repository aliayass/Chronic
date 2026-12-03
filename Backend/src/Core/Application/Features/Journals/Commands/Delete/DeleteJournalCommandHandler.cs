using Chronic.Application.Interfaces.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Delete;

public class DeleteJournalCommandHandler : IRequestHandler<DeleteJournalCommand, bool>
{
    private readonly IJournalRepository _journalRepository;
    public DeleteJournalCommandHandler(IJournalRepository journalRepository) => _journalRepository = journalRepository;

    public Task<bool> Handle(DeleteJournalCommand request, CancellationToken ct)
        => _journalRepository.DeleteAsync(request.Id, request.UserId, ct);
}
