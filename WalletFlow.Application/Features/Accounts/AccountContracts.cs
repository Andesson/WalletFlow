using System.Diagnostics.CodeAnalysis;
using MediatR;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features.Accounts;

[ExcludeFromCodeCoverage]
public sealed record AccountResponse(Guid Id, string Name, AccountType Type, decimal Balance, bool IsActive);

[ExcludeFromCodeCoverage]
public sealed record AccountBalanceResponse(Guid AccountId, decimal Balance);

[ExcludeFromCodeCoverage]
public sealed record CreateAccountCommand(string Name, int Type, decimal OpeningBalance) : IRequest<AccountResponse>;

[ExcludeFromCodeCoverage]
public sealed record GetAccountsQuery : IRequest<IReadOnlyList<AccountResponse>>;

[ExcludeFromCodeCoverage]
public sealed record GetAccountQuery(Guid Id) : IRequest<AccountResponse>;

[ExcludeFromCodeCoverage]
public sealed record UpdateAccountCommand(Guid Id, string Name, int Type) : IRequest<AccountResponse>;

[ExcludeFromCodeCoverage]
public sealed record DeleteAccountCommand(Guid Id) : IRequest;

[ExcludeFromCodeCoverage]
public sealed record GetAccountBalanceQuery(Guid Id) : IRequest<AccountBalanceResponse>;
