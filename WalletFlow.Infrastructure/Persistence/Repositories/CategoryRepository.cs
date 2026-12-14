using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(AppDbContext context) : Repository<Category>(context), ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking().Where(category => category.UserId == userId).ToListAsync(ct);

    public async Task<IReadOnlyList<Category>> GetAvailableAsync(Guid userId, CancellationToken ct) =>
        await DbSet.AsNoTracking()
            .Where(category => category.IsActive && (category.IsSystem || category.UserId == userId))
            .OrderBy(category => category.Name)
            .ToListAsync(ct);

    public async Task<Category?> GetAvailableByIdAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(category => category.Id == id &&
            category.IsActive && (category.IsSystem || category.UserId == userId), ct);

    public async Task<Category?> GetOwnedAsync(Guid id, Guid userId, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(category => category.Id == id && !category.IsSystem && category.UserId == userId, ct);

    public async Task<Category?> GetByCodeAsync(string code, CancellationToken ct) =>
        await DbSet.FirstOrDefaultAsync(category => category.Code == code, ct);
}
