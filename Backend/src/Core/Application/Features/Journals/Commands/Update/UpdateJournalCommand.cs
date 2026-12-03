using Chronic.Application.DTOs.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Update;

public record UpdateJournalCommand(Guid Id, string Title, string Content, string Mood, string UserId)
    : IRequest<JournalDto>;
