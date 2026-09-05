using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user);
}
