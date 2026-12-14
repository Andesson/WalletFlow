using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Requests;

[ExcludeFromCodeCoverage]
public sealed record CreateAccountRequest(string Name, int Type, decimal OpeningBalance = 0);
[ExcludeFromCodeCoverage]
public sealed record UpdateAccountRequest(string Name, int Type);
[ExcludeFromCodeCoverage]
public sealed record CreateCategoryRequest(string Name, int Type, Guid? ParentCategoryId = null);
[ExcludeFromCodeCoverage]
public sealed record UpdateCategoryRequest(string Name, int Type, Guid? ParentCategoryId = null);
[ExcludeFromCodeCoverage]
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
[ExcludeFromCodeCoverage]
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
