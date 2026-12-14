using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : Repository<Account>, IAccountRepository
{
    public AccountRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Account>> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking().Where(account => account.UserId == userId)
            .OrderBy(account => account.Name).ToListAsync(ct);

    public async Task<Account?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(account => account.Id == id && account.UserId == userId, ct);
}
