using WalletFlow.Application.Features.Financial;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Financial;

public sealed class FinancialCalculatorTests
{
    [Fact]
    public void Balance_AddsIncomeAndSubtractsExpensesFromOpeningBalance()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Carteira", AccountType.Wallet, 100m);
        var entries = new[]
        {
            CreateTransaction(user.Id, account.Id, TransactionType.Income, 80m),
            CreateTransaction(user.Id, account.Id, TransactionType.Expense, 25m)
        };

        var balance = FinancialCalculator.Balance(account.Balance, entries);

        Assert.Equal(155m, balance);
    }

    [Fact]
    public void Summary_SeparatesIncomeExpensesAndConsolidatedBalance()
    {
        var user = CreateUser();
        var account = Account.Create(user, "Conta", AccountType.Checking, 100m);
        var income = CreateTransaction(user.Id, account.Id, TransactionType.Income, 80m);
        var expense = CreateTransaction(user.Id, account.Id, TransactionType.Expense, 25m);

        var summary = FinancialCalculator.Summarize(
            null,
            null,
            [income, expense],
            [account],
            [income, expense]);

        Assert.Equal(80m, summary.Income);
        Assert.Equal(25m, summary.Expenses);
        Assert.Equal(55m, summary.PeriodBalance);
        Assert.Equal(155m, summary.ConsolidatedBalance);
        Assert.Equal(155m, Assert.Single(summary.Accounts).Balance);
    }

    [Fact]
    public void ExpensesByCategory_ExcludesIncomeAndAggregatesExpenses()
    {
        var userId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var entries = new[]
        {
            CreateTransaction(userId, accountId, TransactionType.Income, 75m, categoryId),
            CreateTransaction(userId, accountId, TransactionType.Expense, 20m, categoryId),
            CreateTransaction(userId, accountId, TransactionType.Expense, 15m, categoryId)
        };

        var result = FinancialCalculator.ExpensesByCategory(entries);

        var category = Assert.Single(result);
        Assert.Equal(categoryId, category.CategoryId);
        Assert.Equal(35m, category.Total);
    }

    [Fact]
    public void Transaction_RejectsNonPositiveAmounts()
    {
        var exception = Assert.Throws<DomainException>(() => Transaction.Create(
            "Compra",
            null,
            0m,
            TransactionType.Expense,
            DateTime.UtcNow,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid()));

        Assert.Equal("Transaction.InvalidAmount", exception.Error.Code);
    }

    private static User CreateUser() =>
        User.Create("Usuário", Email.Create("user@example.com"), PasswordHash.Create("hashed-password"));

    private static Transaction CreateTransaction(Guid userId, Guid accountId, TransactionType type,
        decimal amount, Guid? categoryId = null) =>
        Transaction.Create("Movimento", null, amount, type, DateTime.UtcNow,
            userId, accountId, categoryId ?? Guid.NewGuid());
}
