using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;

    public RegisterCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        => _authService.RegisterAsync(request.FirstName, request.LastName, request.Email, request.Password);
}
