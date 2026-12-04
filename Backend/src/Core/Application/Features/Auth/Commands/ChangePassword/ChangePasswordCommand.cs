using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.ChangePassword;

/// <summary>Şifreyi değiştirir, tüm oturumları kapatır ve bu istemci için yeni oturum açar.</summary>
public record ChangePasswordCommand(string UserId, string CurrentPassword, string NewPassword, ClientInfo Client) : IRequest<AuthResult>;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, AuthResult>
{
    private readonly IAuthService _authService;
    public ChangePasswordCommandHandler(IAuthService authService) => _authService = authService;

    public Task<AuthResult> Handle(ChangePasswordCommand request, CancellationToken ct)
        => _authService.ChangePasswordAsync(request.UserId, request.CurrentPassword, request.NewPassword, request.Client, ct);
}
