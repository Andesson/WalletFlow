using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Repositories;
using AppDbContext = WalletFlow.Infrastructure.Persistence.DbContext.AppDbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public Repository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken ct)
    {
        return await DbSet.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken ct)
    {
        return await DbSet.ToListAsync(ct);
    }

    public async Task AddAsync(
        TEntity entity,
        CancellationToken ct)
    {
        await DbSet.AddAsync(entity, ct);
    }

    public void Update(TEntity entity)
    {
        DbSet.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        DbSet.Remove(entity);
    }
}