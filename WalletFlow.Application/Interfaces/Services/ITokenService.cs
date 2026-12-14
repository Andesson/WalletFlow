using WalletFlow.Domain.Entities;

namespace WalletFlow.Application.Interfaces.Services;

public interface ITokenService
{
    string Generate(User user);
}
