using Moq;
using WalletFlow.Application.Features.Accounts;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class AccountHandlerReadTests
{
    [Fact]
    public async Task GetAccounts_OmitsInactiveAccountsAndIgnoresTransactionsForOtherAccounts()
    {
        var user = User.Create("Alice", Email.Create("accounts-list@example.com"), PasswordHash.Create("hash"));
        var activeAccount = Account.Create(user, "Main", AccountType.Checking, 75m);
        var inactiveAccount = Account.Create(user, "Closed", AccountType.Savings, 100m);
        inactiveAccount.Deactivate();
        var transactionRepository = new Mock<ITransactionRepository>();
        transactionRepository.Setup(repository => repository.GetForUserAsync(user.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[
                Transaction.Create("Expense", null, 15m, TransactionType.Expense, DateTime.UtcNow,
                    user.Id, activeAccount.Id, Guid.NewGuid()),
                Transaction.Create("Other", null, 25m, TransactionType.Income, DateTime.UtcNow,
                    user.Id, Guid.NewGuid(), Guid.NewGuid())]);
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetByUserIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Account>)[activeAccount, inactiveAccount]);
        var handler = new GetAccountsHandler(CurrentUser(user.Id).Object, accounts.Object, transactionRepository.Object);

        var response = await handler.Handle(new GetAccountsQuery(), CancellationToken.None);

        var item = Assert.Single(response);
        Assert.Equal(activeAccount.Id, item.Id);
        Assert.Equal(60m, item.Balance);
    }

    [Fact]
    public async Task GetAccount_ReturnsOwnedAccountWithLiveBalance()
    {
        var user = User.Create("Alice", Email.Create("account-read@example.com"), PasswordHash.Create("hash"));
        var account = Account.Create(user, "Main", AccountType.Checking, 75m);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetForUserAsync(user.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[Transaction.Create("Expense", null, 15m,
                TransactionType.Expense, DateTime.UtcNow, user.Id, account.Id, Guid.NewGuid())]);
        var handler = new GetAccountHandler(CurrentUser(user.Id).Object,
            OwnedAccount(user.Id, account).Object, transactions.Object);

        var response = await handler.Handle(new GetAccountQuery(account.Id), CancellationToken.None);

        Assert.Equal(account.Id, response.Id);
        Assert.Equal("Main", response.Name);
        Assert.Equal(60m, response.Balance);
    }

    [Fact]
    public async Task DeleteAccount_WhenNotOwned_ThrowsNotFoundWithoutCommit()
    {
        var userId = Guid.NewGuid();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteAccountHandler(CurrentUser(userId).Object, accounts.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new DeleteAccountCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountNotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAccountBalance_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetAccountBalanceHandler(CurrentUser(userId).Object, accounts.Object, transactions.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetAccountBalanceQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountNotExists, exception.Error);
    }

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }

    private static Mock<IAccountRepository> OwnedAccount(Guid userId, Account account)
    {
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetOwnedAsync(account.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        return accounts;
    }
}
