using Moq;
using WalletFlow.Application.Features.Transactions;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class TransactionHandlerTests
{
    [Fact]
    public async Task CreateTransaction_UsesOwnedAccountAndCategoryAndCommits()
    {
        var ownerId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var user = CreateUser();
        var account = Account.Create(user, "Wallet", AccountType.Wallet, 0m);
        var category = Category.Create(ownerId, "Groceries", TransactionType.Expense);
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(ownerId);
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.GetOwnedAsync(accountId, ownerId, It.IsAny<CancellationToken>())).ReturnsAsync(account);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(x => x.GetOwnedAsync(categoryId, ownerId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
        var transactions = new Mock<ITransactionRepository>();
        Transaction? persisted = null;
        transactions.Setup(x => x.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Callback<Transaction, CancellationToken>((transaction, _) => persisted = transaction)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateTransactionHandler(currentUser.Object, accounts.Object, categories.Object,
            transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(new CreateTransactionCommand("Groceries", null, 40m,
            (int)TransactionType.Expense, DateTime.UtcNow, accountId, categoryId, false), CancellationToken.None);

        Assert.NotNull(persisted);
        Assert.Equal(ownerId, persisted.UserId);
        Assert.Equal("Groceries", response.CategoryName);
        Assert.Equal(TransactionType.Expense, persisted.Type);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateTransaction_RejectsAccountNotOwnedByUser()
    {
        var ownerId = Guid.NewGuid();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(ownerId);
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.GetOwnedAsync(It.IsAny<Guid>(), ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var transactions = new Mock<ITransactionRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateTransactionHandler(currentUser.Object, accounts.Object,
            Mock.Of<ICategoryRepository>(), transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateTransactionCommand("Expense", null, 1m, (int)TransactionType.Expense,
                DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), false), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountNotExists, exception.Error);
        transactions.Verify(x => x.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetTransactions_RejectsInvalidPageBeforeQueryingRepository()
    {
        var repository = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetTransactionsHandler(Mock.Of<ICurrentUserService>(), repository.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionsQuery(null, null, null, null, null, Page: 0), CancellationToken.None));

        Assert.Equal("Financial.InvalidPagination", exception.Error.Code);
    }

    [Fact]
    public async Task UpdateTransaction_RejectsForeignTransactionWithoutCommit()
    {
        var ownerId = Guid.NewGuid();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(ownerId);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(x => x.GetOwnedAsync(It.IsAny<Guid>(), ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateTransactionHandler(currentUser.Object, Mock.Of<IAccountRepository>(),
            Mock.Of<ICategoryRepository>(), transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateTransactionCommand(Guid.NewGuid(), "Changed", null, 1m,
                (int)TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), false), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionNotExists, exception.Error);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
