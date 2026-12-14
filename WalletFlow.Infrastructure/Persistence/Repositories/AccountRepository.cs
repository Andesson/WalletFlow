using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Aggregates;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : Repository<Account>, IAccountRepository
{
    public AccountRepository(AppDbContext context) : base(context)
    {
    }

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

    public async Task<Account?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(account => account.Id == id && account.UserId == userId, ct);
}
