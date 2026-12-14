using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, PasswordHash passwordHash);
}
