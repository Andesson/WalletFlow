using System.Diagnostics.CodeAnalysis;
using MediatR;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features;

[ExcludeFromCodeCoverage]
public sealed record AccountResponse(Guid Id, string Name, AccountType Type, decimal Balance, bool IsActive);
[ExcludeFromCodeCoverage]
public sealed record AccountBalanceResponse(Guid AccountId, decimal Balance);
[ExcludeFromCodeCoverage]
public sealed record CreateAccountCommand(string Name, int Type, decimal OpeningBalance) : IRequest<AccountResponse>;
[ExcludeFromCodeCoverage]
public sealed record GetAccountsQuery : IRequest<IReadOnlyList<AccountResponse>>;
[ExcludeFromCodeCoverage]
public sealed record GetAccountQuery(Guid Id) : IRequest<AccountResponse>;
[ExcludeFromCodeCoverage]
public sealed record UpdateAccountCommand(Guid Id, string Name, int Type) : IRequest<AccountResponse>;
[ExcludeFromCodeCoverage]
public sealed record DeleteAccountCommand(Guid Id) : IRequest;
[ExcludeFromCodeCoverage]
public sealed record GetAccountBalanceQuery(Guid Id) : IRequest<AccountBalanceResponse>;

public sealed record CategoryResponse(Guid Id, string Name, string Code, TransactionType Type,
    bool IsActive, bool IsSystem, Guid? ParentCategoryId, Guid? UserId)
{
    public CategoryResponse(Guid id, string name, TransactionType type, bool isActive)
        : this(id, name, string.Empty, type, isActive, false, null, null) { }
}
[ExcludeFromCodeCoverage]
public sealed record CreateCategoryCommand(string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;
[ExcludeFromCodeCoverage]
public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>;
[ExcludeFromCodeCoverage]
public sealed record GetCategoryQuery(Guid Id) : IRequest<CategoryResponse>;
[ExcludeFromCodeCoverage]
public sealed record UpdateCategoryCommand(Guid Id, string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;
[ExcludeFromCodeCoverage]
public sealed record DeleteCategoryCommand(Guid Id) : IRequest;

public sealed record TransactionResponse(
    Guid Id,
    string Title,
    string Description,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    Guid? AccountId,
    Guid? CategoryId,
    string? CategoryName,
    bool IsRecurring,
    Guid? GroupId,
    DateTime OccurredAt,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public TransactionResponse(Guid id, string title, string description, decimal amount,
        TransactionType type, DateTime date, Guid? accountId, Guid? categoryId,
        string? categoryName, bool isRecurring)
        : this(id, title, description, amount, type, date, accountId, categoryId,
            categoryName, isRecurring, null, date, date, date) { }
}

[ExcludeFromCodeCoverage]
public sealed record TransactionPageResponse(
    IReadOnlyList<TransactionResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);

[ExcludeFromCodeCoverage]
public sealed record CreateTransactionCommand(
    string Title,
    string? Description,
    decimal Amount,
    int Type,
    DateTime Date,
    Guid AccountId,
    Guid CategoryId,
    bool IsRecurring,
    Guid? GroupId = null) : IRequest<TransactionResponse>;

[ExcludeFromCodeCoverage]
public sealed record GetTransactionsQuery(
    DateTime? From,
    DateTime? To,
    int? Type,
    Guid? CategoryId,
    Guid? AccountId,
    int Page = 1,
    int PageSize = 20,
    Guid? GroupId = null) : IRequest<TransactionPageResponse>;

[ExcludeFromCodeCoverage]
public sealed record GetTransactionQuery(Guid Id) : IRequest<TransactionResponse>;

[ExcludeFromCodeCoverage]
public sealed record UpdateTransactionCommand(
    Guid Id,
    string Title,
    string? Description,
    decimal Amount,
    int Type,
    DateTime Date,
    Guid AccountId,
    Guid CategoryId,
    bool IsRecurring,
    Guid? GroupId = null) : IRequest<TransactionResponse>;

[ExcludeFromCodeCoverage]
public sealed record DeleteTransactionCommand(Guid Id) : IRequest;

[ExcludeFromCodeCoverage]
public sealed record TransactionGroupResponse(Guid Id, string Name, string? Description, Guid UserId,
    DateTime? StartDate, DateTime? EndDate, bool IsActive, decimal IncomeTotal,
    decimal ExpenseTotal, IReadOnlyList<TransactionResponse>? Transactions);
[ExcludeFromCodeCoverage]
public sealed record CreateTransactionGroupCommand(string Name, string? Description,
    DateTime? StartDate, DateTime? EndDate) : IRequest<TransactionGroupResponse>;
[ExcludeFromCodeCoverage]
public sealed record GetTransactionGroupsQuery : IRequest<IReadOnlyList<TransactionGroupResponse>>;
[ExcludeFromCodeCoverage]
public sealed record GetTransactionGroupQuery(Guid Id) : IRequest<TransactionGroupResponse>;
[ExcludeFromCodeCoverage]
public sealed record UpdateTransactionGroupCommand(Guid Id, string Name, string? Description,
    DateTime? StartDate, DateTime? EndDate) : IRequest<TransactionGroupResponse>;
[ExcludeFromCodeCoverage]
public sealed record DeactivateTransactionGroupCommand(Guid Id) : IRequest;
[ExcludeFromCodeCoverage]
public sealed record AddTransactionToGroupCommand(Guid GroupId, Guid TransactionId) : IRequest<TransactionGroupResponse>;
[ExcludeFromCodeCoverage]
public sealed record RemoveTransactionFromGroupCommand(Guid GroupId, Guid TransactionId) : IRequest;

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
