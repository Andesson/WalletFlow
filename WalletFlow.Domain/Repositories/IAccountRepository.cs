using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories
{
    public interface IAccountRepository
    {
        Task<Account?> GetAccountByUserIdAsync(Guid userId);
    }
}