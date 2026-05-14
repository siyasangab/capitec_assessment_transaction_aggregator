using MediatR;
using Microsoft.Extensions.Logging;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.Services;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Application.Aggregation.Commands.TriggerAggregation;

public class TriggerAggregationCommandHandler(
    ICustomerRepository customerRepo,
    ITransactionRepository transactionRepo,
    IAggregationRunRepository aggregationRunRepo,
    IEnumerable<ITransactionDataSource> dataSources,
    ITransactionCategorizationService categorizationService,
    ILogger<TriggerAggregationCommandHandler> logger)
    : IRequestHandler<TriggerAggregationCommand, AggregationRunDto>
{
    private const int BatchSize = 100;

    public async Task<AggregationRunDto> Handle(TriggerAggregationCommand request, CancellationToken ct)
    {
        var run = AggregationRun.Start();
        await aggregationRunRepo.AddAsync(run, ct);

        try
        {
            var range = DateRange.LastNMonths(request.LookbackMonths);
            var totalIngested = 0;
            var page = 1;

            while (true)
            {
                var batch = await customerRepo.GetPagedAsync(page, BatchSize, ct);
                if (batch.Count == 0) break;

                logger.LogInformation("Processing customer batch {Page} ({Count} customers)", page, batch.Count);

                foreach (var source in dataSources)
                {
                    foreach (var customer in batch)
                    {
                        var externalId = CustomerExternalIdResolver.Resolve(customer, source.SourceName);

                        if (externalId is null) continue;

                        var rawTransactions = await source.FetchTransactionsAsync(externalId, range, ct);

                        var transactions = rawTransactions.Select(raw =>
                        {
                            var category = categorizationService.Categorize(raw.MerchantName, raw.Description);
                            return Transaction.Create(
                                customer.Id,
                                raw.ExternalId,
                                source.SourceName,
                                new Money(raw.Amount, raw.Currency),
                                raw.Type,
                                category,
                                raw.Description,
                                raw.MerchantName,
                                raw.TransactionDate);
                        });

                        await transactionRepo.UpsertRangeAsync(transactions, ct);
                        totalIngested += rawTransactions.Count;
                    }
                }

                if (batch.Count < BatchSize) break;
                page++;
            }

            run.Complete(totalIngested);
            await aggregationRunRepo.UpdateAsync(run, ct);
            logger.LogInformation("Aggregation completed. {Count} transactions ingested", totalIngested);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Aggregation failed");
            run.Fail(ex.Message);
            await aggregationRunRepo.UpdateAsync(run, ct);
        }

        return AggregationRunDto.FromEntity(run);
    }
}
