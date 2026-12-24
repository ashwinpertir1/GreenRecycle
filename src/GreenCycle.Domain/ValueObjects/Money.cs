namespace GreenCycle.Domain.ValueObjects;

public sealed record Money(decimal Amount, string Currency = "INR")
{
    public static Money Of(decimal amount, string currency = "INR")
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));

        return new Money(decimal.Round(amount, 2, MidpointRounding.AwayFromZero), currency.Trim().ToUpperInvariant());
    }
}