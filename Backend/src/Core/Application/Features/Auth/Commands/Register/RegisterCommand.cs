using Chronic.Application.DTOs.Auth;
using MediatR;

namespace Chronic.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string FirstName, string LastName, string Email, string Password, ClientInfo Client)
    : IRequest<AuthResult>;
