using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Aggregates;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Account?> GetAccountByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(account => account.UserId == userId, ct);
        }

        public async Task AddAsync(Account account, CancellationToken ct)
        {
            await _context.Accounts.AddAsync(account, ct);
        }
    }
}
