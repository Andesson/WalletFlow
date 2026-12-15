using MediatR;
using WalletFlow.Application.Features.Common;
using WalletFlow.Application.Features.Financial;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features.Accounts;

public sealed class CreateAccountHandler(
    ICurrentUserService currentUser,
    IUserRepository users,
    IAccountRepository accounts,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateAccountCommand, AccountResponse>
{
    public async Task<AccountResponse> Handle(CreateAccountCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(currentUser.UserId, ct)
            ?? throw new DomainException(UserErrors.NotExists);
        var account = Account.Create(user, request.Name, FinancialTypeParser.ParseAccountType(request.Type), request.OpeningBalance);
        await accounts.AddAsync(account, ct);
        await unitOfWork.CommitAsync(ct);
        return new AccountResponse(account.Id, account.Name, account.Type, account.Balance, account.IsActive);
    }
}

public sealed class GetAccountsHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions) : IRequestHandler<GetAccountsQuery, IReadOnlyList<AccountResponse>>
{
    public async Task<IReadOnlyList<AccountResponse>> Handle(GetAccountsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var ownedAccounts = await accounts.GetByUserIdAsync(userId, ct);
        var entries = await transactions.GetForUserAsync(userId, null, null, ct);
        return ownedAccounts.Where(account => account.IsActive)
            .Select(account => new AccountResponse(account.Id, account.Name, account.Type,
                FinancialCalculator.Balance(account.Balance, entries.Where(t => t.AccountId == account.Id)), account.IsActive))
            .ToList();
    }
}

public sealed class GetAccountHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions) : IRequestHandler<GetAccountQuery, AccountResponse>
{
    public async Task<AccountResponse> Handle(GetAccountQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var account = await accounts.GetOwnedAsync(request.Id, userId, ct)
            ?? throw new DomainException(FinancialErrors.AccountNotExists);
        var entries = await transactions.GetForUserAsync(userId, null, null, ct);
        return new AccountResponse(account.Id, account.Name, account.Type,
            FinancialCalculator.Balance(account.Balance, entries.Where(t => t.AccountId == account.Id)), account.IsActive);
    }
}

public sealed class UpdateAccountHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateAccountCommand, AccountResponse>
{
    public async Task<AccountResponse> Handle(UpdateAccountCommand request, CancellationToken ct)
    {
        var account = await accounts.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.AccountNotExists);
        if (!account.IsActive)
            throw new DomainException(FinancialErrors.AccountInactive);
        account.Update(request.Name, FinancialTypeParser.ParseAccountType(request.Type));
        await unitOfWork.CommitAsync(ct);
        var entries = await transactions.GetForUserAsync(currentUser.UserId, null, null, ct);
        var balance = FinancialCalculator.Balance(account.Balance, entries.Where(t => t.AccountId == account.Id));
        return new AccountResponse(account.Id, account.Name, account.Type, balance, account.IsActive);
    }
}

public sealed class DeleteAccountHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteAccountCommand>
{
    public async Task Handle(DeleteAccountCommand request, CancellationToken ct)
    {
        var account = await accounts.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.AccountNotExists);
        account.Deactivate();
        await unitOfWork.CommitAsync(ct);
    }
}

public sealed class GetAccountBalanceHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions) : IRequestHandler<GetAccountBalanceQuery, AccountBalanceResponse>
{
    public async Task<AccountBalanceResponse> Handle(GetAccountBalanceQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var account = await accounts.GetOwnedAsync(request.Id, userId, ct)
            ?? throw new DomainException(FinancialErrors.AccountNotExists);
        var entries = await transactions.GetForUserAsync(userId, null, null, ct);
        return new AccountBalanceResponse(account.Id,
            FinancialCalculator.Balance(account.Balance, entries.Where(t => t.AccountId == account.Id)));
    }
}
