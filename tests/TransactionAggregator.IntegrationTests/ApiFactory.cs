using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using TransactionAggregator.Application.Aggregation.Commands.TriggerAggregation;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Infrastructure.Persistence;

namespace TransactionAggregator.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<TransactionAggregatorDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            var cs = _postgres.GetConnectionString() + ";Include Error Detail=true";
            services.AddDbContext<TransactionAggregatorDbContext>(options =>
                options.UseNpgsql(cs));

            // Suppress the background aggregation so it doesn't race against test-triggered runs
            services.RemoveAll<IHostedService>();
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TransactionAggregatorDbContext>();
        await db.Database.MigrateAsync();
        await SeedTestCustomersAsync(db);

        // Pre-warm transaction data directly (no HTTP, no timeout) so trigger endpoint tests are fast.
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(new TriggerAggregationCommand());
    }

    // Seed only a small number of customers so aggregation tests run in seconds.
    // The production seeder (DatabaseSeeder) seeds 1 000 customers, which is too slow for tests.
    private static async Task SeedTestCustomersAsync(TransactionAggregatorDbContext db)
    {
        if (await db.Customers.AnyAsync()) return;

        Customer[] customers =
        [
            Customer.Create("Thabo Nkosi",     "thabo.nkosi@example.co.za",     "NDB-0001", "FNB-0001", "SBS-0001", "ABS-0001"),
            Customer.Create("Nomvula Dlamini",  "nomvula.dlamini@example.co.za",  "NDB-0002", "FNB-0002", "SBS-0002", "ABS-0002"),
            Customer.Create("Pieter van der Berg", "pieter.van.der.berg@example.co.za", "NDB-0003", "FNB-0003", "SBS-0003", "ABS-0003"),
            Customer.Create("Priya Naidoo",     "priya.naidoo@example.co.za",     "NDB-0004", "FNB-0004", "SBS-0004", "ABS-0004"),
            Customer.Create("Rashid Davids",    "rashid.davids@example.co.za",    "NDB-0005", "FNB-0005", "SBS-0005", "ABS-0005"),
        ];

        db.Customers.AddRange(customers);
        await db.SaveChangesAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgres.StopAsync();
    }
}
