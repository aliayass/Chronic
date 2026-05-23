using Chronic.Application.DTOs.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Queries.GetAll;

public record GetAllNotesQuery(string UserId) : IRequest<List<NoteDto>>;
