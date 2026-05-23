using Chronic.Application.DTOs.Notes;
using MediatR;

namespace Chronic.Application.Features.Notes.Commands.Create;

public record CreateNoteCommand(string Title, string Content, Guid? ParentId, string UserId, string Tags = "", string Category = "") : IRequest<NoteDto>;
