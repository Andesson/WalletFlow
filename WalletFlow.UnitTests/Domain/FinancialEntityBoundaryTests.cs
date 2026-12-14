using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class FinancialEntityBoundaryTests
{
    [Fact]
    public void Account_CreateRejectsNullUserAndInvalidNamesAndTypes()
    {
        var nullUser = Assert.Throws<DomainException>(() => Account.Create(null!, "Cash", AccountType.Wallet, 0m));
        var blankName = Assert.Throws<DomainException>(() => Account.Create(CreateUser(), "  ", AccountType.Wallet, 0m));
        var longName = Assert.Throws<DomainException>(() => Account.Create(CreateUser(), new string('a', 101), AccountType.Wallet, 0m));
        var invalidType = Assert.Throws<DomainException>(() => Account.Create(CreateUser(), "Cash", (AccountType)99, 0m));

        Assert.Same(FinancialErrors.InvalidUser, nullUser.Error);
        Assert.Same(FinancialErrors.InvalidAccountName, blankName.Error);
        Assert.Same(FinancialErrors.InvalidAccountName, longName.Error);
        Assert.Same(FinancialErrors.InvalidAccountType, invalidType.Error);
    }

    [Theory]
    [InlineData(10000000000000000.00)]
    [InlineData(0.001)]
    public void Account_CreateRejectsBalancesOutsideSupportedPrecisionOrRange(decimal balance)
    {
        var exception = Assert.Throws<DomainException>(() => Account.Create(CreateUser(), "Cash", AccountType.Wallet, balance));

        Assert.Same(FinancialErrors.InvalidOpeningBalance, exception.Error);
    }

    [Fact]
    public void Account_UpdateRejectsInvalidMetadataWithoutChangingExistingValues()
    {
        var account = Account.Create(CreateUser(), "Cash", AccountType.Wallet, 12m);

        var exception = Assert.Throws<DomainException>(() => account.Update(" ", AccountType.Checking));

        Assert.Same(FinancialErrors.InvalidAccountName, exception.Error);
        Assert.Equal("Cash", account.Name);
        Assert.Equal(AccountType.Wallet, account.Type);
    }

    [Fact]
    public void CategoryCreationRejectsInvalidOwnerParentNameAndType()
    {
        var emptyUser = Assert.Throws<DomainException>(() => Category.CreatePersonalized(Guid.Empty, "Food", TransactionType.Expense, null));
        var emptyParent = Assert.Throws<DomainException>(() => Category.CreatePersonalized(Guid.NewGuid(), "Food", TransactionType.Expense, Guid.Empty));
        var blankName = Assert.Throws<DomainException>(() => Category.Create(Guid.NewGuid(), " ", TransactionType.Expense));
        var invalidType = Assert.Throws<DomainException>(() => Category.Create(Guid.NewGuid(), "Food", (TransactionType)99));

        Assert.Same(FinancialErrors.InvalidUser, emptyUser.Error);
        Assert.Same(FinancialErrors.InvalidCategoryParent, emptyParent.Error);
        Assert.Same(FinancialErrors.InvalidCategoryName, blankName.Error);
        Assert.Same(FinancialErrors.InvalidTransactionType, invalidType.Error);
    }

    [Fact]
    public void SystemCategoryRejectsInvalidCodeAndCannotBeDeactivated()
    {
        var blankCode = Assert.Throws<DomainException>(() => Category.CreateSystem("  ", "Global", TransactionType.Expense));
        var longCode = Assert.Throws<DomainException>(() => Category.CreateSystem(new string('c', 101), "Global", TransactionType.Expense));
        var category = Category.CreateSystem("global", "Global", TransactionType.Expense);

        var deactivate = Assert.Throws<DomainException>(() => category.Deactivate());

        Assert.Same(FinancialErrors.InvalidCategoryCode, blankCode.Error);
        Assert.Same(FinancialErrors.InvalidCategoryCode, longCode.Error);
        Assert.Same(FinancialErrors.CategoryGlobalMutation, deactivate.Error);
        Assert.True(category.IsActive);
    }

    [Fact]
    public void PersonalCategoryCanBeDeactivatedButRejectsOverlongName()
    {
        var category = Category.Create(Guid.NewGuid(), "Food", TransactionType.Expense);
        var exception = Assert.Throws<DomainException>(() => category.Update(new string('c', 101), TransactionType.Expense));

        Assert.Same(FinancialErrors.InvalidCategoryName, exception.Error);
        category.Deactivate();
        Assert.False(category.IsActive);
    }

    [Fact]
    public void TransactionCreateRejectsMissingDateInvalidReferencesTypeAndDescription()
    {
        var userId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var dateRequired = Assert.Throws<DomainException>(() => Transaction.Create("Expense", null, 1m,
            TransactionType.Expense, default, userId, accountId, categoryId));
        var missingUser = Assert.Throws<DomainException>(() => Transaction.Create("Expense", null, 1m,
            TransactionType.Expense, DateTime.UtcNow, Guid.Empty, accountId, categoryId));
        var missingCategory = Assert.Throws<DomainException>(() => Transaction.Create("Expense", null, 1m,
            TransactionType.Expense, DateTime.UtcNow, userId, accountId, Guid.Empty));
        var invalidType = Assert.Throws<DomainException>(() => Transaction.Create("Expense", null, 1m,
            (TransactionType)99, DateTime.UtcNow, userId, accountId, categoryId));
        var longDescription = Assert.Throws<DomainException>(() => Transaction.Create("Expense", new string('d', 501), 1m,
            TransactionType.Expense, DateTime.UtcNow, userId, accountId, categoryId));

        Assert.Same(TransactionErrors.DateRequired, dateRequired.Error);
        Assert.Same(FinancialErrors.InvalidTransactionReferences, missingUser.Error);
        Assert.Same(FinancialErrors.InvalidTransactionReferences, missingCategory.Error);
        Assert.Same(FinancialErrors.InvalidTransactionType, invalidType.Error);
        Assert.Same(FinancialErrors.InvalidTransactionDescription, longDescription.Error);
    }

    [Theory]
    [InlineData(10000000000000000.00)]
    [InlineData(1.001)]
    public void TransactionCreateRejectsAmountsOutsideSupportedRangeOrPrecision(decimal amount)
    {
        var exception = Assert.Throws<DomainException>(() => Transaction.Create("Expense", null, amount,
            TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));

        Assert.Same(FinancialErrors.InvalidTransactionAmount, exception.Error);
    }

    [Fact]
    public void TransactionCreateRejectsBlankAndOverlongTitles()
    {
        var blankTitle = Assert.Throws<DomainException>(() => Transaction.Create(" ", null, 1m,
            TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));
        var longTitle = Assert.Throws<DomainException>(() => Transaction.Create(new string('t', 151), null, 1m,
            TransactionType.Expense, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));

        Assert.Same(FinancialErrors.InvalidTransactionTitle, blankTitle.Error);
        Assert.Same(FinancialErrors.InvalidTransactionTitle, longTitle.Error);
    }

    [Fact]
    public void TransactionGroupRejectsInvalidOwnerPeriodNameAndDescription()
    {
        var start = DateTime.UtcNow;
        var emptyOwner = Assert.Throws<DomainException>(() => TransactionGroup.Create(Guid.Empty, "Trip", null, null, null));
        var blankName = Assert.Throws<DomainException>(() => TransactionGroup.Create(Guid.NewGuid(), " ", null, null, null));
        var longDescription = Assert.Throws<DomainException>(() => TransactionGroup.Create(Guid.NewGuid(), "Trip", new string('d', 501), null, null));
        var invalidPeriod = Assert.Throws<DomainException>(() => TransactionGroup.Create(Guid.NewGuid(), "Trip", null, start, start.AddTicks(-1)));

        Assert.Same(FinancialErrors.InvalidUser, emptyOwner.Error);
        Assert.Same(FinancialErrors.InvalidTransactionGroupName, blankName.Error);
        Assert.Same(FinancialErrors.InvalidTransactionGroupDescription, longDescription.Error);
        Assert.Same(FinancialErrors.TransactionGroupInvalidPeriod, invalidPeriod.Error);
    }

    [Fact]
    public void DeactivatedTransactionGroupCannotBeUpdated()
    {
        var group = TransactionGroup.Create(Guid.NewGuid(), "Trip", null, null, null);
        group.Deactivate();

        var exception = Assert.Throws<DomainException>(() => group.Update("Renamed", null, null, null));

        Assert.Same(FinancialErrors.TransactionGroupInactive, exception.Error);
        Assert.Equal("Trip", group.Name);
    }

    private static User CreateUser() => User.Create("Alice",
        Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
