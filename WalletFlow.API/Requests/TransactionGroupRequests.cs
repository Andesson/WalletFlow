namespace WalletFlow.API.Requests;

public sealed record CreateTransactionGroupRequest(string Name, string? Description = null,
    DateTime? StartDate = null, DateTime? EndDate = null);
public sealed record UpdateTransactionGroupRequest(string Name, string? Description = null,
    DateTime? StartDate = null, DateTime? EndDate = null);
public sealed record AddTransactionToGroupRequest(Guid TransactionId);
