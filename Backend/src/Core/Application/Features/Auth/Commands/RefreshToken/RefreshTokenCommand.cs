using Chronic.Application.DTOs.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.RefreshToken;

/// <summary>Refresh token'ı döndürür (rotation): eskisi iptal edilir, aynı ailede yenisi verilir.</summary>
public record RefreshTokenCommand(string? RefreshToken, ClientInfo Client) : IRequest<AuthResult>;
