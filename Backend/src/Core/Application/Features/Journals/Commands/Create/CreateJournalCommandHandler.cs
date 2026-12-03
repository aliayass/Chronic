using Chronic.Application.DTOs.Journals;
using Chronic.Application.Interfaces.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Create;

public class CreateJournalCommandHandler : IRequestHandler<CreateJournalCommand, JournalDto>
{
    private readonly IJournalRepository _journalRepository;

    public CreateJournalCommandHandler(IJournalRepository journalRepository)
    {
        _journalRepository = journalRepository;
    }

    public Task<JournalDto> Handle(CreateJournalCommand request, CancellationToken cancellationToken)
        => _journalRepository.CreateAsync(request.Title, request.Content, request.Mood, request.UserId, request.Tags, cancellationToken);
}
