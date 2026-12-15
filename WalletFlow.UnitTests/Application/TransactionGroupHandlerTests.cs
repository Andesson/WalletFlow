using Moq;
using WalletFlow.Application.Features.TransactionGroups;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class TransactionGroupHandlerTests
{
    [Fact]
    public async Task CreateGroup_PersistsAuthenticatedOwnerAndReturnsEmptyTotals()
    {
        var userId = Guid.NewGuid();
        var currentUser = CurrentUser(userId);
        var groups = new Mock<ITransactionGroupRepository>();
        TransactionGroup? saved = null;
        groups.Setup(repository => repository.AddAsync(It.IsAny<TransactionGroup>(), It.IsAny<CancellationToken>()))
            .Callback<TransactionGroup, CancellationToken>((group, _) => saved = group)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateTransactionGroupHandler(currentUser.Object, groups.Object, unitOfWork.Object);

        var response = await handler.Handle(
            new CreateTransactionGroupCommand("  Trip  ", "  Weekend  ", null, null), CancellationToken.None);

        Assert.NotNull(saved);
        Assert.Equal(userId, saved.UserId);
        Assert.Equal("Trip", response.Name);
        Assert.Equal("Weekend", response.Description);
        Assert.Equal(0m, response.IncomeTotal);
        Assert.Equal(0m, response.ExpenseTotal);
        Assert.Empty(response.Transactions);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task GetGroups_MapsGroupTransactionsAndTotals()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var accountId = Guid.NewGuid();
        var income = Transaction.Create("Refund", null, 50m, TransactionType.Income, DateTime.UtcNow,
            userId, accountId, Guid.NewGuid(), false, group.Id);
        var expense = Transaction.Create("Hotel", null, 120m, TransactionType.Expense, DateTime.UtcNow,
            userId, accountId, Guid.NewGuid(), false, group.Id);
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { group });
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetByGroupAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[income, expense]);
        var handler = new GetTransactionGroupsHandler(CurrentUser(userId).Object, groups.Object, transactions.Object);

        var result = Assert.Single(await handler.Handle(new GetTransactionGroupsQuery(), CancellationToken.None));

        Assert.Equal(50m, result.IncomeTotal);
        Assert.Equal(120m, result.ExpenseTotal);
        Assert.Equal(2, result.Transactions!.Count);
        Assert.Equal("Refund", result.Transactions[0].Title);
        transactions.Verify(repository => repository.GetByGroupAsync(group.Id, userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetGroup_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionGroup?)null);
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetTransactionGroupHandler(CurrentUser(userId).Object, groups.Object, transactions.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionGroupQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
    }

    [Fact]
    public async Task UpdateGroup_UpdatesDetailsAndIncludesTransactionTotals()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Old", null, null, null);
        var groups = OwnedGroupRepository(userId, group);
        var transactions = new Mock<ITransactionRepository>();
        var entry = Transaction.Create("Ticket", null, 75m, TransactionType.Expense, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid(), false, group.Id);
        transactions.Setup(repository => repository.GetByGroupAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[entry]);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateTransactionGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(
            new UpdateTransactionGroupCommand(group.Id, "New", "Description", null, null), CancellationToken.None);

        Assert.Equal("New", group.Name);
        Assert.Equal("Description", response.Description);
        Assert.Equal(75m, response.ExpenseTotal);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task DeactivateGroup_DeactivatesAndCommits()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var groups = OwnedGroupRepository(userId, group);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeactivateTransactionGroupHandler(CurrentUser(userId).Object, groups.Object, unitOfWork.Object);

        await handler.Handle(new DeactivateTransactionGroupCommand(group.Id), CancellationToken.None);

        Assert.False(group.IsActive);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task AddTransactionToGroup_AssignsGroupAndReturnsTotals()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var transaction = Transaction.Create("Train", null, 25m, TransactionType.Expense, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid());
        var groups = OwnedGroupRepository(userId, group);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetOwnedAsync(transaction.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        transactions.Setup(repository => repository.GetByGroupAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[transaction]);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new AddTransactionToGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(
            new AddTransactionToGroupCommand(group.Id, transaction.Id), CancellationToken.None);

        Assert.Equal(group.Id, transaction.GroupId);
        Assert.Equal(25m, response.ExpenseTotal);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task AddTransactionToInactiveGroup_ThrowsWithoutCommit()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        group.Deactivate();
        var groups = OwnedGroupRepository(userId, group);
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new AddTransactionToGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new AddTransactionToGroupCommand(group.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupInactive, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddTransaction_WhenTransactionIsMissing_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var groups = OwnedGroupRepository(userId, group);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new AddTransactionToGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new AddTransactionToGroupCommand(group.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionNotExists, exception.Error);
    }

    [Fact]
    public async Task RemoveTransactionFromGroup_RemovesMembershipAndCommits()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var transaction = Transaction.Create("Train", null, 25m, TransactionType.Expense, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid(), false, group.Id);
        var groups = OwnedGroupRepository(userId, group);
        var transactions = OwnedTransactionRepository(userId, transaction);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new RemoveTransactionFromGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        await handler.Handle(new RemoveTransactionFromGroupCommand(group.Id, transaction.Id), CancellationToken.None);

        Assert.Null(transaction.GroupId);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task RemoveTransactionFromDifferentGroup_ThrowsAndDoesNotCommit()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var otherGroupId = Guid.NewGuid();
        var transaction = Transaction.Create("Train", null, 25m, TransactionType.Expense, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid(), false, otherGroupId);
        var groups = OwnedGroupRepository(userId, group);
        var transactions = OwnedTransactionRepository(userId, transaction);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new RemoveTransactionFromGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new RemoveTransactionFromGroupCommand(group.Id, transaction.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionNotInGroup, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }

    private static Mock<ITransactionGroupRepository> OwnedGroupRepository(Guid userId, TransactionGroup group)
    {
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);
        return groups;
    }

    private static Mock<ITransactionRepository> OwnedTransactionRepository(Guid userId, Transaction transaction)
    {
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetOwnedAsync(transaction.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        return transactions;
    }
}
