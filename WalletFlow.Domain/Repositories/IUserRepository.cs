using WalletFlow.Domain.Entities;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(
            Email email,
            CancellationToken ct);
}
