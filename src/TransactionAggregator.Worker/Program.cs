using TransactionAggregator.Application;
using TransactionAggregator.Infrastructure;
using TransactionAggregator.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<AggregationWorker>();

var host = builder.Build();
host.Run();
