using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories;

public interface IAccountRepository : IRepository<Account>
{
    Task<Account?> GetAccountByUserIdAsync(Guid userId);
}
