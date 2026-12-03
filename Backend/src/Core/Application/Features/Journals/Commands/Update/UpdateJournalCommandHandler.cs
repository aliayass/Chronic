using Chronic.Application.DTOs.Journals;
using Chronic.Application.Interfaces.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Update;

public class UpdateJournalCommandHandler : IRequestHandler<UpdateJournalCommand, JournalDto>
{
    private readonly IJournalRepository _journalRepository;
    public UpdateJournalCommandHandler(IJournalRepository journalRepository) => _journalRepository = journalRepository;

    public Task<JournalDto> Handle(UpdateJournalCommand request, CancellationToken ct)
        => _journalRepository.UpdateAsync(request.Id, request.Title, request.Content, request.Mood, request.UserId, request.Tags, ct);
}
