using Chronic.Application.DTOs.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password, ClientInfo Client) : IRequest<AuthResult>;
