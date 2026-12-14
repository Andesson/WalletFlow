using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories;

public interface ITransactionGroupRepository : IRepository<TransactionGroup>
{
    Task<TransactionGroup?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct);
    Task<IReadOnlyList<TransactionGroup>> GetByUserIdAsync(Guid userId, CancellationToken ct);
}
