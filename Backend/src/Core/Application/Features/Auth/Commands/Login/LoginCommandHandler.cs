using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult>
{
    private readonly IAuthService _authService;

    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        => _authService.LoginAsync(request.Email, request.Password, request.Client, cancellationToken);
}
