using Chronic.Application.DTOs.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Create;

public record CreateJournalCommand(string Title, string Content, string Mood, string UserId, string Tags = "")
    : IRequest<JournalDto>;
