using Moq;
using WalletFlow.Application.Features.TransactionGroups;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.UnitTests.Application;

public sealed class TransactionGroupHandlerEdgeTests
{
    [Fact]
    public async Task GetGroup_ReturnsOwnedGroupAndTransactionSummary()
    {
        var userId = Guid.NewGuid();
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var transaction = Transaction.Create("Ticket", null, 30m, TransactionType.Income, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid(), false, group.Id);
        var groups = OwnedGroup(userId, group);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetByGroupAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[transaction]);
        var handler = new GetTransactionGroupHandler(CurrentUser(userId).Object, groups.Object, transactions.Object);

        var response = await handler.Handle(new GetTransactionGroupQuery(group.Id), CancellationToken.None);

        Assert.Equal(group.Id, response.Id);
        Assert.Equal(30m, response.IncomeTotal);
        Assert.Equal("Ticket", Assert.Single(response.Transactions!).Title);
    }

    [Fact]
    public async Task UpdateGroup_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var groups = MissingGroup(userId);
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new UpdateTransactionGroupHandler(CurrentUser(userId).Object, groups.Object,
            transactions.Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateTransactionGroupCommand(Guid.NewGuid(), "Name", null, null, null), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
    }

    [Fact]
    public async Task DeactivateGroup_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var handler = new DeactivateTransactionGroupHandler(CurrentUser(userId).Object,
            MissingGroup(userId).Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new DeactivateTransactionGroupCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
    }

    [Fact]
    public async Task AddTransaction_WhenGroupDoesNotExist_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new AddTransactionToGroupHandler(CurrentUser(userId).Object,
            MissingGroup(userId).Object, transactions.Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new AddTransactionToGroupCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, exception.Error);
    }

    [Fact]
    public async Task RemoveTransaction_RejectsMissingGroupOrTransaction()
    {
        var userId = Guid.NewGuid();
        var missingGroupHandler = new RemoveTransactionFromGroupHandler(CurrentUser(userId).Object,
            MissingGroup(userId).Object, Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>());
        var missingGroup = await Assert.ThrowsAsync<DomainException>(() => missingGroupHandler.Handle(
            new RemoveTransactionFromGroupCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));

        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var missingTransactionHandler = new RemoveTransactionFromGroupHandler(CurrentUser(userId).Object,
            OwnedGroup(userId, group).Object, transactions.Object, Mock.Of<IUnitOfWork>());
        var missingTransaction = await Assert.ThrowsAsync<DomainException>(() => missingTransactionHandler.Handle(
            new RemoveTransactionFromGroupCommand(group.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, missingGroup.Error);
        Assert.Same(FinancialErrors.TransactionNotExists, missingTransaction.Error);
    }

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }

    private static Mock<ITransactionGroupRepository> MissingGroup(Guid userId)
    {
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionGroup?)null);
        return groups;
    }

    private static Mock<ITransactionGroupRepository> OwnedGroup(Guid userId, TransactionGroup group)
    {
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);
        return groups;
    }
}
