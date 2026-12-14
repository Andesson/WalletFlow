namespace WalletFlow.API.Requests;

public sealed record CreateAccountRequest(string Name, int Type, decimal OpeningBalance = 0);
public sealed record UpdateAccountRequest(string Name, int Type);
public sealed record CreateCategoryRequest(string Name, int Type, Guid? ParentCategoryId = null);
public sealed record UpdateCategoryRequest(string Name, int Type, Guid? ParentCategoryId = null);
public sealed record CreateTransactionRequest(
    string Title,
    string? Description,
    decimal Amount,
    int Type,
    DateTime Date,
    Guid AccountId,
    Guid CategoryId,
    bool IsRecurring = false,
    Guid? GroupId = null);
public sealed record UpdateTransactionRequest(
    string Title,
    string? Description,
    decimal Amount,
    int Type,
    DateTime Date,
    Guid AccountId,
    Guid CategoryId,
    bool IsRecurring = false,
    Guid? GroupId = null);
