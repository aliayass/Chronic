using Chronic.Application.DTOs.Account;
using Chronic.Application.Interfaces.Account;
using MediatR;

namespace Chronic.Application.Features.Account.Commands;

public record UpdateProfileCommand(string UserId, string FirstName, string LastName) : IRequest<AccountProfileDto>;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, AccountProfileDto>
{
    private readonly IAccountService _accounts;
    public UpdateProfileCommandHandler(IAccountService accounts) => _accounts = accounts;

    public Task<AccountProfileDto> Handle(UpdateProfileCommand request, CancellationToken ct)
        => _accounts.UpdateProfileAsync(request.UserId, request.FirstName.Trim(), request.LastName.Trim(), ct);
}

public record DeleteAccountCommand(string UserId, string Password) : IRequest;

public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand>
{
    private readonly IAccountService _accounts;
    public DeleteAccountCommandHandler(IAccountService accounts) => _accounts = accounts;

    public Task Handle(DeleteAccountCommand request, CancellationToken ct)
        => _accounts.DeleteAsync(request.UserId, request.Password, ct);
}
