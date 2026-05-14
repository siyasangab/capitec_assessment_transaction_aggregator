using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Infrastructure.DataSources;
using TransactionAggregator.Infrastructure.Persistence;
using TransactionAggregator.Infrastructure.Persistence.Repositories;
using TransactionAggregator.Domain.Services;

namespace TransactionAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TransactionAggregatorDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAggregationRunRepository, AggregationRunRepository>();

        services.AddSingleton<ITransactionCategorizationService, RuleBasedCategorizationService>();

        services.AddSingleton<ITransactionDataSource, NedBankDataSource>();
        services.AddSingleton<ITransactionDataSource, FnbDataSource>();
        services.AddSingleton<ITransactionDataSource, StandardBankDataSource>();
        services.AddSingleton<ITransactionDataSource, AbsaDataSource>();

        return services;
    }
}
