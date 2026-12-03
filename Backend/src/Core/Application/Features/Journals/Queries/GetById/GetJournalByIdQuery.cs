using Chronic.Application.DTOs.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Queries.GetById;

/// <summary>Tek günlük girdisi; yoksa veya başkasına aitse null.</summary>
public record GetJournalByIdQuery(Guid Id, string UserId) : IRequest<JournalDto?>;
