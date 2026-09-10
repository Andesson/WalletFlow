
namespace WalletFlow.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task CommitAsync(CancellationToken ct);
    }
}
