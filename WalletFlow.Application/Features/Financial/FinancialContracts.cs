using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Features.Financial;

[ExcludeFromCodeCoverage]
public sealed record FinancialSummaryQuery(DateTime? From, DateTime? To) : IRequest<FinancialSummaryResponse>;

[ExcludeFromCodeCoverage]
public sealed record CategoryExpenseSummaryQuery(DateTime? From, DateTime? To) : IRequest<IReadOnlyList<CategoryExpenseResponse>>;

[ExcludeFromCodeCoverage]
public sealed record DashboardQuery(DateTime? From, DateTime? To) : IRequest<DashboardResponse>;

[ExcludeFromCodeCoverage]
public sealed record AccountBalanceSummary(Guid AccountId, string Name, decimal Balance);

[ExcludeFromCodeCoverage]
public sealed record FinancialSummaryResponse(
    DateTime? From,
    DateTime? To,
    decimal Income,
    decimal Expenses,
    decimal PeriodBalance,
    decimal ConsolidatedBalance,
    IReadOnlyList<AccountBalanceSummary> Accounts);

[ExcludeFromCodeCoverage]
public sealed record CategoryExpenseResponse(Guid? CategoryId, string CategoryName, decimal Total);

[ExcludeFromCodeCoverage]
public sealed record MonthlySummary(int Year, int Month, decimal Income, decimal Expenses, decimal Balance);

[ExcludeFromCodeCoverage]
public sealed record DashboardResponse(FinancialSummaryResponse Summary, IReadOnlyList<MonthlySummary> Monthly);
