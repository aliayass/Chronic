using Chronic.Application.DTOs.AI;
using Chronic.Application.Interfaces.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.ExtractJournalTags;
public class ExtractJournalTagsCommandHandler : IRequestHandler<ExtractJournalTagsCommand, AIResponseDto>
{
    private readonly IAIService _aiService;
    public ExtractJournalTagsCommandHandler(IAIService aiService) => _aiService = aiService;
    public async Task<AIResponseDto> Handle(ExtractJournalTagsCommand request, CancellationToken ct)
        => new AIResponseDto(await _aiService.ExtractJournalTagsAsync(request.Title, request.Content, ct));
}
