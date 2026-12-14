using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.DbContext;
using WalletFlow.Infrastructure.Persistence.Repositories;
using WalletFlow.Infrastructure.Persistence.Repositories.Authentication;
using WalletFlow.Infrastructure.Persistence.Seed;

namespace WalletFlow.UnitTests.Infrastructure;

public sealed class RepositoryBehaviorTests
{
    [Fact]
    public async Task GenericRepositorySupportsLookupAddUpdateAndDelete()
    {
        await using var database = await CreateDatabaseAsync();
        var user = NewUser("generic@example.com");
        var account = Account.Create(user, "Original", AccountType.Wallet, 5m);
        var repository = new Repository<Account>(database.Context);
        await repository.AddAsync(account, CancellationToken.None);
        await database.Context.SaveChangesAsync();

        Assert.Equal(account.Id, (await repository.GetByIdAsync(account.Id, CancellationToken.None))!.Id);
        Assert.Single(await repository.GetAllAsync(CancellationToken.None));

        account.Update("Changed", AccountType.Checking);
        repository.Update(account);
        await database.Context.SaveChangesAsync();
        Assert.Equal("Changed", (await repository.GetByIdAsync(account.Id, CancellationToken.None))!.Name);

        repository.Delete(account);
        await database.Context.SaveChangesAsync();
        Assert.Empty(await repository.GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task AccountAndCategoryRepositoriesEnforceOwnershipAndAvailability()
    {
        await using var database = await CreateDatabaseAsync();
        var owner = NewUser("owner-repos@example.com");
        var other = NewUser("other-repos@example.com");
        var ownerAccount = Account.Create(owner, "Owner", AccountType.Checking, 0m);
        var inactiveAccount = Account.Create(owner, "Inactive", AccountType.Wallet, 0m);
        inactiveAccount.Deactivate();
        var foreignAccount = Account.Create(other, "Foreign", AccountType.Savings, 0m);
        var systemCategory = Category.CreateSystem("repository-system", "System", TransactionType.Expense);
        var ownerCategory = Category.CreatePersonalized(owner.Id, "Owner category", TransactionType.Expense, null);
        var inactiveCategory = Category.CreatePersonalized(owner.Id, "Inactive category", TransactionType.Expense, null);
        inactiveCategory.Deactivate();
        var foreignCategory = Category.CreatePersonalized(other.Id, "Foreign category", TransactionType.Expense, null);
        database.Context.AddRange(owner, other, ownerAccount, inactiveAccount, foreignAccount,
            systemCategory, ownerCategory, inactiveCategory, foreignCategory);
        await database.Context.SaveChangesAsync();

        var accountRepository = new AccountRepository(database.Context);
        var ownerAccounts = await accountRepository.GetByUserIdAsync(owner.Id, CancellationToken.None);
        Assert.Equal(2, ownerAccounts.Count);
        Assert.Equal(ownerAccount.Id, (await accountRepository.GetOwnedAsync(ownerAccount.Id, owner.Id, CancellationToken.None))!.Id);
        Assert.Null(await accountRepository.GetOwnedAsync(foreignAccount.Id, owner.Id, CancellationToken.None));

        var categoryRepository = new CategoryRepository(database.Context);
        var ownerCategories = await categoryRepository.GetByUserIdAsync(owner.Id, CancellationToken.None);
        Assert.Equal(2, ownerCategories.Count);
        var available = await categoryRepository.GetAvailableAsync(owner.Id, CancellationToken.None);
        Assert.Contains(available, item => item.Id == systemCategory.Id);
        Assert.Contains(available, item => item.Id == ownerCategory.Id);
        Assert.DoesNotContain(available, item => item.Id == inactiveCategory.Id || item.Id == foreignCategory.Id);
        Assert.Equal(systemCategory.Id,
            (await categoryRepository.GetAvailableByIdAsync(systemCategory.Id, owner.Id, CancellationToken.None))!.Id);
        Assert.Null(await categoryRepository.GetAvailableByIdAsync(foreignCategory.Id, owner.Id, CancellationToken.None));
        Assert.Equal(ownerCategory.Id,
            (await categoryRepository.GetOwnedAsync(ownerCategory.Id, owner.Id, CancellationToken.None))!.Id);
        Assert.Null(await categoryRepository.GetOwnedAsync(systemCategory.Id, owner.Id, CancellationToken.None));
        Assert.Equal(systemCategory.Id,
            (await categoryRepository.GetByCodeAsync(systemCategory.Code, CancellationToken.None))!.Id);
    }

    [Fact]
    public async Task TransactionRepositoryFiltersSoftDeletedRowsAndPaginatesMatchingTransactions()
    {
        await using var database = await CreateDatabaseAsync();
        var owner = NewUser("tx-owner@example.com");
        var other = NewUser("tx-other@example.com");
        var ownerAccount = Account.Create(owner, "Owner", AccountType.Checking, 0m);
        var otherAccount = Account.Create(other, "Other", AccountType.Checking, 0m);
        var expenseCategory = Category.CreatePersonalized(owner.Id, "Expenses", TransactionType.Expense, null);
        var incomeCategory = Category.CreatePersonalized(owner.Id, "Income", TransactionType.Income, null);
        var group = TransactionGroup.Create(owner.Id, "Group", null, null, null);
        var firstDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var first = Transaction.Create("First", null, 10m, TransactionType.Expense, firstDate,
            owner.Id, ownerAccount.Id, expenseCategory.Id, false, group.Id);
        var second = Transaction.Create("Second", null, 20m, TransactionType.Expense, firstDate.AddDays(1),
            owner.Id, ownerAccount.Id, expenseCategory.Id, false, group.Id);
        var deleted = Transaction.Create("Deleted", null, 30m, TransactionType.Expense, firstDate,
            owner.Id, ownerAccount.Id, expenseCategory.Id, false, group.Id);
        deleted.Delete();
        var foreignCategory = Category.CreatePersonalized(other.Id, "Foreign", TransactionType.Expense, null);
        var foreign = Transaction.Create("Foreign", null, 40m, TransactionType.Expense, firstDate,
            other.Id, otherAccount.Id, foreignCategory.Id);
        var wrongType = Transaction.Create("Income", null, 50m, TransactionType.Income, firstDate.AddDays(-1),
            owner.Id, ownerAccount.Id, incomeCategory.Id);
        database.Context.AddRange(owner, other, ownerAccount, otherAccount, expenseCategory,
            incomeCategory, foreignCategory, group, first, second, deleted, foreign, wrongType);
        await database.Context.SaveChangesAsync();
        var repository = new TransactionRepository(database.Context);

        Assert.Equal(first.Id, (await repository.GetOwnedAsync(first.Id, owner.Id, CancellationToken.None))!.Id);
        Assert.Null(await repository.GetOwnedAsync(foreign.Id, owner.Id, CancellationToken.None));
        Assert.Null(await repository.GetOwnedAsync(deleted.Id, owner.Id, CancellationToken.None));
        Assert.Equal(2, (await repository.GetForUserAsync(owner.Id, firstDate, firstDate.AddDays(2),
            CancellationToken.None)).Count);

        var page = await repository.GetPageAsync(owner.Id,
            new TransactionQuery(firstDate, firstDate.AddDays(2), TransactionType.Expense, expenseCategory.Id,
                ownerAccount.Id, group.Id, Page: 2, PageSize: 1), CancellationToken.None);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal("First", Assert.Single(page.Items).Title);
        var grouped = await repository.GetByGroupAsync(group.Id, owner.Id, CancellationToken.None);
        Assert.Equal(2, grouped.Count);
        Assert.Equal("Second", grouped[0].Title);
        Assert.Equal("First", grouped[1].Title);
        Assert.True(await repository.HasCategoryTransactionsAsync(expenseCategory.Id, CancellationToken.None));
        Assert.False(await repository.HasCategoryTransactionsAsync(Guid.NewGuid(), CancellationToken.None));

        var allFiltersEmpty = await repository.GetPageAsync(owner.Id,
            new TransactionQuery(null, null, null, null, null, null, Page: 1, PageSize: 20), CancellationToken.None);
        Assert.Equal(3, allFiltersEmpty.TotalCount);
    }

    [Fact]
    public async Task GroupAndUserRepositoriesReturnOnlyTheRequestedOwnerAndActiveGroups()
    {
        await using var database = await CreateDatabaseAsync();
        var owner = NewUser("repository-user@example.com");
        var other = NewUser("repository-other@example.com");
        var active = TransactionGroup.Create(owner.Id, "Active", null, null, null);
        var inactive = TransactionGroup.Create(owner.Id, "Inactive", null, null, null);
        inactive.Deactivate();
        var foreignGroup = TransactionGroup.Create(other.Id, "Foreign", null, null, null);
        database.Context.AddRange(owner, other, active, inactive, foreignGroup);
        await database.Context.SaveChangesAsync();

        var groups = new TransactionGroupRepository(database.Context);
        var ownerGroups = await groups.GetByUserIdAsync(owner.Id, CancellationToken.None);
        Assert.Equal(active.Id, Assert.Single(ownerGroups).Id);
        Assert.Equal(inactive.Id, (await groups.GetOwnedAsync(inactive.Id, owner.Id, CancellationToken.None))!.Id);
        Assert.Null(await groups.GetOwnedAsync(foreignGroup.Id, owner.Id, CancellationToken.None));

        var users = new UserRepository(database.Context);
        Assert.Equal(owner.Id, (await users.GetByEmailAsync(Email.Create("repository-user@example.com"),
            CancellationToken.None))!.Id);
        Assert.Null(await users.GetByEmailAsync(Email.Create("missing@example.com"), CancellationToken.None));
    }

    [Fact]
    public async Task UnitOfWorkCommitsAndLeavesNonMySqlConstraintErrorsUntranslated()
    {
        await using var database = await CreateDatabaseAsync();
        var unitOfWork = new UnitOfWork(database.Context);
        database.Context.Users.Add(NewUser("duplicate-repository@example.com"));
        await unitOfWork.CommitAsync(CancellationToken.None);
        database.Context.Users.Add(NewUser("duplicate-repository@example.com"));

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => unitOfWork.CommitAsync(CancellationToken.None));

        Assert.IsNotType<DomainException>(exception);
    }

    [Fact]
    public async Task CategorySeedIsIdempotentAndPreservesParentRelationships()
    {
        await using var database = await CreateDatabaseAsync();

        await CategorySeed.SeedAsync(database.Context);
        var initialCount = await database.Context.Categories.CountAsync();
        await CategorySeed.SeedAsync(database.Context);

        Assert.Equal(43, initialCount);
        Assert.Equal(initialCount, await database.Context.Categories.CountAsync());
        var root = await database.Context.Categories.SingleAsync(category => category.Code == "food");
        var child = await database.Context.Categories.SingleAsync(category => category.Code == "food-restaurants");
        Assert.True(root.IsSystem);
        Assert.Null(root.ParentCategoryId);
        Assert.Equal(root.Id, child.ParentCategoryId);
    }

    [Fact]
    public void PasswordHasher_VerifiesCorrectPasswordAndRejectsIncorrectPassword()
    {
        var hasher = new PasswordHasher();
        var encoded = hasher.Hash("strong-password");

        Assert.NotEqual("strong-password", encoded);
        Assert.True(hasher.Verify("strong-password", PasswordHash.Create(encoded)));
        Assert.False(hasher.Verify("wrong-password", PasswordHash.Create(encoded)));
    }

    private static User NewUser(string email) =>
        User.Create(email.Split('@')[0], Email.Create(email), PasswordHash.Create("hash"));

    private static async Task<DatabaseFixture> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return new DatabaseFixture(connection, context);
    }

    private sealed class DatabaseFixture(SqliteConnection connection, AppDbContext context) : IAsyncDisposable
    {
        public AppDbContext Context { get; } = context;

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
