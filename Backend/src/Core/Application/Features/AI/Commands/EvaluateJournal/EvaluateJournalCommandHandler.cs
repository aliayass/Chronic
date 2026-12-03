using Chronic.Application.DTOs.AI;
using Chronic.Application.Interfaces.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.EvaluateJournal;
public class EvaluateJournalCommandHandler : IRequestHandler<EvaluateJournalCommand, AIResponseDto>
{
    private readonly IAIService _aiService;
    public EvaluateJournalCommandHandler(IAIService aiService) => _aiService = aiService;
    public async Task<AIResponseDto> Handle(EvaluateJournalCommand request, CancellationToken ct)
        => new AIResponseDto(await _aiService.EvaluateJournalAsync(request.Title, request.Content, request.Mood, ct));
}
