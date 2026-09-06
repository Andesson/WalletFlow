using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Domain.Entities;

public sealed class User
{
    protected User()
    {
    }

    private User(
        Guid id,
        string name,
        Email email,
        PasswordHash passwordHash)
    {
        Id = id;
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public Email Email { get; private set; } = default!;

    public PasswordHash PasswordHash { get; private set; } = default!;

    public static User Create(
        string name,
        Email email,
        PasswordHash passwordHash)
    {
        return new User(
            Guid.NewGuid(),
            name,
            email,
            passwordHash);
    }
}