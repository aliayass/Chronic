using Chronic.Application.DTOs.Auth;
using Chronic.Application.Interfaces.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Queries.GetCurrentUser;

/// <summary>Access token sahibinin temel profil bilgisi (GET /api/auth/me).</summary>
public record GetCurrentUserQuery(string UserId) : IRequest<CurrentUserDto>;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly IAuthService _authService;
    public GetCurrentUserQueryHandler(IAuthService authService) => _authService = authService;

    public Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken ct)
        => _authService.GetCurrentUserAsync(request.UserId, ct);
}
