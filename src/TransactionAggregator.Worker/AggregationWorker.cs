using MediatR;
using TransactionAggregator.Application.Aggregation.Commands.TriggerAggregation;

namespace TransactionAggregator.Worker;

public class AggregationWorker(IServiceScopeFactory scopeFactory, IConfiguration config, ILogger<AggregationWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Aggregation worker started");

        await RunAsync(stoppingToken);

        var interval = TimeSpan.FromMinutes(config.GetValue("Aggregation:IntervalMinutes", 60));

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(interval, stoppingToken);
            await RunAsync(stoppingToken);
        }
    }

    private async Task RunAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new TriggerAggregationCommand(), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Aggregation run failed");
        }
    }
}
