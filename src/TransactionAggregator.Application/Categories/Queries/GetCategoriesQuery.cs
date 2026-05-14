using MediatR;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Application.Categories.Queries;

public record GetCategoriesQuery : IRequest<IReadOnlyList<string>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<string>>
{
    public Task<IReadOnlyList<string>> Handle(GetCategoriesQuery request, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<string>>(Enum.GetNames<TransactionCategory>());
}
