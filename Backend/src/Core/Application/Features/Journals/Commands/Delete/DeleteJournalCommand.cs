using MediatR;

namespace Chronic.Application.Features.Journals.Commands.Delete;

/// <summary>Günlüğü soft-delete eder; kayıt yoksa veya başkasına aitse false döner.</summary>
public record DeleteJournalCommand(Guid Id, string UserId) : IRequest<bool>;
