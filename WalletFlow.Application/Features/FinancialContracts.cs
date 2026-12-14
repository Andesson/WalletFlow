using MediatR;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features;

public sealed record AccountResponse(Guid Id, string Name, AccountType Type, decimal Balance, bool IsActive);
public sealed record AccountBalanceResponse(Guid AccountId, decimal Balance);
public sealed record CreateAccountCommand(string Name, int Type, decimal OpeningBalance) : IRequest<AccountResponse>;
public sealed record GetAccountsQuery : IRequest<IReadOnlyList<AccountResponse>>;
public sealed record GetAccountQuery(Guid Id) : IRequest<AccountResponse>;
public sealed record UpdateAccountCommand(Guid Id, string Name, int Type) : IRequest<AccountResponse>;
public sealed record DeleteAccountCommand(Guid Id) : IRequest;
public sealed record GetAccountBalanceQuery(Guid Id) : IRequest<AccountBalanceResponse>;

public sealed record CategoryResponse(Guid Id, string Name, string Code, TransactionType Type,
    bool IsActive, bool IsSystem, Guid? ParentCategoryId, Guid? UserId)
{
    public CategoryResponse(Guid id, string name, TransactionType type, bool isActive)
        : this(id, name, string.Empty, type, isActive, false, null, null) { }
}
public sealed record CreateCategoryCommand(string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;
public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>;
public sealed record GetCategoryQuery(Guid Id) : IRequest<CategoryResponse>;
public sealed record UpdateCategoryCommand(Guid Id, string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;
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

public sealed record TransactionPageResponse(
    IReadOnlyList<TransactionResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);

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

public sealed record GetTransactionsQuery(
    DateTime? From,
    DateTime? To,
    int? Type,
    Guid? CategoryId,
    Guid? AccountId,
    int Page = 1,
    int PageSize = 20,
    Guid? GroupId = null) : IRequest<TransactionPageResponse>;

public sealed record GetTransactionQuery(Guid Id) : IRequest<TransactionResponse>;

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

public sealed record DeleteTransactionCommand(Guid Id) : IRequest;

public sealed record TransactionGroupResponse(Guid Id, string Name, string? Description, Guid UserId,
    DateTime? StartDate, DateTime? EndDate, bool IsActive, decimal IncomeTotal,
    decimal ExpenseTotal, IReadOnlyList<TransactionResponse>? Transactions);
public sealed record CreateTransactionGroupCommand(string Name, string? Description,
    DateTime? StartDate, DateTime? EndDate) : IRequest<TransactionGroupResponse>;
public sealed record GetTransactionGroupsQuery : IRequest<IReadOnlyList<TransactionGroupResponse>>;
public sealed record GetTransactionGroupQuery(Guid Id) : IRequest<TransactionGroupResponse>;
public sealed record UpdateTransactionGroupCommand(Guid Id, string Name, string? Description,
    DateTime? StartDate, DateTime? EndDate) : IRequest<TransactionGroupResponse>;
public sealed record DeactivateTransactionGroupCommand(Guid Id) : IRequest;
public sealed record AddTransactionToGroupCommand(Guid GroupId, Guid TransactionId) : IRequest<TransactionGroupResponse>;
public sealed record RemoveTransactionFromGroupCommand(Guid GroupId, Guid TransactionId) : IRequest;

public sealed record FinancialSummaryQuery(DateTime? From, DateTime? To) : IRequest<FinancialSummaryResponse>;
public sealed record CategoryExpenseSummaryQuery(DateTime? From, DateTime? To) : IRequest<IReadOnlyList<CategoryExpenseResponse>>;
public sealed record DashboardQuery(DateTime? From, DateTime? To) : IRequest<DashboardResponse>;

public sealed record AccountBalanceSummary(Guid AccountId, string Name, decimal Balance);
public sealed record FinancialSummaryResponse(
    DateTime? From,
    DateTime? To,
    decimal Income,
    decimal Expenses,
    decimal PeriodBalance,
    decimal ConsolidatedBalance,
    IReadOnlyList<AccountBalanceSummary> Accounts);
public sealed record CategoryExpenseResponse(Guid? CategoryId, string CategoryName, decimal Total);
public sealed record MonthlySummary(int Year, int Month, decimal Income, decimal Expenses, decimal Balance);
public sealed record DashboardResponse(FinancialSummaryResponse Summary, IReadOnlyList<MonthlySummary> Monthly);
