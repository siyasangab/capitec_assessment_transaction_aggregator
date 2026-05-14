namespace TransactionAggregator.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? NedBankCustomerId { get; private set; }
    public string? FnbCustomerId { get; private set; }
    public string? StandardBankCustomerId { get; private set; }
    public string? AbsaCustomerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Customer() { }

    public static Customer Create(
        string name,
        string email,
        string? nedBankCustomerId = null,
        string? fnbCustomerId = null,
        string? standardBankCustomerId = null,
        string? absaCustomerId = null)
    {
        return new Customer
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            NedBankCustomerId = nedBankCustomerId,
            FnbCustomerId = fnbCustomerId,
            StandardBankCustomerId = standardBankCustomerId,
            AbsaCustomerId = absaCustomerId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
