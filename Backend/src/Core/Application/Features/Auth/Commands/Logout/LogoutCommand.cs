using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Logout;

/// <summary>Verilen refresh token'ı (bulunursa) iptal eder; bulunamazsa sessizce geçer.</summary>
public record LogoutCommand(string? RefreshToken) : IRequest;
