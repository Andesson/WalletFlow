using WalletFlow.Domain.Entities;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Domain.Repositories;

public interface IUserRepository
{
    Task AddAsync(
        User user, 
        CancellationToken ct);

    Task<User?> GetByEmailAsync(
            Email email,
            CancellationToken ct);
}
