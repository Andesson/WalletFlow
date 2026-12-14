using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyList<Category>> GetByUserIdAsync(Guid userId, CancellationToken ct);
    Task<Category?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct);
}
