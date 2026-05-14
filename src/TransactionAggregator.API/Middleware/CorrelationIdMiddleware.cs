namespace TransactionAggregator.API.Middleware;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(Header, out var correlationId))
            correlationId = Guid.NewGuid().ToString();

        context.Response.Headers[Header] = correlationId;
        context.Items["CorrelationId"] = correlationId.ToString();

        await next(context);
    }
}
