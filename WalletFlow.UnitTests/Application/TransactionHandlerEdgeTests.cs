using Moq;
using WalletFlow.Application.Features.Transactions;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class TransactionHandlerEdgeTests
{
    [Fact]
    public async Task CreateTransaction_RejectsRequiredDateBeforeRepositoryCalls()
    {
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var handler = new CreateTransactionHandler(CurrentUser(Guid.NewGuid()).Object, accounts.Object,
            Mock.Of<ICategoryRepository>(), Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateTransactionCommand("Expense", null, 1m, (int)TransactionType.Expense,
                default, Guid.NewGuid(), Guid.NewGuid(), false), CancellationToken.None));

        Assert.Same(TransactionErrors.DateRequired, exception.Error);
    }

    [Fact]
    public async Task CreateTransaction_RejectsGroupNotOwnedByCurrentUser()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionGroup?)null);
        var handler = new CreateTransactionHandler(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            CategoryRepository(userId, category).Object, Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>(), groups.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            Request(account.Id, category.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
    }

    [Fact]
    public async Task UpdateTransaction_AssignsOwnedActiveGroupAndCommits()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Travel", TransactionType.Expense, null);
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var existing = Transaction.Create("Old", null, 5m, TransactionType.Expense, DateTime.UtcNow,
            userId, account.Id, category.Id);
        var transactions = OwnedTransaction(userId, existing);
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateTransactionHandler(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            CategoryRepository(userId, category).Object, transactions.Object, unitOfWork.Object, groups.Object);

        var response = await handler.Handle(new UpdateTransactionCommand(existing.Id, "Updated", null, 15m,
            (int)TransactionType.Expense, DateTime.UtcNow, account.Id, category.Id, false, group.Id), CancellationToken.None);

        Assert.Equal(group.Id, existing.GroupId);
        Assert.Equal("Updated", response.Title);
        Assert.Equal(group.Id, response.GroupId);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateTransaction_RejectsMissingGroupWithoutCommitting()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var existing = Transaction.Create("Old", null, 5m, TransactionType.Expense, DateTime.UtcNow,
            userId, account.Id, category.Id);
        var groups = new Mock<ITransactionGroupRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateTransactionHandler(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            CategoryRepository(userId, category).Object, OwnedTransaction(userId, existing).Object,
            unitOfWork.Object, groups.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateTransactionCommand(existing.Id, "Updated", null, 15m, (int)TransactionType.Expense,
                DateTime.UtcNow, account.Id, category.Id, false, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteTransaction_WhenMissing_ThrowsNotFoundWithoutCommit()
    {
        var userId = Guid.NewGuid();
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteTransactionHandler(CurrentUser(userId).Object, transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new DeleteTransactionCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionNotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static CreateTransactionCommand Request(Guid accountId, Guid categoryId, Guid groupId) =>
        new("Expense", null, 10m, (int)TransactionType.Expense, DateTime.UtcNow, accountId, categoryId, false, groupId);

    private static Account NewAccount(Guid userId) => Account.Create(
        User.Create("Alice", Email.Create($"{userId}@example.com"), PasswordHash.Create("hash")),
        "Main", AccountType.Checking, 0m);

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }

    private static Mock<IAccountRepository> AccountRepository(Guid userId, Account account)
    {
        var repository = new Mock<IAccountRepository>();
        repository.Setup(item => item.GetOwnedAsync(account.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        return repository;
    }

    private static Mock<ICategoryRepository> CategoryRepository(Guid userId, Category category)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(item => item.GetAvailableByIdAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        return repository;
    }

    private static Mock<ITransactionRepository> OwnedTransaction(Guid userId, Transaction transaction)
    {
        var repository = new Mock<ITransactionRepository>();
        repository.Setup(item => item.GetOwnedAsync(transaction.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        return repository;
    }
}
