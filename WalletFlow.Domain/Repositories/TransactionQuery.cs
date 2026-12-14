using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Domain.Repositories;

public sealed record TransactionQuery(
    DateTime? From,
    DateTime? To,
    TransactionType? Type,
    Guid? CategoryId,
    Guid? AccountId,
    int Page,
    int PageSize);

public sealed record TransactionPage(IReadOnlyList<Transaction> Items, int TotalCount);
