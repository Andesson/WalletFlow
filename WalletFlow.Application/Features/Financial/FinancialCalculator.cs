using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features.Financial;

public static class FinancialCalculator
{
    public static decimal Balance(decimal openingBalance, IEnumerable<Transaction> transactions) =>
        openingBalance + transactions.Sum(transaction => SignedAmount(transaction));

    public static decimal SignedAmount(Transaction transaction) =>
        transaction.Type == TransactionType.Income ? transaction.Amount : -transaction.Amount;

    public static FinancialSummaryResponse Summarize(
        DateTime? from,
        DateTime? to,
        IEnumerable<Transaction> periodTransactions,
        IEnumerable<Account> accounts,
        IEnumerable<Transaction> allTransactions)
    {
        var transactions = periodTransactions.ToList();
        var accountTransactions = allTransactions.ToLookup(transaction => transaction.AccountId);
        var accountBalances = accounts
            .Select(account => new AccountBalanceSummary(
                account.Id,
                account.Name,
                Balance(account.Balance, accountTransactions[account.Id])))
            .ToList();
        var income = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var expenses = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        return new FinancialSummaryResponse(
            from,
            to,
            income,
            expenses,
            income - expenses,
            accountBalances.Sum(account => account.Balance),
            accountBalances);
    }

    public static IReadOnlyList<CategoryExpenseResponse> ExpensesByCategory(IEnumerable<Transaction> transactions) =>
        transactions
            .Where(transaction => transaction.Type == TransactionType.Expense)
            .GroupBy(transaction => new { transaction.CategoryId, Name = transaction.Category?.Name ?? "Sem categoria" })
            .Select(group => new CategoryExpenseResponse(group.Key.CategoryId, group.Key.Name, group.Sum(transaction => transaction.Amount)))
            .OrderByDescending(group => group.Total)
            .ToList();

    public static IReadOnlyList<MonthlySummary> Monthly(IEnumerable<Transaction> transactions) =>
        transactions
            .GroupBy(transaction => new { transaction.OccurredAt.Year, transaction.OccurredAt.Month })
            .Select(group =>
            {
                var income = group.Where(transaction => transaction.Type == TransactionType.Income).Sum(transaction => transaction.Amount);
                var expenses = group.Where(transaction => transaction.Type == TransactionType.Expense).Sum(transaction => transaction.Amount);
                return new MonthlySummary(group.Key.Year, group.Key.Month, income, expenses, income - expenses);
            })
            .OrderBy(summary => summary.Year)
            .ThenBy(summary => summary.Month)
            .ToList();
}
