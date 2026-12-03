using Chronic.Application.DTOs.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.EvaluateJournal;
public record EvaluateJournalCommand(string Title, string Content, string Mood) : IRequest<AIResponseDto>;
