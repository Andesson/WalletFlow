using WalletFlow.Domain.Aggregates;

namespace WalletFlow.Domain.Repositories
{
    public interface IAccountRepository
    {
        Task<Account?> GetAccountByUserIdAsync(Guid userId, CancellationToken ct);
        Task AddAsync(Account account, CancellationToken ct);
    }
}
