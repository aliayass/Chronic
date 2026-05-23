using Chronic.Application.DTOs.AI;
using MediatR;

namespace Chronic.Application.Features.AI.Commands.SuggestTags;

public record SuggestTagsCommand(string Content) : IRequest<AIResponseDto>;
