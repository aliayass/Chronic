using Chronic.Application.DTOs.AI;
using Chronic.Application.Interfaces.AI;
using MediatR;

namespace Chronic.Application.Features.AI.Commands.NoteChat;

public class NoteChatCommandHandler : IRequestHandler<NoteChatCommand, AIResponseDto>
{
    // Kötüye kullanımı ve aşırı token harcamasını sınırlamak için üst limitler
    private const int MaxMessageLength = 8_000;
    private const int MaxNoteLength = 60_000;
    private const int MaxTitleLength = 500;
    private const int MaxHistoryTurns = 20;
    private const int MaxTurnLength = 8_000;

    private readonly IAIService _aiService;
    public NoteChatCommandHandler(IAIService aiService) => _aiService = aiService;

    public async Task<AIResponseDto> Handle(NoteChatCommand request, CancellationToken ct)
    {
        var message = request.Message?.Trim() ?? "";
        if (message.Length == 0)
            throw new InvalidOperationException("Mesaj boş olamaz.");
        if (message.Length > MaxMessageLength)
            throw new InvalidOperationException($"Mesaj en fazla {MaxMessageLength} karakter olabilir.");

        // Yalnızca user/assistant rolleri kabul edilir: istemci "system" mesajı enjekte edemez.
        var history = request.History
            .Where(t => (t.Role == "user" || t.Role == "assistant") && !string.IsNullOrWhiteSpace(t.Content))
            .TakeLast(MaxHistoryTurns)
            .Select(t => new AIChatTurnDto(t.Role, Truncate(t.Content, MaxTurnLength)))
            .ToList();

        var reply = await _aiService.ChatWithNoteAsync(
            Truncate(request.Title, MaxTitleLength),
            Truncate(request.NoteText, MaxNoteLength),
            history,
            message,
            ct);

        return new AIResponseDto(reply);
    }

    private static string Truncate(string? value, int max)
        => string.IsNullOrEmpty(value) ? "" : value.Length <= max ? value : value[..max];
}
