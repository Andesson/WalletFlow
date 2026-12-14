using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Guads;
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
        ValidateName(name);
        Guards.AgainstNull(email, nameof(email));
        Guards.AgainstNull(passwordHash, nameof(passwordHash));

        return new User(Guid.NewGuid(), name.Trim(), email, passwordHash);
    }

    public void UpdateProfile(string name, Email email)
    {
        ValidateName(name);
        Guards.AgainstNull(email, nameof(email));
        Name = name.Trim();
        Email = email;
    }

    private static void ValidateName(string name)
    {
        Guards.AgainstNullOrWhiteSpace(name, nameof(name));
        if (name.Trim().Length > 200)
            throw new DomainException(new DomainError.ValidationError("O nome deve conter no máximo 200 caracteres."));
    }
}
