using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(AppDbContext context) : Repository<Category>(context), ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking().Where(category => category.UserId == userId).ToListAsync(ct);

    public async Task<Category?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(category => category.Id == id && category.UserId == userId, ct);
}
