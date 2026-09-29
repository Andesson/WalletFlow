using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository
    : Repository<Account>, IAccountRepository
{
    public AccountRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Account?> GetAccountByUserIdAsync(Guid userId)
    {
        return await DbSet
            .AsNoTracking()
            .Include(account => account.User)
            .FirstOrDefaultAsync(account => account.UserId == userId);
    }
}
