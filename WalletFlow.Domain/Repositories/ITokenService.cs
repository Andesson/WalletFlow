using WalletFlow.Domain.Entities;

namespace WalletFlow.Domain.Repositories
{
    public interface ITokenService
    {
        string Generate(User user);
    }
}
