# Transaction Aggregator API

A backend service that aggregates customer financial transaction data from multiple mock data sources, categorizes transactions using a rule-based engine, and exposes a comprehensive REST API for querying the aggregated data.

Built with **C# / .NET 8**, **Clean Architecture + CQRS**, and **PostgreSQL**.

---

## Architecture

```
TransactionAggregator/
├── src/
│   ├── TransactionAggregator.Domain/        # Entities, value objects, enums, interfaces (ports)
│   ├── TransactionAggregator.Application/   # MediatR commands/queries, DTOs, pipeline behaviours
│   ├── TransactionAggregator.Infrastructure/# EF Core, repositories, mock data sources, categorization
│   ├── TransactionAggregator.API/           # ASP.NET Core controllers, middleware
│   └── TransactionAggregator.Worker/        # .NET Worker Service — runs the aggregation job
└── tests/
    ├── TransactionAggregator.UnitTests/     # xUnit + Moq + FluentAssertions
    └── TransactionAggregator.IntegrationTests/ # WebApplicationFactory + Testcontainers
```

**Key design decisions:**
- **Clean Architecture** — Domain has zero framework dependencies; flow of dependencies points inward
- **CQRS via MediatR** — Commands and Queries are separated; pipeline behaviours handle cross-cutting concerns (logging, validation)
- **Adapter pattern** — Each mock bank data source implements `ITransactionDataSource`; adding a new source requires no changes to existing code
- **Rule-based categorization** — Keyword matching against merchant name/description; lives in the Domain layer as pure business logic with no I/O dependency
- **Dedicated Worker Service** — Aggregation runs in `TransactionAggregator.Worker`, a separate .NET Worker Service process. The API and Worker are independently deployable and scalable. See [Aggregation Service Design](#aggregation-service-design) for details.

---

## Mock Data Sources

Four in-memory data sources simulate different South African banks:

| Source | Prefix | Style |
|--------|--------|-------|
| NedBank | `NDB-` | Nedbank ATM, Shoprite, Netflix, etc. |
| FNB | `FNB-` | @PayNow, Checkers Hyper, DStv, etc. |
| Standard Bank | `SBS-` | SBSA POS, Woolworths Fashion, Mediclub, etc. |
| ABSA | `ABS-` | ABSA ATM, Checkers Sixty60, Planet Fitness, etc. |

1 000 seeded customers × ~80 transactions each × 6 months history from all 4 sources.

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/v1/transactions` | Paginated + filtered list (customerId, category, type, source, date range, amount range) |
| `GET` | `/api/v1/transactions/{id}` | Single transaction |
| `GET` | `/api/v1/customers/{id}/transactions` | Customer's paginated transactions |
| `GET` | `/api/v1/customers/{id}/summary` | Total spend, income, net balance, count |
| `GET` | `/api/v1/customers/{id}/categories` | Spend breakdown by category with % share |
| `GET` | `/api/v1/customers/{id}/trends` | Month-by-month spend/income trends |
| `GET` | `/api/v1/customers/{id}/top-merchants` | Top N merchants by spend |
| `POST` | `/api/v1/aggregation/trigger` | Pull fresh data from all sources |
| `GET` | `/api/v1/aggregation/status` | Last aggregation run status |
| `GET` | `/api/v1/categories` | All available categories |
| `GET` | `/health` | Health check (DB) |

Interactive documentation available at `/swagger`.

---

## Prerequisites

- [Docker](https://www.docker.com/) + Docker Compose

---

## Running

```bash
docker-compose up --build
```

| | |
|---|---|
| API | http://localhost:8080 |
| Swagger (dev only) | http://localhost:8080/swagger |
| Health check | http://localhost:8080/health |

On first boot:
- The **API** runs database migrations and seeds 1 000 customers
- The **Worker** immediately runs an initial aggregation across all 4 data sources, then repeats on the configured interval

---

## Running Tests

Tests require the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8).

**Unit tests** — no external dependencies, runs in ~2 seconds:

```bash
dotnet test tests/TransactionAggregator.UnitTests
```

Covers: categorization rules, query handlers, domain value objects.

**Integration tests** — spins up a real PostgreSQL container via Testcontainers (requires Docker):

```bash
dotnet test tests/TransactionAggregator.IntegrationTests
```

Covers: full API request/response cycle, aggregation trigger, pagination, filtering, customer summary and category endpoints.

**All tests:**

```bash
dotnet test
```

---

## Example Requests

**Trigger aggregation:**
```
POST /api/v1/aggregation/trigger
```

**Get all transactions (paginated):**
```
GET /api/v1/transactions?page=1&pageSize=20
```

**Filter by category and date range:**
```
GET /api/v1/transactions?category=Groceries&fromDate=2026-01-01&toDate=2026-06-30
```

**Customer summary:**
```
GET /api/v1/customers/{customerId}/summary
```

**Customer spending trends (last 6 months):**
```
GET /api/v1/customers/{customerId}/trends?months=6
```

**Top 5 merchants:**
```
GET /api/v1/customers/{customerId}/top-merchants?top=5
```

---

## Configuration

| Setting | Default | Description |
|---------|---------|-------------|
| `ConnectionStrings:DefaultConnection` | (see appsettings) | PostgreSQL connection string |
| `Aggregation:IntervalMinutes` | `60` | How often the background service re-aggregates |

---

## Aggregation Service Design

The aggregation job runs in `TransactionAggregator.Worker` — a dedicated **.NET Worker Service** that is deployed and scaled independently from the API.

**How it works:**
- `AggregationWorker` (a `BackgroundService`) runs on startup then repeats every `Aggregation:IntervalMinutes` (default 60)
- It sends `TriggerAggregationCommand` via MediatR, which lives in the Application layer — the business logic is completely decoupled from the hosting model
- The REST endpoint `POST /api/v1/aggregation/trigger` still exists for on-demand runs without needing direct Worker access

**Batch processing:**
The job pages through customers in batches of 100 (`GetPagedAsync`) rather than loading all customers into memory at once. Each batch is processed and discarded before the next is fetched.

In a true production system each batch (or each customer) would be dispatched as an independent job to a queue, enabling parallel processing across multiple Worker replicas. Here it runs sequentially within a single process.

**The next step up** would be:
- A **Hangfire or Quartz.NET** scheduler backed by a persistent job store (retry, concurrency control, dashboard)
- An **event-driven consumer** — the API publishes an "aggregate" event to a message broker (RabbitMQ, Azure Service Bus) and a dedicated consumer processes it asynchronously

---

## Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 8 + .NET Worker Service 8 |
| Architecture | Clean Architecture + CQRS |
| Mediator | MediatR 12 |
| Validation | FluentValidation 11 |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL 16 |
| Logging | Microsoft.Extensions.Logging (built-in) |
| API Docs | Swagger / OpenAPI |
| Testing | xUnit, Moq, FluentAssertions, Testcontainers |
| Containerisation | Docker + Docker Compose |
