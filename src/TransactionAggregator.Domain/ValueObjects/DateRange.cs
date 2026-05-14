namespace TransactionAggregator.Domain.ValueObjects;

public sealed record DateRange(DateOnly From, DateOnly To)
{
    public DateRange(DateTime from, DateTime to)
        : this(DateOnly.FromDateTime(from), DateOnly.FromDateTime(to)) { }

    public bool Contains(DateOnly date) => date >= From && date <= To;

    public static DateRange LastNMonths(int months)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return new DateRange(today.AddMonths(-months), today);
    }
}
