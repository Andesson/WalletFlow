using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Infrastructure.Persistence.Repositories.Authentication;

public sealed class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, PasswordHash passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(
            password,
            passwordHash.ToString());
    }
}
