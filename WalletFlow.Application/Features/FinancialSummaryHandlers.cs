using MediatR;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features;

public sealed class FinancialSummaryHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions) : IRequestHandler<FinancialSummaryQuery, FinancialSummaryResponse>
{
    public async Task<FinancialSummaryResponse> Handle(FinancialSummaryQuery request, CancellationToken ct)
    {
        ValidatePeriod(request.From, request.To);
        var userId = currentUser.UserId;
        var period = await transactions.GetForUserAsync(userId, request.From, request.To, ct);
        var all = await transactions.GetForUserAsync(userId, null, null, ct);
        var ownedAccounts = await accounts.GetByUserIdAsync(userId, ct);
        return FinancialCalculator.Summarize(request.From, request.To, period, ownedAccounts, all);
    }

    internal static void ValidatePeriod(DateTime? from, DateTime? to)
    {
        if (from.HasValue && to.HasValue && from > to)
            throw new DomainException(new DomainError.ValidationError("A data inicial deve ser anterior à data final."));
    }
}

public sealed class CategoryExpenseSummaryHandler(ICurrentUserService currentUser, ITransactionRepository transactions)
    : IRequestHandler<CategoryExpenseSummaryQuery, IReadOnlyList<CategoryExpenseResponse>>
{
    public async Task<IReadOnlyList<CategoryExpenseResponse>> Handle(CategoryExpenseSummaryQuery request, CancellationToken ct)
    {
        FinancialSummaryHandler.ValidatePeriod(request.From, request.To);
        var entries = await transactions.GetForUserAsync(currentUser.UserId, request.From, request.To, ct);
        return FinancialCalculator.ExpensesByCategory(entries);
    }
}

public sealed class DashboardHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ITransactionRepository transactions) : IRequestHandler<DashboardQuery, DashboardResponse>
{
    public async Task<DashboardResponse> Handle(DashboardQuery request, CancellationToken ct)
    {
        FinancialSummaryHandler.ValidatePeriod(request.From, request.To);
        var userId = currentUser.UserId;
        var period = await transactions.GetForUserAsync(userId, request.From, request.To, ct);
        var all = await transactions.GetForUserAsync(userId, null, null, ct);
        var ownedAccounts = await accounts.GetByUserIdAsync(userId, ct);
        return new DashboardResponse(
            FinancialCalculator.Summarize(request.From, request.To, period, ownedAccounts, all),
            FinancialCalculator.Monthly(period));
    }
}
