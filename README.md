# Electronics Store API

Backend service for an e-commerce electronics store (Harambee Technical Exercise — HAR1080).

Customers browse products, add items to a basket, and receive tiered bulk discounts on line items. The API uses .NET 10, SQL Server, and a four-layer project structure (Domain, Application, Infrastructure, Api).

## Architecture

```
src/
├── ElectronicsStore.Api            # HTTP layer (controllers, middleware, static UI)
├── ElectronicsStore.Application    # Use cases, DTOs, validation, service interfaces
├── ElectronicsStore.Domain         # Entities, bulk discount policy, domain exceptions
└── ElectronicsStore.Infrastructure # EF Core, DbContext, migrations, seed data
tests/
└── ElectronicsStore.Tests          # Unit + integration tests
database/scripts/                   # Stored procedure SQL
docs/ERD.md                         # Entity relationship diagram
```

| Layer | Responsibility |
|-------|----------------|
| **Domain** | Business rules (`BulkDiscountPolicy`), entities, no framework dependencies |
| **Application** | Orchestration, DTOs, FluentValidation, `IApplicationDbContext` abstraction (DIP) |
| **Infrastructure** | EF Core persistence, migrations, seed data |
| **Api** | REST endpoints, Problem Details errors, Swagger, static product search page |

## Assumptions

- **One active basket per customer** (enforced by unique index on `Baskets.CustomerId`)
- **Currency**: South African Rand (ZAR); prices **exclude VAT**
- **Quantity 0** on basket upsert removes the line item
- **Basket upsert is idempotent** — same product + quantity yields the same result
- **Product unit price** is read from catalogue at upsert time (snapshot stored on line item)
- **Orders** are separate from baskets and represent completed sales (seeded for analytics demo)

## Bulk discount tiers

| Quantity (same product, same basket) | Discount |
|--------------------------------------|----------|
| 1–4 | 0% |
| 5–9 | 5% |
| 10–19 | 10% |
| 20+ | 15% |

Line total = `unitPrice × quantity × (1 − discount%)`. Basket total = sum of line totals.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 8+ with compatible package versions)
- SQL Server LocalDB (included with Visual Studio) **or** Docker

## Run locally

### Option A — SQL Server LocalDB (Windows)

```bash
dotnet restore
dotnet ef database update --project src/ElectronicsStore.Infrastructure --startup-project src/ElectronicsStore.Api
dotnet run --project src/ElectronicsStore.Api
```

- **Swagger UI**: https://localhost:7xxx/swagger (see console for port)
- **Product search UI**: https://localhost:7xxx/ (simple HTML/JS page)

Migrations and seed data run automatically on startup.

### Option B — Docker Compose

```bash
docker compose up --build
```

API: http://localhost:5080/swagger  
Product search: http://localhost:5080/

### Apply stored procedure

After the database exists:

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d ElectronicsStore -i database/scripts/usp_GetTopProductsByMonth.sql
```

Then run: `EXEC dbo.usp_GetTopProductsByMonth;`

## API endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/customers/{id}` | Customer details (404 if not found) |
| `GET` | `/api/products?page=1&pageSize=10&search=tv` | Paginated product list with optional search |
| `GET` | `/api/customers/{customerId}/basket` | Current basket with discounts and total |
| `PUT` | `/api/customers/{customerId}/basket/items` | Add/update quantity — **requires API key** |

Errors return [RFC 7807 Problem Details](https://tools.ietf.org/html/rfc7807) JSON (no stack traces).

## Authentication

Write endpoints are protected with **API key** authentication (`X-Api-Key` header). Read endpoints remain public.

| Environment | API key (default) |
|-------------|-------------------|
| Local / Development | `dev-api-key-change-in-production` |
| Docker Compose | `docker-api-key-change-in-production` |
| Integration tests | `test-api-key` |

Override in production via environment variable: `ApiKey__Key`.

**Example — add item to basket:**

```http
PUT /api/customers/1/basket/items
X-Api-Key: dev-api-key-change-in-production
Content-Type: application/json

{ "productId": 1, "quantity": 5 }
```

In Swagger UI, click **Authorize** and enter the API key to test write endpoints.

## Front-end

A simple HTML/JS page at `/` queries `/api/products` with search and pagination.

## Tests

```bash
dotnet test
```

- **Unit tests**: `BulkDiscountPolicy` tier boundaries (4→5, 9→10, 19→20)
- **Integration tests**: Products API and basket API key auth (in-memory database)

## Seed data

- 5 customers, 12 electronics products
- 25 completed orders across April–June 2026 (for stored procedure demo)

Sample customer IDs: `1` (Thabo Mokoena), product IDs: `1` (Samsung TV), `3` (JBL Radio).

## Design patterns applied

- **Single Responsibility**: Controllers delegate to services; discount logic isolated in `BulkDiscountPolicy`
- **Open/Closed**: `IBulkDiscountPolicy` allows new discount strategies without changing basket service
- **Dependency Inversion**: Application depends on `IApplicationDbContext`, not EF Core directly
- **DRY**: Shared discount calculation; consistent Problem Details error handling
- **Repository pattern (lightweight)**: DbContext behind `IApplicationDbContext` — avoids over-abstraction

## Discussion

### 1. How would you deploy to GCP?

Containerise the API (Dockerfile included), push to **Artifact Registry**, deploy to **Cloud Run** for auto-scaling HTTP. Use **Cloud SQL for SQL Server** (or migrate to PostgreSQL on Cloud SQL). Store secrets in **Secret Manager**. Front static assets could move to **Cloud CDN** + Cloud Storage. CI/CD via **Cloud Build** or GitHub Actions triggering Cloud Run revisions.

### 2. What would you add before production?

Authentication/authorisation (**API keys on writes — implemented**), rate limiting, structured logging + distributed tracing (OpenTelemetry), health checks, input sanitisation audit, database backups, integration test suite with Testcontainers, API versioning, checkout/order placement flow, inventory management, and security scanning in CI.

### 3. External notification service (e.g. SMS on bulk order > 10 units)?

Publish a **domain event** (`BulkOrderThresholdExceeded`) from the basket service after save. An **outbox pattern** or message bus (Pub/Sub, RabbitMQ) delivers events to a separate notification worker that calls the SMS provider via an **`INotificationSender` interface**. The API never references Twilio/SNS directly — only the adapter in the worker does.

### 4. Main technical risk?

**Basket concurrency**: two simultaneous PUT requests for the same customer could race and lose updates without optimistic concurrency (row version) or transactional locking. At scale, this needs `RowVersion` on `Basket`/`BasketItem` or serialisable transactions.

## With more time

- Checkout flow converting basket → order
- Optimistic concurrency tokens
- JWT for customer-scoped access (API keys are service-to-service)
- Full Testcontainers integration tests against real SQL Server
- Azure DevOps / GCP deployment pipelines

## Submission checklist

- README with setup, architecture, assumptions
- Seed/sample data
- Swagger enabled
- Discount unit tests
- ERD (`docs/ERD.md`)
- Stored procedure (`database/scripts/usp_GetTopProductsByMonth.sql`)
- Discussion section
- Dockerfile, API key auth, CI pipeline, integration tests
