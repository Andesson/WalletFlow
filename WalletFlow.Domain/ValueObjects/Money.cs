using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.ValueObjects;

public sealed class Money : IEquatable<Money>
{
    private static readonly HashSet<string> ValidCurrencies = new(StringComparer.Ordinal)
    {
        "AED", "ARS", "AUD", "BRL", "CAD", "CHF", "CLP", "CNY", "COP", "CZK", "DKK", "EGP", "EUR", "GBP", "HKD", "HUF", "IDR", "ILS", "INR", "JPY", "KRW", "MXN", "MYR", "NOK", "NZD", "PEN", "PHP", "PLN", "RON", "RUB", "SAR", "SEK", "SGD", "THB", "TRY", "TWD", "UAH", "USD", "UYU", "VND", "ZAR"
    };

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }
    public string Currency { get; } = string.Empty;

    public static Money Create(decimal amount, string? currency)
    {
        if (amount < 0 || amount > 999_999_999_999_999.99m)
            throw new DomainException(AccountErrors.InvalidInitialBalance);

        var normalizedCurrency = currency?.Trim().ToUpperInvariant();
        if (normalizedCurrency is null || !ValidCurrencies.Contains(normalizedCurrency))
            throw new DomainException(AccountErrors.InvalidCurrency);

        return new Money(decimal.Round(amount, 2, MidpointRounding.ToEven), normalizedCurrency);
    }

    public bool Equals(Money? other) => other is not null && Amount == other.Amount && Currency == other.Currency;
    public override bool Equals(object? obj) => obj is Money other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}
