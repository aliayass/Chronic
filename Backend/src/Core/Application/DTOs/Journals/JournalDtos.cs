namespace Chronic.Application.DTOs.Journals;

public record JournalDto(Guid Id, string Title, string Content, string Mood, string Tags, DateTime CreatedAt);
public record CreateJournalDto(string Title, string Content, string Mood, string Tags = "");
