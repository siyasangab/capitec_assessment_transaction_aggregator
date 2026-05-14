namespace TransactionAggregator.Domain.ValueObjects;

public sealed record Money(decimal Amount, string Currency = "ZAR")
{
    public static Money Zero => new(0m);

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException($"Cannot add {a.Currency} and {b.Currency}");
        return new Money(a.Amount + b.Amount, a.Currency);
    }
}
