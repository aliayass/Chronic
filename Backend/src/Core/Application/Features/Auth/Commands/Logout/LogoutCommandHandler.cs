using Chronic.Application.Interfaces.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IAuthService _authService;

    public LogoutCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        => _authService.LogoutAsync(request.RefreshToken, cancellationToken);
}
