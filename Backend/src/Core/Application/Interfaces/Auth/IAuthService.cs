using Chronic.Application.DTOs.Auth;

namespace Chronic.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(string firstName, string lastName, string email, string password);
    Task<AuthResponseDto> LoginAsync(string email, string password);
}
