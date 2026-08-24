namespace MercadoMultiverso.Catalog.Domain.ValueObjects;

public sealed class Money
{
    public const int CurrencyLength = 3;

    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));

        var normalizedCurrency = currency.Trim().ToUpperInvariant();

        if (normalizedCurrency.Length != CurrencyLength)
            throw new ArgumentException($"Currency must have exactly {CurrencyLength} characters.", nameof(currency));

        Amount = amount;
        Currency = normalizedCurrency;
    }
}
