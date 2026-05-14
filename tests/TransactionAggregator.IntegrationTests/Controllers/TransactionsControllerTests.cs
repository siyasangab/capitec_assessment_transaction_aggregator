using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace TransactionAggregator.IntegrationTests.Controllers;

public class TransactionsControllerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task EnsureDataAsync() =>
        await _client.PostAsync("/api/v1/aggregation/trigger", null);

    [Fact]
    public async Task GetTransactions_ReturnsPagedResult()
    {
        await EnsureDataAsync();

        var response = await _client.GetAsync("/api/v1/transactions?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(body).RootElement;

        doc.GetProperty("items").GetArrayLength().Should().BeGreaterThan(0);
        doc.GetProperty("totalCount").GetInt32().Should().BeGreaterThan(0);
        doc.GetProperty("page").GetInt32().Should().Be(1);
    }

    [Fact]
    public async Task GetTransaction_NonExistingId_Returns404()
    {
        var response = await _client.GetAsync($"/api/v1/transactions/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTransactions_FilterByCategory_ReturnsOnlyMatchingCategory()
    {
        await EnsureDataAsync();

        var response = await _client.GetAsync("/api/v1/transactions?category=Groceries&pageSize=100");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(body).RootElement;
        var items = doc.GetProperty("items").EnumerateArray().ToList();

        items.Should().AllSatisfy(item =>
            item.GetProperty("category").GetString().Should().Be("Groceries"));
    }
}
