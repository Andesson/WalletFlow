using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class TransactionGroupRepository(AppDbContext context) : Repository<TransactionGroup>(context), ITransactionGroupRepository
{
    public async Task<TransactionGroup?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(group => group.Id == id && group.UserId == userId, ct);

    public async Task<IReadOnlyList<TransactionGroup>> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking()
            .Where(group => group.UserId == userId && group.IsActive)
            .OrderByDescending(group => group.CreatedAt)
            .ToListAsync(ct);
}
