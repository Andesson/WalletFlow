using Moq;
using WalletFlow.Application.Features.Common;
using WalletFlow.Application.Features.Financial;
using WalletFlow.Application.Features.Users;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class UserAndSummaryHandlerTests
{
    [Fact]
    public async Task GetCurrentUser_WhenMissing_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var handler = new GetCurrentUserHandler(CurrentUser(userId).Object, users.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new GetCurrentUserQuery(), CancellationToken.None));

        Assert.Same(UserErrors.NotExists, exception.Error);
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsAuthenticatedProfile()
    {
        var user = CreateUser();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var handler = new GetCurrentUserHandler(CurrentUser(user.Id).Object, users.Object);

        var profile = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        Assert.Equal(user.Id, profile.Id);
        Assert.Equal(user.Name, profile.Name);
        Assert.Equal(user.Email.Value, profile.Email);
    }

    [Fact]
    public async Task UpdateCurrentUser_UpdatesProfileAndCommitsWhenEmailIsAvailable()
    {
        var user = CreateUser();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        users.Setup(repository => repository.GetByEmailAsync(It.Is<Email>(email => email.Value == "new@example.com"),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCurrentUserHandler(CurrentUser(user.Id).Object, users.Object, unitOfWork.Object);

        var profile = await handler.Handle(new UpdateCurrentUserCommand("  New Name  ", "new@example.com"), CancellationToken.None);

        Assert.Equal("New Name", user.Name);
        Assert.Equal("new@example.com", user.Email.Value);
        Assert.Equal(user.Id, profile.Id);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateCurrentUser_RejectsEmailOwnedByAnotherUser()
    {
        var user = CreateUser();
        var other = User.Create("Other", Email.Create("taken@example.com"), PasswordHash.Create("hash"));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        users.Setup(repository => repository.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(other);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCurrentUserHandler(CurrentUser(user.Id).Object, users.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateCurrentUserCommand("Alice", "taken@example.com"), CancellationToken.None));

        Assert.Same(UserErrors.EmailAlreadyExists, exception.Error);
        Assert.Equal("alice@example.com", user.Email.Value);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task FinancialSummary_RejectsReversedPeriodBeforeCallingRepositories()
    {
        var transactions = new Mock<ITransactionRepository>(MockBehavior.Strict);
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var handler = new FinancialSummaryHandler(Mock.Of<ICurrentUserService>(), accounts.Object, transactions.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new FinancialSummaryQuery(new DateTime(2026, 12, 2), new DateTime(2026, 12, 1)), CancellationToken.None));

        Assert.Same(FinancialErrors.InvalidPeriod, exception.Error);
    }

    [Fact]
    public async Task CategoryExpenseSummary_ReturnsGroupedExpensesForAuthenticatedUser()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Food", TransactionType.Expense, null);
        var accountId = Guid.NewGuid();
        var expenseOne = Transaction.Create("Groceries", null, 30m, TransactionType.Expense, DateTime.UtcNow,
            userId, accountId, category.Id);
        var expenseTwo = Transaction.Create("Lunch", null, 20m, TransactionType.Expense, DateTime.UtcNow,
            userId, accountId, category.Id);
        var income = Transaction.Create("Refund", null, 15m, TransactionType.Income, DateTime.UtcNow,
            userId, accountId, category.Id);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.GetForUserAsync(userId, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Transaction>)[expenseOne, income, expenseTwo]);
        var handler = new CategoryExpenseSummaryHandler(CurrentUser(userId).Object, transactions.Object);

        var item = Assert.Single(await handler.Handle(new CategoryExpenseSummaryQuery(null, null), CancellationToken.None));

        Assert.Equal(category.Id, item.CategoryId);
        Assert.Equal("Sem categoria", item.CategoryName);
        Assert.Equal(50m, item.Total);
    }

    [Fact]
    public async Task Dashboard_UsesPeriodForMonthlyTotalsAndAllEntriesForAccountBalance()
    {
        var userId = Guid.NewGuid();
        var user = CreateUser();
        var account = Account.Create(user, "Main", AccountType.Checking, 100m);
        var periodEntry = Transaction.Create("Salary", null, 50m, TransactionType.Income,
            new DateTime(2026, 12, 3), userId, account.Id, Guid.NewGuid());
        var allEntries = new[]
        {
            periodEntry,
            Transaction.Create("Old purchase", null, 20m, TransactionType.Expense,
                new DateTime(2026, 11, 3), userId, account.Id, Guid.NewGuid())
        };
        var transactions = new Mock<ITransactionRepository>();
        transactions.SetupSequence(repository => repository.GetForUserAsync(userId, It.IsAny<DateTime?>(),
                It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { periodEntry })
            .ReturnsAsync(allEntries);
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(repository => repository.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { account });
        var handler = new DashboardHandler(CurrentUser(userId).Object, accounts.Object, transactions.Object);

        var dashboard = await handler.Handle(new DashboardQuery(null, null), CancellationToken.None);

        Assert.Equal(50m, dashboard.Summary.Income);
        Assert.Equal(130m, dashboard.Summary.ConsolidatedBalance);
        var month = Assert.Single(dashboard.Monthly);
        Assert.Equal(2026, month.Year);
        Assert.Equal(12, month.Month);
        Assert.Equal(50m, month.Income);
        Assert.Equal(0m, month.Expenses);
    }

    [Theory]
    [InlineData(1, AccountType.Wallet)]
    [InlineData(2, AccountType.Checking)]
    [InlineData(3, AccountType.Savings)]
    public void ParseAccountType_ReturnsDefinedType(int value, AccountType expected) =>
        Assert.Equal(expected, FinancialTypeParser.ParseAccountType(value));

    [Fact]
    public void ParseAccountType_RejectsUndefinedValueWithDomainError()
    {
        var exception = Assert.Throws<DomainException>(() => FinancialTypeParser.ParseAccountType(int.MaxValue));

        Assert.Same(FinancialErrors.InvalidAccountType, exception.Error);
    }

    [Theory]
    [InlineData(1, TransactionType.Income)]
    [InlineData(2, TransactionType.Expense)]
    public void ParseTransactionType_ReturnsDefinedType(int value, TransactionType expected) =>
        Assert.Equal(expected, FinancialTypeParser.ParseTransactionType(value));

    [Fact]
    public void ParseTransactionType_RejectsUndefinedValueWithDomainError()
    {
        var exception = Assert.Throws<DomainException>(() => FinancialTypeParser.ParseTransactionType(-1));

        Assert.Same(FinancialErrors.InvalidTransactionType, exception.Error);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }
}
