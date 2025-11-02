using ShopNet.Domain.Abstractions;

namespace ShopNet.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; } = default!; // "IRR", "USD", ...

    private Money() { } // for EF
    public Money(decimal amount, string currency = "IRR")
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentNullException(nameof(currency));
        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public static Money operator *(Money m, int qty) => new(m.Amount * qty, m.Currency);
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency) throw new InvalidOperationException("Currency mismatch.");
        return new(a.Amount + b.Amount, a.Currency);
    }
}
