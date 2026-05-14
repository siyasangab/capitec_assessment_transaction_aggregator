using System.Net;
using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TransactionAggregator.Infrastructure.Persistence;

namespace TransactionAggregator.IntegrationTests.Controllers;

public class CustomersControllerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<Guid> GetFirstCustomerIdAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TransactionAggregatorDbContext>();
        return db.Customers.First().Id;
    }

    private async Task EnsureDataAsync() =>
        await _client.PostAsync("/api/v1/aggregation/trigger", null);

    [Fact]
    public async Task GetCustomerSummary_ExistingCustomer_Returns200()
    {
        await EnsureDataAsync();
        var customerId = await GetFirstCustomerIdAsync();

        var response = await _client.GetAsync($"/api/v1/customers/{customerId}/summary");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        doc.GetProperty("totalSpend").GetDecimal().Should().BeGreaterThan(0);
        doc.GetProperty("totalIncome").GetDecimal().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetCustomerSummary_NonExistingCustomer_Returns404()
    {
        var response = await _client.GetAsync($"/api/v1/customers/{Guid.NewGuid()}/summary");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCustomerCategories_Returns200WithBreakdown()
    {
        await EnsureDataAsync();
        var customerId = await GetFirstCustomerIdAsync();

        var response = await _client.GetAsync($"/api/v1/customers/{customerId}/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.EnumerateArray().ToList();
        items.Should().NotBeEmpty();
        items.Should().AllSatisfy(item => item.GetProperty("percentageShare").GetDecimal().Should().BeGreaterThanOrEqualTo(0));
    }

    [Fact]
    public async Task GetCustomerTopMerchants_Returns200()
    {
        await EnsureDataAsync();
        var customerId = await GetFirstCustomerIdAsync();

        var response = await _client.GetAsync($"/api/v1/customers/{customerId}/top-merchants?top=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.EnumerateArray().ToList();
        items.Count.Should().BeLessThanOrEqualTo(5);
    }
}
