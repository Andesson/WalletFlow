using System.Diagnostics.CodeAnalysis;
using MediatR;
using WalletFlow.Application.Features.Transactions;

namespace WalletFlow.Application.Features.TransactionGroups;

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
