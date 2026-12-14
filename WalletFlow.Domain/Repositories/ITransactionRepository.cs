using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<Transaction?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct);
    Task<TransactionPage> GetPageAsync(Guid userId, TransactionQuery query, CancellationToken ct);
    Task<IReadOnlyList<Transaction>> GetForUserAsync(Guid userId, DateTime? from, DateTime? to, CancellationToken ct);
    Task<IReadOnlyList<Transaction>> GetByGroupAsync(Guid groupId, Guid userId, CancellationToken ct);
    Task<bool> HasCategoryTransactionsAsync(Guid categoryId, CancellationToken ct);
}
