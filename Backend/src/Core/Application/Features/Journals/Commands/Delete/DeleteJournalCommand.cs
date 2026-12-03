using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Delete;

public record DeleteJournalCommand(Guid Id, string UserId) : IRequest;
