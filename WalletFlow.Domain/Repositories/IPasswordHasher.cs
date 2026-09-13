using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Domain.Repositories
{
    public interface IPasswordHasher
    {
        string Hash(string password);

        bool Verify(
            string password,
            PasswordHash passwordHash);
    }
}
