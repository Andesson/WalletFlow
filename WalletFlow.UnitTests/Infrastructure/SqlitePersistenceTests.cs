using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.DbContext;
using WalletFlow.Infrastructure.Persistence.Repositories;

namespace WalletFlow.UnitTests.Infrastructure;

public sealed class SqlitePersistenceTests
{
    [Fact]
    public async Task PersistsOwnedAccountCategoryAndTransactionRelationships()
    {
        await using var connection = await OpenConnectionAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var user = CreateUser("owner@example.com");
        var account = Account.Create(user, "Primary", AccountType.Checking, 125m);
        var category = Category.Create(user.Id, "Food", TransactionType.Expense);
        var transaction = Transaction.Create("Groceries", "Weekly shop", 35m,
            TransactionType.Expense, DateTime.UtcNow, user.Id, account.Id, category.Id);
        context.AddRange(user, account, category, transaction);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loaded = await context.Transactions
            .Include(item => item.User)
            .Include(item => item.Account)
            .Include(item => item.Category)
            .SingleAsync(item => item.Id == transaction.Id);

        Assert.Equal(user.Id, loaded.UserId);
        Assert.Equal(account.Id, loaded.AccountId);
        Assert.Equal(category.Id, loaded.CategoryId);
        Assert.Equal("Food", loaded.Category!.Name);
        Assert.Equal("Primary", loaded.Account!.Name);
    }

    [Fact]
    public async Task SystemAndPersonalCategoriesPersistWithCompatibleUserForeignKey()
    {
        await using var connection = await OpenConnectionAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var user = CreateUser("category-owner@example.com");
        var systemCategory = Category.CreateSystem("system-test", "Sistema", TransactionType.Expense);
        var personalCategory = Category.CreatePersonalized(user.Id, "Personalizada", TransactionType.Expense, null);
        context.AddRange(user, systemCategory, personalCategory);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loadedSystem = await context.Categories.SingleAsync(category => category.Id == systemCategory.Id);
        var loadedPersonal = await context.Categories.SingleAsync(category => category.Id == personalCategory.Id);
        Assert.True(loadedSystem.IsSystem);
        Assert.Null(loadedSystem.UserId);
        Assert.False(loadedPersonal.IsSystem);
        Assert.Equal(user.Id, loadedPersonal.UserId);
    }

    [Fact]
    public async Task PersistsTransactionGroupAndAssociatesOwnedTransaction()
    {
        await using var connection = await OpenConnectionAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var user = CreateUser("group-owner@example.com");
        var account = Account.Create(user, "Wallet", AccountType.Wallet, 0m);
        var category = Category.Create(user.Id, "Transport", TransactionType.Expense);
        var group = TransactionGroup.Create(user.Id, "Passeio", null, null, null);
        var transaction = Transaction.Create("Uber", null, 30m, TransactionType.Expense,
            DateTime.UtcNow, user.Id, account.Id, category.Id, false, group.Id);
        context.AddRange(user, account, category, group, transaction);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loaded = await context.Transactions
            .Include(item => item.Category)
            .SingleAsync(item => item.Id == transaction.Id);
        Assert.Equal(group.Id, loaded.GroupId);
        Assert.Equal(user.Id, loaded.UserId);
    }

    [Fact]
    public async Task UserEmailUniqueIndexRejectsDuplicateEmail()
    {
        await using var connection = await OpenConnectionAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.Users.Add(CreateUser("duplicate@example.com"));
        await context.SaveChangesAsync();
        context.Users.Add(CreateUser("duplicate@example.com"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task TransactionRepositoryFiltersByOwnerAndPeriodAndUsesUnitOfWork()
    {
        await using var connection = await OpenConnectionAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var owner = CreateUser("owner@example.com");
        var other = CreateUser("other@example.com");
        var ownerAccount = Account.Create(owner, "Owner account", AccountType.Wallet, 0m);
        var otherAccount = Account.Create(other, "Other account", AccountType.Wallet, 0m);
        var category = Category.Create(owner.Id, "Income", TransactionType.Income);
        var otherCategory = Category.Create(other.Id, "Income", TransactionType.Income);
        var start = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        context.AddRange(owner, other, ownerAccount, otherAccount, category, otherCategory,
            Transaction.Create("First", null, 10m, TransactionType.Income, start, owner.Id, ownerAccount.Id, category.Id),
            Transaction.Create("Second", null, 20m, TransactionType.Income, start.AddDays(1), owner.Id, ownerAccount.Id, category.Id),
            Transaction.Create("Foreign", null, 50m, TransactionType.Income, start, other.Id, otherAccount.Id, otherCategory.Id));
        var unitOfWork = new UnitOfWork(context);
        await unitOfWork.CommitAsync(CancellationToken.None);

        var repository = new TransactionRepository(context);
        var page = await repository.GetPageAsync(owner.Id,
            new TransactionQuery(start, start, TransactionType.Income, category.Id, ownerAccount.Id, 1, 10),
            CancellationToken.None);

        Assert.Equal(1, page.TotalCount);
        Assert.Equal("First", Assert.Single(page.Items).Title);
    }

    [Fact]
    public void EfModelMapsUniqueEmailIndexAndRequiredOwnershipRelationships()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        using var context = new AppDbContext(options);
        var model = context.Model;
        var emailIndex = model.GetEntityTypes().SelectMany(entityType => entityType.GetIndexes())
            .Single(index => index.IsUnique && index.GetDatabaseName() == "IX_Users_Email");
        var accountEntity = model.FindEntityType(typeof(Account))!;
        var accountUserForeignKey = accountEntity.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(User));

        Assert.True(emailIndex.IsUnique);
        Assert.True(accountUserForeignKey.IsRequired);
        Assert.Equal(typeof(Guid), model.FindEntityType(typeof(Transaction))!
            .FindProperty(nameof(Transaction.UserId))!.ClrType);
    }

    private static async Task<SqliteConnection> OpenConnectionAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        return connection;
    }

    private static User CreateUser(string email) =>
        User.Create(email.Split('@')[0], Email.Create(email), PasswordHash.Create("bcrypt-hash"));
}
