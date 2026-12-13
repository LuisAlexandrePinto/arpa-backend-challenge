# Arpa Backend Challenge

RESTful API built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, and **PostgreSQL**, secured with **Keycloak (OAuth 2.0 / JWT Bearer)** and structured around **Clean Architecture** and **CQRS**.

---

## 1. How to Run the Project

### Option A: Docker Compose (Recommended)

Starts **PostgreSQL 17**, **Keycloak 26.1** (with `docker/keycloak/arpa-realm.json` pre-imported), and the **.NET 10 API** automatically, applying EF Core migrations on startup.

#### Prerequisites
- [Docker Desktop](https://docker.com)

#### Start the Stack
```bash
docker compose up --build
```

Once all containers are running:
- **Scalar Interactive API Docs:** `http://localhost:5000/scalar/v1`
- **OpenAPI Specification:** `http://localhost:5000/openapi/v1.json`
- **Keycloak Admin Console:** `http://localhost:8080` (`admin` / `admin`)

---

### Option B: Standalone Local Setup (Without Docker)

Automation scripts are included in `scripts/` to bootstrap and run PostgreSQL, Keycloak, and the API locally on Windows without Docker.

#### Prerequisites
- [.NET 10 SDK](https://microsoft.com)
- [PostgreSQL 17+](https://postgresql.org) and [Java 21+ (OpenJDK)](https://adoptium.net) *(installed automatically on Windows via `winget` by the setup scripts if missing)*

#### One-Time Setup
1. **Install/verify PostgreSQL and create the `arpa_user` role and `arpadb` database:**
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\setup-postgres.ps1
   ```
   *(On Linux/macOS, run `psql -U postgres -f scripts/init-db.sql`)*

2. **Download Keycloak 26.1.0, import `arpa-realm.json`, and configure .NET User Secrets:**
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\setup-keycloak.ps1
   ```

#### Start the Local Environment
Starts the PostgreSQL service, launches Keycloak in the background, waits for port `8080`, and runs the .NET 10 API from a single terminal:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-local.ps1
```
*(Press `Ctrl + C` to stop both the API and the background Keycloak process).*

Open the Scalar UI at `http://localhost:5041/scalar/v1`.

---

### Authenticating & Verifying Endpoints

Pre-configured test credentials in `arpa-realm`:
- **Realm:** `arpa-realm` | **Client ID:** `arpa-api`
- **Username:** `admin` | **Password:** `admin123`

#### Automated End-to-End Smoke Test
Runs a full CRUD, name filter, pagination, and `409 Conflict` verification against the live stack:
```powershell
# Against local run-local.ps1 / dotnet run (default port 5041):
powershell -ExecutionPolicy Bypass -File .\scripts\smoke-test.ps1

# Against Docker Compose (port 5000):
powershell -ExecutionPolicy Bypass -File .\scripts\smoke-test.ps1 -BaseUrl "http://localhost:5000"
```

#### Manual Token Request (`curl`)
```bash
curl -X POST "http://localhost:8080/realms/arpa-realm/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=arpa-api" \
  -d "grant_type=password" \
  -d "username=admin" \
  -d "password=admin123"
```
Paste the returned `access_token` into Scalar's **Bearer Token** field (or pass `Authorization: Bearer <token>`) to call `POST`, `PUT`, and `DELETE` endpoints.

### Running Automated Unit & Integration Tests
```bash
dotnet test
```

---

## 2. Technical Decisions

- **Clean Architecture & CQRS (MediatR + FluentValidation):**
  Separating the solution into `Domain`, `Application`, `Infrastructure`, and `Api` enforces clear boundaries: business invariants live inside domain entities (`Product`, `ProductType`), EF Core is abstracted behind `IApplicationDbContext`, and input validation runs automatically via a MediatR `ValidationBehavior` pipeline before reaching any handler.
- **Strict Input Contracts & Payload Rejection:**
  Dedicated request records (`CreateProductRequest`, `UpdateProductRequest`, `CreateProductTypeRequest`, `UpdateProductTypeRequest`) combined with `JsonUnmappedMemberHandling.Disallow` ensure clients cannot send read-only or unknown fields (`id`, `creationDateTime`, `lastUpdateDateTime`, `productTypeName`), immediately returning `400 Bad Request`.
- **Standardized Error Handling (`IExceptionHandler` + `ProblemDetails`):**
  All validation errors (`400`), missing entities (`404`), business conflicts (`409`), and malformed JSON payloads (`400`) are handled centrally by `GlobalExceptionHandler` and returned as consistent `ProblemDetails` / `ValidationProblemDetails` JSON responses without exposing stack traces.
- **Referential Integrity & Deletion Protection:**
  Deleting a `ProductType` that still has associated `Products` is prevented both at the application layer (`ConflictException` -> `409 Conflict` with a clear explanation) and at the PostgreSQL foreign key level (`DeleteBehavior.Restrict`).
- **OAuth 2.0 / JWT Authentication with Keycloak:**
  Read endpoints (`GET`) are public so catalog data can be browsed freely, while state-changing endpoints (`POST`, `PUT`, `DELETE`) require a valid JWT Bearer token issued by Keycloak. `ValidIssuers` accepts both `localhost:8080` and `keycloak:8080` so tokens validate seamlessly whether the API runs on the host or inside Docker. Additionally, `BearerSecuritySchemeTransformer` exposes Bearer authentication directly in the Scalar UI.
- **Automated Migrations & Infrastructure as Code:**
  EF Core migrations run automatically at startup (`MigrateAsync()`), and the Keycloak realm (`docker/keycloak/arpa-realm.json`) is pre-configured as code so both Docker and local setups work out of the box with zero manual UI configuration.
- **Self-Contained Testing Strategy:**
  Unit and integration tests (`WebApplicationFactory<Program>`) use isolated EF Core In-Memory databases and a lightweight test authentication handler so `dotnet test` runs fast without requiring Docker or external services. Real PostgreSQL persistence and Keycloak JWT authentication are verified end-to-end via `scripts/smoke-test.ps1`.

---

## 3. Possible Future Improvements

- **Role-Based Access Control (RBAC):** Introduce granular Keycloak roles/scopes (e.g., `catalog:read`, `catalog:write`, `catalog:admin`) to distinguish standard editors from administrators permitted to delete product types.
- **Testcontainers for Integration Tests:** Replace EF Core In-Memory in integration tests with `Testcontainers.PostgreSql` so automated tests also exercise PostgreSQL-specific column types (`text[]`), SQL migrations, and database-level foreign key constraints in CI/CD pipelines.
- **Caching & Optimistic Concurrency:** Add distributed caching (`IDistributedCache` / Redis) for read-heavy `GET` endpoints and concurrency tokens (`xmin` / `RowVersion`) to prevent lost updates during concurrent edits.
- **Advanced Filtering, Sorting & Soft Delete:** Extend `GET /api/products` with filtering by `productTypeId`, price range, and tags, configurable sorting options, and soft-delete / audit history tracking.
- **Observability, Health Checks & Rate Limiting:** Integrate OpenTelemetry tracing/metrics, structured logging (Serilog), `/health` endpoints for container orchestration, and ASP.NET Core rate limiting to protect public endpoints under high load.
- **Central Package Management (`Directory.Packages.props`):** Centralize NuGet package versions at the solution root to simplify dependency upgrades across all projects.
