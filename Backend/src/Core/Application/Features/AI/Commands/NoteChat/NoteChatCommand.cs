using Chronic.Application.DTOs.AI;
using MediatR;

namespace Chronic.Application.Features.AI.Commands.NoteChat;

public record NoteChatCommand(string Title, string NoteText, List<AIChatTurnDto> History, string Message) : IRequest<AIResponseDto>;
