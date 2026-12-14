using WalletFlow.Domain.Aggregates;

namespace WalletFlow.Domain.Repositories;

public interface IAccountRepository : IRepository<Account>
{
    Task<IReadOnlyList<Account>> GetByUserIdAsync(Guid userId, CancellationToken ct);
    Task<Account?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct);
}
