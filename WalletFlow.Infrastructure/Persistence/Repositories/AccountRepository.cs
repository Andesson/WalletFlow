using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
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

        public async Task<Account?> GetAccountByUserIdAsync(Guid userId)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Include(account => account.User)
                .FirstOrDefaultAsync(account => account.UserId == userId);
        }
    }
}
