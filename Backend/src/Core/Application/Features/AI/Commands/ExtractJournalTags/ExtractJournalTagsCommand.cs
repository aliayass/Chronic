using Chronic.Application.DTOs.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.ExtractJournalTags;
public record ExtractJournalTagsCommand(string Title, string Content) : IRequest<AIResponseDto>;
