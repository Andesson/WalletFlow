using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class FinancialEntityTests
{
    [Fact]
    public void Account_CreateValidAccountSetsOpeningBalanceAndActiveState()
    {
        var account = Account.Create(CreateUser(), "  Savings ", AccountType.Savings, 200m);

        Assert.Equal("Savings", account.Name);
        Assert.Equal(200m, account.Balance);
        Assert.True(account.IsActive);
    }

    [Fact]
    public void Account_CreateRejectsNegativeOpeningBalance()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Account.Create(CreateUser(), "Wallet", AccountType.Wallet, -0.01m));

        Assert.Equal("Account.InvalidOpeningBalance", exception.Error.Code);
    }

    [Fact]
    public void Account_CreateRejectsOpeningBalanceWithMoreThanTwoDecimalPlaces()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Account.Create(CreateUser(), "Wallet", AccountType.Wallet, 1.234m));

        Assert.Equal("Account.InvalidOpeningBalance", exception.Error.Code);
    }

    [Fact]
    public void Account_UpdateAndDeactivateChangeOnlyAccountMetadataAndState()
    {
        var account = Account.Create(CreateUser(), "Wallet", AccountType.Wallet, 50m);

        account.Update("Daily", AccountType.Checking);
        account.Deactivate();

        Assert.Equal("Daily", account.Name);
        Assert.Equal(AccountType.Checking, account.Type);
        Assert.Equal(50m, account.Balance);
        Assert.False(account.IsActive);
    }

    [Theory]
    [InlineData(TransactionType.Income)]
    [InlineData(TransactionType.Expense)]
    public void Transaction_CreateStoresTypeAndFinancialData(TransactionType type)
    {
        var date = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        var transaction = Transaction.Create("Salary", "Monthly payment", 42.50m, type,
            date, Guid.NewGuid(), accountId, categoryId, true);

        Assert.Equal(type, transaction.Type);
        Assert.Equal(42.50m, transaction.Amount);
        Assert.Equal(accountId, transaction.AccountId);
        Assert.Equal(categoryId, transaction.CategoryId);
        Assert.True(transaction.IsRecurring);
        Assert.False(transaction.IsDeleted);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Transaction_CreateRejectsNonPositiveAmount(decimal amount)
    {
        var exception = Assert.Throws<DomainException>(() => Transaction.Create(
            "Expense", null, amount, TransactionType.Expense, DateTime.UtcNow,
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));

        Assert.Equal("Transaction.InvalidAmount", exception.Error.Code);
    }

    [Fact]
    public void Transaction_CreateRejectsAmountWithMoreThanTwoDecimalPlaces()
    {
        var exception = Assert.Throws<DomainException>(() => Transaction.Create(
            "Expense", null, 1.234m, TransactionType.Expense, DateTime.UtcNow,
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));

        Assert.Equal("Transaction.InvalidAmount", exception.Error.Code);
    }

    [Fact]
    public void Transaction_CreateRejectsMissingAccountOrCategory()
    {
        var exception = Assert.Throws<DomainException>(() => Transaction.Create(
            "Expense", null, 1m, TransactionType.Expense, DateTime.UtcNow,
            Guid.NewGuid(), Guid.Empty, Guid.NewGuid()));

        Assert.Equal("Transaction.InvalidReferences", exception.Error.Code);
    }

    [Fact]
    public void Transaction_UpdateChangesMutableFieldsAndDeleteIsLogical()
    {
        var transaction = Transaction.Create("Old", "Old description", 10m,
            TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        transaction.Update("New", null, 20m, TransactionType.Income, DateTime.UtcNow,
            accountId, categoryId, true);
        transaction.Delete();

        Assert.Equal("New", transaction.Title);
        Assert.Equal(string.Empty, transaction.Description);
        Assert.Equal(20m, transaction.Amount);
        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Equal(accountId, transaction.AccountId);
        Assert.Equal(categoryId, transaction.CategoryId);
        Assert.True(transaction.IsRecurring);
        Assert.True(transaction.IsDeleted);
    }

    [Fact]
    public void SystemCategory_IsGlobalAndCannotBeUpdated()
    {
        var category = Category.CreateSystem("food-restaurants", "Restaurantes", TransactionType.Expense);

        Assert.True(category.IsSystem);
        Assert.Null(category.UserId);
        Assert.False(string.IsNullOrWhiteSpace(category.Code));
        Assert.Throws<DomainException>(() => category.Update("Changed", TransactionType.Expense));
    }

    [Fact]
    public void PersonalCategory_CanHaveParentAndRejectsSelfParent()
    {
        var userId = Guid.NewGuid();
        var parent = Category.CreatePersonalized(userId, "Alimentação", TransactionType.Expense, null);
        var child = Category.CreatePersonalized(userId, "Restaurantes", TransactionType.Expense, parent.Id);

        Assert.Equal(parent.Id, child.ParentCategoryId);
        Assert.Equal(userId, child.UserId);

        var exception = Assert.Throws<DomainException>(() => child.Update("Restaurantes", TransactionType.Expense, child.Id));

        Assert.Same(FinancialErrors.CategorySelfReference, exception.Error);
    }

    [Fact]
    public void Transaction_StoresOccurredCreatedAndUpdatedDatesAndGroup()
    {
        var occurredAt = new DateTime(2025, 1, 2, 10, 0, 0, DateTimeKind.Utc);
        var groupId = Guid.NewGuid();
        var transaction = Transaction.Create("Uber", null, 30m, TransactionType.Expense,
            occurredAt, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), false, groupId);

        Assert.Equal(occurredAt, transaction.OccurredAt);
        Assert.NotEqual(default, transaction.CreatedAt);
        Assert.NotEqual(default, transaction.UpdatedAt);
        Assert.Equal(groupId, transaction.GroupId);
    }

    [Fact]
    public void TransactionGroup_CreateAndUpdatePreserveUserAndDates()
    {
        var userId = Guid.NewGuid();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddDays(2);
        var group = TransactionGroup.Create(userId, "Viagem", "Final de semana", start, end);

        Assert.Equal(userId, group.UserId);
        Assert.True(group.IsActive);

        group.Update("Business trip", "Work", start.AddDays(1), end.AddDays(1));
        Assert.Equal("Business trip", group.Name);
        Assert.Equal("Work", group.Description);
        Assert.Equal(start.AddDays(1), group.StartDate);
        Assert.Equal(end.AddDays(1), group.EndDate);

        group.Deactivate();
        Assert.False(group.IsActive);
    }

    [Fact]
    public void DomainErrors_ExposeStableCodesAndMessages()
    {
        Assert.Equal("User.EmailAlreadyExists", UserErrors.EmailAlreadyExists.Code);
        Assert.Equal("Já existe um usuário cadastrado com este e-mail.", UserErrors.EmailAlreadyExists.Message);
        Assert.Equal("Transaction.NotExists", TransactionErrors.NotExists.Code);
        Assert.Equal("A transação não existe.", TransactionErrors.NotExists.Message);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
