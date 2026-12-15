using Moq;
using WalletFlow.Application.Features.Transactions;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class TransactionHandlerBehaviorTests
{
    [Fact]
    public async Task GetTransactions_MapsPageUsingCurrentUserAndQueryFilters()
    {
        var userId = Guid.NewGuid();
        var transaction = Transaction.Create("Salary", null, 100m, TransactionType.Income, DateTime.UtcNow,
            userId, Guid.NewGuid(), Guid.NewGuid());
        var repository = new Mock<ITransactionRepository>();
        repository.Setup(item => item.GetPageAsync(userId, It.Is<TransactionQuery>(query =>
                query.Type == TransactionType.Income && query.Page == 2 && query.PageSize == 5), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TransactionPage([transaction], 6));
        var handler = new GetTransactionsHandler(CurrentUser(userId).Object, repository.Object);

        var result = await handler.Handle(new GetTransactionsQuery(null, null, (int)TransactionType.Income,
            null, null, Page: 2, PageSize: 5), CancellationToken.None);

        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(6, result.TotalCount);
        Assert.Equal("Salary", Assert.Single(result.Items).Title);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(50000, 50000)]
    public async Task GetTransactions_RejectsInvalidPagination(int page, int pageSize)
    {
        var repository = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetTransactionsHandler(CurrentUser(Guid.NewGuid()).Object, repository.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionsQuery(null, null, null, null, null, Page: page, PageSize: pageSize), CancellationToken.None));

        Assert.Same(FinancialErrors.InvalidPagination, exception.Error);
    }

    [Fact]
    public async Task GetTransactions_RejectsReversedPeriodAndUnknownType()
    {
        var repository = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetTransactionsHandler(CurrentUser(Guid.NewGuid()).Object, repository.Object);
        var reversed = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionsQuery(new DateTime(2026, 12, 2), new DateTime(2026, 12, 1), null, null, null), CancellationToken.None));
        var unknownType = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionsQuery(null, null, int.MaxValue, null, null), CancellationToken.None));

        Assert.Same(FinancialErrors.InvalidPeriod, reversed.Error);
        Assert.Same(FinancialErrors.InvalidTransactionType, unknownType.Error);
    }

    [Fact]
    public async Task GetTransaction_ReturnsOwnedTransaction()
    {
        var userId = Guid.NewGuid();
        var transaction = NewTransaction(userId, TransactionType.Expense);
        var repository = OwnedTransaction(userId, transaction);
        var handler = new GetTransactionHandler(CurrentUser(userId).Object, repository.Object);

        var response = await handler.Handle(new GetTransactionQuery(transaction.Id), CancellationToken.None);

        Assert.Equal(transaction.Id, response.Id);
        Assert.Equal(transaction.Amount, response.Amount);
        Assert.Equal(transaction.Date, response.OccurredAt);
    }

    [Fact]
    public async Task GetTransaction_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var repository = new Mock<ITransactionRepository>();
        repository.Setup(item => item.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var handler = new GetTransactionHandler(CurrentUser(userId).Object, repository.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetTransactionQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionNotExists, exception.Error);
    }

    [Fact]
    public async Task DeleteTransaction_SoftDeletesAndCommits()
    {
        var userId = Guid.NewGuid();
        var transaction = NewTransaction(userId, TransactionType.Expense);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteTransactionHandler(CurrentUser(userId).Object,
            OwnedTransaction(userId, transaction).Object, unitOfWork.Object);

        await handler.Handle(new DeleteTransactionCommand(transaction.Id), CancellationToken.None);

        Assert.True(transaction.IsDeleted);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CreateTransaction_UsesOwnedCategoryFallbackAndPersistsGroup()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Travel", TransactionType.Expense, null);
        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        var accounts = AccountRepository(userId, account);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        var transactions = new Mock<ITransactionRepository>();
        Transaction? persisted = null;
        transactions.Setup(repository => repository.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Callback<Transaction, CancellationToken>((item, _) => persisted = item)
            .Returns(Task.CompletedTask);
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateTransactionHandler(CurrentUser(userId).Object, accounts.Object, categories.Object,
            transactions.Object, unitOfWork.Object, groups.Object);

        var response = await handler.Handle(new CreateTransactionCommand("Hotel", "stay", 80m,
            (int)TransactionType.Expense, DateTime.UtcNow, account.Id, category.Id, true, group.Id), CancellationToken.None);

        Assert.NotNull(persisted);
        Assert.Equal(userId, persisted.UserId);
        Assert.Equal(group.Id, persisted.GroupId);
        Assert.Equal("Travel", response.CategoryName);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CreateTransaction_RejectsFutureDateBeforeAccessingRepositories()
    {
        var userId = Guid.NewGuid();
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var handler = new CreateTransactionHandler(CurrentUser(userId).Object, accounts.Object,
            Mock.Of<ICategoryRepository>(), Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateTransactionCommand("Future", null, 1m, (int)TransactionType.Expense,
                DateTime.UtcNow.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), false), CancellationToken.None));

        Assert.Same(TransactionErrors.ReleaseDateFuture, exception.Error);
    }

    [Fact]
    public async Task CreateTransaction_RejectsInactiveAccount()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        account.Deactivate();
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var handler = CreateHandler(userId, account, category, new Mock<ITransactionRepository>(), new Mock<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            Request(account.Id, category.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountInactive, exception.Error);
    }

    [Fact]
    public async Task CreateTransaction_RejectsMissingCategory()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        categories.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var handler = new CreateTransactionHandler(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            categories.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            Request(account.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
    }

    [Fact]
    public async Task CreateTransaction_RejectsInactiveCategoryAndTypeMismatch()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var inactive = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        inactive.Deactivate();
        var inactiveException = await Assert.ThrowsAsync<DomainException>(() => CreateHandler(userId, account, inactive,
                new Mock<ITransactionRepository>(), new Mock<IUnitOfWork>())
            .Handle(Request(account.Id, inactive.Id), CancellationToken.None));

        var incomeCategory = Category.CreatePersonalized(userId, "Salary", TransactionType.Income, null);
        var mismatch = await Assert.ThrowsAsync<DomainException>(() => CreateHandler(userId, account, incomeCategory,
                new Mock<ITransactionRepository>(), new Mock<IUnitOfWork>())
            .Handle(Request(account.Id, incomeCategory.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryInactive, inactiveException.Error);
        Assert.Same(FinancialErrors.CategoryTypeMismatch, mismatch.Error);
    }

    [Fact]
    public async Task CreateTransaction_RejectsMissingOrInactiveGroup()
    {
        var userId = Guid.NewGuid();
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var handlerWithoutGroups = CreateHandler(userId, account, category,
            new Mock<ITransactionRepository>(), new Mock<IUnitOfWork>());
        var noService = await Assert.ThrowsAsync<DomainException>(() => handlerWithoutGroups.Handle(
            Request(account.Id, category.Id, Guid.NewGuid()), CancellationToken.None));

        var group = TransactionGroup.Create(userId, "Trip", null, null, null);
        group.Deactivate();
        var groups = new Mock<ITransactionGroupRepository>();
        groups.Setup(repository => repository.GetOwnedAsync(group.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);
        var inactiveHandler = new CreateTransactionHandler(CurrentUser(userId).Object,
            AccountRepository(userId, account).Object, CategoryRepository(userId, category).Object,
            Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>(), groups.Object);
        var inactive = await Assert.ThrowsAsync<DomainException>(() => inactiveHandler.Handle(
            Request(account.Id, category.Id, group.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.TransactionGroupNotExists, noService.Error);
        Assert.Same(FinancialErrors.TransactionGroupInactive, inactive.Error);
    }

    [Fact]
    public async Task UpdateTransaction_UpdatesFieldsAndClearsOptionalGroup()
    {
        var userId = Guid.NewGuid();
        var transaction = NewTransaction(userId, TransactionType.Expense);
        var account = NewAccount(userId);
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var transactions = OwnedTransaction(userId, transaction);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateTransactionHandler(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            CategoryRepository(userId, category).Object, transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(new UpdateTransactionCommand(transaction.Id, "Updated", "new", 12m,
            (int)TransactionType.Expense, DateTime.UtcNow, account.Id, category.Id, false), CancellationToken.None);

        Assert.Equal("Updated", transaction.Title);
        Assert.Equal(12m, transaction.Amount);
        Assert.Null(transaction.GroupId);
        Assert.Equal("Food", response.CategoryName);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateTransaction_RejectsFutureDate()
    {
        var userId = Guid.NewGuid();
        var transaction = NewTransaction(userId, TransactionType.Expense);
        var handler = new UpdateTransactionHandler(CurrentUser(userId).Object, Mock.Of<IAccountRepository>(),
            Mock.Of<ICategoryRepository>(), OwnedTransaction(userId, transaction).Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateTransactionCommand(transaction.Id, "Changed", null, 10m, (int)TransactionType.Expense,
                DateTime.UtcNow.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), false), CancellationToken.None));

        Assert.Same(TransactionErrors.ReleaseDateFuture, exception.Error);
    }

    private static CreateTransactionCommand Request(Guid accountId, Guid categoryId, Guid? groupId = null) =>
        new("Groceries", null, 10m, (int)TransactionType.Expense, DateTime.UtcNow, accountId, categoryId, false, groupId);

    private static User CreateUser(Guid? id = null) =>
        User.Create("Alice", Email.Create($"{id ?? Guid.NewGuid()}@example.com"), PasswordHash.Create("hash"));

    private static Account NewAccount(Guid userId) => Account.Create(CreateUser(userId), "Main", AccountType.Checking, 0m);

    private static Transaction NewTransaction(Guid userId, TransactionType type) =>
        Transaction.Create("Original", null, 10m, type, DateTime.UtcNow, userId, Guid.NewGuid(), Guid.NewGuid());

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

    private static CreateTransactionHandler CreateHandler(Guid userId, Account account, Category category,
        Mock<ITransactionRepository> transactions, Mock<IUnitOfWork> unitOfWork) =>
        new(CurrentUser(userId).Object, AccountRepository(userId, account).Object,
            CategoryRepository(userId, category).Object, transactions.Object, unitOfWork.Object);
}
