using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Domain.Repositories;

public sealed record TransactionQuery(
    DateTime? From,
    DateTime? To,
    TransactionType? Type,
    Guid? CategoryId,
    Guid? AccountId,
    Guid? GroupId,
    int Page,
    int PageSize)
{
    public TransactionQuery(DateTime? from, DateTime? to, TransactionType? type,
        Guid? categoryId, Guid? accountId, int page, int pageSize)
        : this(from, to, type, categoryId, accountId, null, page, pageSize)
    {
    }
}

public sealed record TransactionPage(IReadOnlyList<Transaction> Items, int TotalCount);
