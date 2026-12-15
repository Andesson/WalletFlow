using Moq;
using WalletFlow.Application.Features.Accounts;
using WalletFlow.Application.Features.Categories;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class AccountCategoryHandlerBehaviorTests
{
    [Fact]
    public async Task GetAccounts_ReturnsOnlyActiveAccountsWithTransactionAdjustedBalances()
    {
        var user = CreateUser();
        var active = Account.Create(user, "Main", AccountType.Checking, 100m);
        var inactive = Account.Create(user, "Old", AccountType.Wallet, 5m);
        inactive.Deactivate();
        var expense = Transaction.Create("Food", null, 25m, TransactionType.Expense, DateTime.UtcNow,
            user.Id, active.Id, Guid.NewGuid());
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetByUserIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { active, inactive });
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetForUserAsync(user.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { expense });
        var handler = new GetAccountsHandler(CurrentUser(user.Id).Object, accounts.Object, transactions.Object);

        var result = Assert.Single(await handler.Handle(new GetAccountsQuery(), CancellationToken.None));

        Assert.Equal(active.Id, result.Id);
        Assert.Equal(75m, result.Balance);
    }

    [Fact]
    public async Task GetAccount_WhenMissing_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var handler = new GetAccountHandler(CurrentUser(userId).Object, accounts.Object, transactions.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetAccountQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountNotExists, exception.Error);
    }

    [Fact]
    public async Task UpdateInactiveAccount_ThrowsWithoutCommit()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Old", AccountType.Wallet, 0m);
        account.Deactivate();
        var accounts = OwnedAccount(user.Id, account);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateAccountHandler(CurrentUser(user.Id).Object, accounts.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateAccountCommand(account.Id, "New", (int)AccountType.Checking), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountInactive, exception.Error);
        Assert.Equal("Old", account.Name);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAccount_ChangesMetadataAndReturnsCalculatedBalance()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Old", AccountType.Wallet, 100m);
        var accounts = OwnedAccount(user.Id, account);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetForUserAsync(user.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[Transaction.Create("Expense", null, 10m,
                TransactionType.Expense, DateTime.UtcNow, user.Id, account.Id, Guid.NewGuid())]);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateAccountHandler(CurrentUser(user.Id).Object, accounts.Object,
            transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(
            new UpdateAccountCommand(account.Id, "Updated", (int)AccountType.Checking), CancellationToken.None);

        Assert.Equal("Updated", account.Name);
        Assert.Equal(AccountType.Checking, account.Type);
        Assert.Equal(90m, response.Balance);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task DeleteAccount_DeactivatesOwnedAccountAndCommits()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Main", AccountType.Wallet, 0m);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteAccountHandler(CurrentUser(user.Id).Object, OwnedAccount(user.Id, account).Object,
            unitOfWork.Object);

        await handler.Handle(new DeleteAccountCommand(account.Id), CancellationToken.None);

        Assert.False(account.IsActive);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task GetAccountBalance_CombinesOpeningBalanceAndEntries()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Main", AccountType.Checking, 20m);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetForUserAsync(user.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[Transaction.Create("Pay", null, 100m,
                TransactionType.Income, DateTime.UtcNow, user.Id, account.Id, Guid.NewGuid())]);
        var handler = new GetAccountBalanceHandler(CurrentUser(user.Id).Object,
            OwnedAccount(user.Id, account).Object, transactions.Object);

        var balance = await handler.Handle(new GetAccountBalanceQuery(account.Id), CancellationToken.None);

        Assert.Equal(account.Id, balance.AccountId);
        Assert.Equal(120m, balance.Balance);
    }

    [Fact]
    public async Task CreateAccount_WhenUserDoesNotExist_StopsBeforePersistence()
    {
        var userId = Guid.NewGuid();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateAccountHandler(CurrentUser(userId).Object, users.Object, accounts.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateAccountCommand("Wallet", (int)AccountType.Wallet, 0m), CancellationToken.None));

        Assert.Same(UserErrors.NotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateCategory_RejectsMissingParent()
    {
        var userId = Guid.NewGuid();
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateCategoryHandler(CurrentUser(userId).Object, categories.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateCategoryCommand("Child", (int)TransactionType.Expense, Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
    }

    [Fact]
    public async Task CreateCategory_RejectsParentWithDifferentTransactionType()
    {
        var userId = Guid.NewGuid();
        var parent = Category.CreatePersonalized(userId, "Income", TransactionType.Income, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(parent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parent);
        var handler = new CreateCategoryHandler(CurrentUser(userId).Object, categories.Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateCategoryCommand("Child", (int)TransactionType.Expense, parent.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryTypeMismatch, exception.Error);
    }

    [Fact]
    public async Task GetCategories_MapsAvailableCategories()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { category });
        var handler = new GetCategoriesHandler(CurrentUser(userId).Object, categories.Object);

        var result = Assert.Single(await handler.Handle(new GetCategoriesQuery(), CancellationToken.None));

        Assert.Equal(category.Id, result.Id);
        Assert.Equal(category.Code, result.Code);
        Assert.Equal(userId, result.UserId);
    }

    [Fact]
    public async Task GetCategory_WhenMissing_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var handler = new GetCategoryHandler(CurrentUser(userId).Object, categories.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetCategoryQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
    }

    [Fact]
    public async Task UpdateCategory_ChangesOwnedCategoryAndCommits()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Old", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var response = await handler.Handle(new UpdateCategoryCommand(category.Id, "New",
            (int)TransactionType.Expense), CancellationToken.None);

        Assert.Equal("New", category.Name);
        Assert.Equal(TransactionType.Expense, response.Type);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateCategory_RejectsChangingTypeWhenTransactionsExist()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Salary", TransactionType.Income, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.HasCategoryTransactionsAsync(category.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            transactions.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateCategoryCommand(category.Id, "Expenses", (int)TransactionType.Expense), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryHasTransactions, exception.Error);
        Assert.Equal(TransactionType.Income, category.Type);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCategory_DeactivatesOwnedCategory()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteCategoryHandler(CurrentUser(userId).Object,
            OwnedCategory(userId, category).Object, unitOfWork.Object);

        await handler.Handle(new DeleteCategoryCommand(category.Id), CancellationToken.None);

        Assert.False(category.IsActive);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }

    private static Mock<IAccountRepository> OwnedAccount(Guid userId, Account account)
    {
        var repository = new Mock<IAccountRepository>();
        repository.Setup(item => item.GetOwnedAsync(account.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        return repository;
    }

    private static Mock<ICategoryRepository> OwnedCategory(Guid userId, Category category)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(item => item.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        return repository;
    }
}
