using TransactionAggregator.Domain.Entities;

namespace TransactionAggregator.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string Name,
    string Email,
    DateTime CreatedAt)
{
    public static CustomerDto FromEntity(Customer c) => new(c.Id, c.Name, c.Email, c.CreatedAt);
}
