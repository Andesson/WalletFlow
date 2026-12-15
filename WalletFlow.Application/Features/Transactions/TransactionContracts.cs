using System.Diagnostics.CodeAnalysis;
using MediatR;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features.Transactions;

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
