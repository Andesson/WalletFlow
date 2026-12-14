using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Requests;

[ExcludeFromCodeCoverage]
public sealed record CreateTransactionGroupRequest(string Name, string? Description = null,
    DateTime? StartDate = null, DateTime? EndDate = null);
[ExcludeFromCodeCoverage]
public sealed record UpdateTransactionGroupRequest(string Name, string? Description = null,
    DateTime? StartDate = null, DateTime? EndDate = null);
[ExcludeFromCodeCoverage]
public sealed record AddTransactionToGroupRequest(Guid TransactionId);
