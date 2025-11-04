using WalletFlow.Domain.Interfaces;
using WalletFlow.Infrastructure.Database.Context;

namespace WalletFlow.Infrastructure.Database.Repositorys
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
