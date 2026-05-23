using Chronic.Application.DTOs.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.Summarize;
public record SummarizeCommand(string Content) : IRequest<AIResponseDto>;
