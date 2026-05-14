using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace TransactionAggregator.IntegrationTests.Controllers;

public class AggregationControllerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task TriggerAggregation_Returns200WithRunDetails()
    {
        var response = await _client.PostAsync("/api/v1/aggregation/trigger", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(body).RootElement;

        doc.GetProperty("status").GetString().Should().NotBeNullOrEmpty();
        doc.GetProperty("transactionsIngested").GetInt32().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetStatus_AfterTrigger_Returns200()
    {
        await _client.PostAsync("/api/v1/aggregation/trigger", null);

        var response = await _client.GetAsync("/api/v1/aggregation/status");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(body).RootElement;
        doc.GetProperty("status").GetString().Should().Be("Completed");
    }
}
