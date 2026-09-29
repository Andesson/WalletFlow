using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository
    : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync(Guid userId)
    {
        return await DbSet
            .Where(transaction => transaction.UserId == userId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(Guid id)
    {
        return await DbSet.FindAsync(id);
    }

    public async Task AddAsync(Transaction transaction)
    {
        await DbSet.AddAsync(transaction);
        await Context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        DbSet.Update(transaction);
        await Context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var transaction = await DbSet.FindAsync(id);
        if (transaction is not null)
        {
            DbSet.Remove(transaction);
            await Context.SaveChangesAsync();
        }
    }
}
