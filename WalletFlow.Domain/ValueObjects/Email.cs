using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; private set; }

    private Email() { }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(UserErrors.EmptyEmail.Message, nameof(value));

        if (!value.Contains('@'))
            throw new ArgumentException(UserErrors.InvalidEmail.Message, nameof(value));

        Value = value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email?.Value ?? string.Empty;
    public static implicit operator Email(string value) => new Email(value);
}
