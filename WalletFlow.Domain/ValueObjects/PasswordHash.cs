using WalletFlow.Domain.Guads;

namespace WalletFlow.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Value { get; private set; }

    private PasswordHash() { }

    private PasswordHash(string value)
    {
        Guards.AgainstNullOrWhiteSpace(value, nameof(PasswordHash));
        Value = value;
    }

    public static PasswordHash Create(string value)
    {
        return new PasswordHash(value);
    }

    public override string ToString() => Value;

    public static implicit operator string(PasswordHash hash) => hash?.Value ?? string.Empty;
    public static implicit operator PasswordHash(string value) => new PasswordHash(value);
}
