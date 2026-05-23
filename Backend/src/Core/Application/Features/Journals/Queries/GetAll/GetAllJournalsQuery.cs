using Chronic.Application.DTOs.Journals;
using MediatR;

namespace Chronic.Application.Features.Journals.Queries.GetAll;

public record GetAllJournalsQuery(string UserId) : IRequest<List<JournalDto>>;
