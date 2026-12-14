using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Transaction?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.Include(transaction => transaction.Category)
            .FirstOrDefaultAsync(transaction => transaction.Id == id && transaction.UserId == userId && !transaction.IsDeleted, ct);

    public async Task<TransactionPage> GetPageAsync(Guid userId, TransactionQuery query, CancellationToken ct)
    {
        var filtered = ApplyFilters(DbSet.AsNoTracking().Include(transaction => transaction.Category)
            .Where(transaction => transaction.UserId == userId && !transaction.IsDeleted), query);
        var count = await filtered.CountAsync(ct);
        var items = await filtered            .OrderByDescending(transaction => transaction.OccurredAt)

            .ThenByDescending(transaction => transaction.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new TransactionPage(items, count);
    }

    public async Task<IReadOnlyList<Transaction>> GetForUserAsync(Guid userId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var query = DbSet.AsNoTracking().Include(transaction => transaction.Category)
            .Where(transaction => transaction.UserId == userId && !transaction.IsDeleted);
        if (from.HasValue)
            query = query.Where(transaction => transaction.OccurredAt >= from.Value);
        if (to.HasValue)
            query = query.Where(transaction => transaction.OccurredAt <= to.Value);
        return await query.ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Transaction>> GetByGroupAsync(Guid groupId, Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking().Include(transaction => transaction.Category)
            .Where(transaction => transaction.GroupId == groupId && transaction.UserId == userId && !transaction.IsDeleted)
            .OrderByDescending(transaction => transaction.OccurredAt)
            .ToListAsync(ct);

    public Task<bool> HasCategoryTransactionsAsync(Guid categoryId, CancellationToken ct) =>
        DbSet.AnyAsync(transaction => transaction.CategoryId == categoryId, ct);

    private static IQueryable<Transaction> ApplyFilters(IQueryable<Transaction> query, TransactionQuery filters)
    {
        if (filters.From.HasValue)
            query = query.Where(transaction => transaction.OccurredAt >= filters.From.Value);
        if (filters.To.HasValue)
            query = query.Where(transaction => transaction.OccurredAt <= filters.To.Value);
        if (filters.Type.HasValue)
            query = query.Where(transaction => transaction.Type == filters.Type.Value);
        if (filters.CategoryId.HasValue)
            query = query.Where(transaction => transaction.CategoryId == filters.CategoryId.Value);
        if (filters.AccountId.HasValue)
            query = query.Where(transaction => transaction.AccountId == filters.AccountId.Value);
        if (filters.GroupId.HasValue)
            query = query.Where(transaction => transaction.GroupId == filters.GroupId.Value);
        return query;
    }
}
