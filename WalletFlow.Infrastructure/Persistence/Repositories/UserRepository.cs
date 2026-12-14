using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class UserRepository
    : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(
        Email email,
        CancellationToken ct)
    {
        return await DbSet.FirstOrDefaultAsync(
            user => user.Email.Value == email.Value,
            ct);
    }
}