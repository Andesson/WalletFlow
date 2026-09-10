using Microsoft.EntityFrameworkCore;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user, CancellationToken ct)
    {
        await _context.Users.AddAsync(user, ct);
    }

    public async Task<User?> GetByEmailAsync(Email email, CancellationToken ct)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                user => user.Email.Value == email.Value,
                ct);
    }
}
