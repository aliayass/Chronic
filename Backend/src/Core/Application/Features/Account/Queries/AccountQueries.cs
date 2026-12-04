using Chronic.Application.DTOs.Account;
using Chronic.Application.Interfaces.Account;
using MediatR;

namespace Chronic.Application.Features.Account.Queries;

public record GetAccountProfileQuery(string UserId) : IRequest<AccountProfileDto>;

public class GetAccountProfileQueryHandler : IRequestHandler<GetAccountProfileQuery, AccountProfileDto>
{
    private readonly IAccountService _accounts;
    public GetAccountProfileQueryHandler(IAccountService accounts) => _accounts = accounts;

    public Task<AccountProfileDto> Handle(GetAccountProfileQuery request, CancellationToken ct)
        => _accounts.GetProfileAsync(request.UserId, ct);
}

public record ExportAccountQuery(string UserId) : IRequest<AccountExportDto>;

public class ExportAccountQueryHandler : IRequestHandler<ExportAccountQuery, AccountExportDto>
{
    private readonly IAccountService _accounts;
    public ExportAccountQueryHandler(IAccountService accounts) => _accounts = accounts;

    public Task<AccountExportDto> Handle(ExportAccountQuery request, CancellationToken ct)
        => _accounts.ExportAsync(request.UserId, ct);
}
