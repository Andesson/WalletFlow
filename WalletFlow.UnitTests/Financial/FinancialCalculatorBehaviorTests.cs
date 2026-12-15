using WalletFlow.Application.Features.Financial;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Financial;

public sealed class FinancialCalculatorBehaviorTests
{
    [Fact]
    public void Monthly_GroupsByOccurrenceMonthAndOrdersChronologically()
    {
        var userId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var transactions = new[]
        {
            Entry("December expense", 20m, TransactionType.Expense, new DateTime(2026, 12, 1), userId, accountId, categoryId),
            Entry("January income", 100m, TransactionType.Income, new DateTime(2027, 1, 1), userId, accountId, categoryId),
            Entry("December income", 60m, TransactionType.Income, new DateTime(2026, 12, 5), userId, accountId, categoryId)
        };

        var result = FinancialCalculator.Monthly(transactions);

        Assert.Equal(2, result.Count);
        Assert.Equal((2026, 12, 60m, 20m, 40m),
            (result[0].Year, result[0].Month, result[0].Income, result[0].Expenses, result[0].Balance));
        Assert.Equal((2027, 1, 100m, 0m, 100m),
            (result[1].Year, result[1].Month, result[1].Income, result[1].Expenses, result[1].Balance));
    }

    [Fact]
    public void ExpensesByCategory_OrdersTotalsAndGroupsUnassignedCategory()
    {
        var userId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var unassignedCategoryId = Guid.NewGuid();
        var otherCategoryId = Guid.NewGuid();
        var transactions = new[]
        {
            Entry("Unassigned one", 10m, TransactionType.Expense, DateTime.UtcNow, userId, accountId, unassignedCategoryId),
            Entry("Income", 500m, TransactionType.Income, DateTime.UtcNow, userId, accountId, Guid.NewGuid()),
            Entry("Unassigned two", 15m, TransactionType.Expense, DateTime.UtcNow, userId, accountId, unassignedCategoryId),
            Entry("Other expense", 40m, TransactionType.Expense, DateTime.UtcNow, userId, accountId, otherCategoryId)
        };

        var result = FinancialCalculator.ExpensesByCategory(transactions);

        Assert.Equal(2, result.Count);
        Assert.Equal(40m, result[0].Total);
        Assert.Equal(otherCategoryId, result[0].CategoryId);
        Assert.Equal("Sem categoria", result[0].CategoryName);
        Assert.Equal(25m, result[1].Total);
        Assert.Equal(unassignedCategoryId, result[1].CategoryId);
        Assert.Equal("Sem categoria", result[1].CategoryName);
    }

    [Fact]
    public void Summary_UsesAllTransactionsForAccountBalancesAndPeriodRowsForFlowTotals()
    {
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        var account = Account.Create(user, "Main", AccountType.Checking, 100m);
        var otherAccount = Account.Create(user, "Savings", AccountType.Savings, 200m);
        var currentIncome = Entry("Current income", 50m, TransactionType.Income, DateTime.UtcNow,
            user.Id, account.Id, Guid.NewGuid());
        var priorExpense = Entry("Prior expense", 25m, TransactionType.Expense, DateTime.UtcNow.AddMonths(-1),
            user.Id, account.Id, Guid.NewGuid());
        var secondAccountExpense = Entry("Savings expense", 10m, TransactionType.Expense, DateTime.UtcNow,
            user.Id, otherAccount.Id, Guid.NewGuid());

        var result = FinancialCalculator.Summarize(DateTime.UtcNow.Date, null,
            [currentIncome], [account, otherAccount], [currentIncome, priorExpense, secondAccountExpense]);

        Assert.Equal(50m, result.Income);
        Assert.Equal(0m, result.Expenses);
        Assert.Equal(50m, result.PeriodBalance);
        Assert.Equal(315m, result.ConsolidatedBalance);
        Assert.Equal(125m, result.Accounts.Single(item => item.AccountId == account.Id).Balance);
        Assert.Equal(190m, result.Accounts.Single(item => item.AccountId == otherAccount.Id).Balance);
    }

    private static Transaction Entry(string title, decimal amount, TransactionType type, DateTime date,
        Guid userId, Guid accountId, Guid categoryId) =>
        Transaction.Create(title, null, amount, type, date, userId, accountId, categoryId);
}
