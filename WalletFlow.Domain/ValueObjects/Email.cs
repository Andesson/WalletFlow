using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Guads;

namespace WalletFlow.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; private set; } = string.Empty;

    private Email() { }

    private Email(string value)
    {
        Guards.AgainstNullOrWhiteSpace(value, nameof(Email));

        if (!value.Contains('@') || value.Length > 200)
            throw new DomainException(UserErrors.InvalidEmail);

        Value = value;
    }

    public static Email Create(string value)
    {
        return new Email(value);
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email?.Value ?? string.Empty;
    public static implicit operator Email(string value) => new Email(value);
}
