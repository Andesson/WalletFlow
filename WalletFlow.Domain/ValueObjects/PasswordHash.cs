using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Value { get; private set; }

    private PasswordHash() { }

    public PasswordHash(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(UserErrors.EmptyPassword.Message, nameof(value));

        Value = value;
    }

    public override string ToString() => Value;

    public static implicit operator string(PasswordHash hash) => hash?.Value ?? string.Empty;
    public static implicit operator PasswordHash(string value) => new PasswordHash(value);
}
