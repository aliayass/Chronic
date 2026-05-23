using Chronic.Application.DTOs.AI;
using MediatR;
namespace Chronic.Application.Features.AI.Commands.ExplainCode;
public record ExplainCodeCommand(string Code, string Language) : IRequest<AIResponseDto>;
