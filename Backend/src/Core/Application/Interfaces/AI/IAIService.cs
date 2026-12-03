using Chronic.Application.DTOs.AI;

namespace Chronic.Application.Interfaces.AI;

public interface IAIService
{
    Task<string> SummarizeNoteAsync(string content, CancellationToken ct = default);
    Task<string> ExplainCodeAsync(string code, string language, CancellationToken ct = default);
    Task<string> SuggestTagsAsync(string content, CancellationToken ct = default);

    /// <summary>Not editöründeki sohbet: notu bağlam olarak kullanır. Hata durumunda exception fırlatır.</summary>
    Task<string> ChatWithNoteAsync(string title, string noteText, IReadOnlyList<AIChatTurnDto> history, string message, CancellationToken ct = default);
    Task<string> EvaluateJournalAsync(string title, string content, string mood, CancellationToken ct = default);
    Task<string> ExtractJournalTagsAsync(string title, string content, CancellationToken ct = default);
}
