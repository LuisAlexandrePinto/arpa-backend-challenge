# Arpa Backend Challenge

RESTful API built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, and **PostgreSQL**, secured with **Keycloak (OAuth 2.0 / JWT Bearer)** and structured around **Clean Architecture** and **CQRS**.

## Architecture & Key Features

- **Clean Architecture & CQRS:** Organized into `Domain`, `Application`, `Infrastructure`, and `Api` layers using **MediatR** and **FluentValidation** (`ValidationBehavior` pipeline).
- **Authentication & Authorization (Keycloak):** `GET` endpoints are publicly accessible so catalog data can be browsed freely, while state-changing operations (`POST`, `PUT`, `DELETE`) require a valid JWT Bearer token issued by **Keycloak** (`arpa-realm`).
- **Strict Payload Validation:** Configured with `JsonUnmappedMemberHandling.Disallow` and dedicated request contracts to reject unknown or read-only fields (`id`, `creationDateTime`, `lastUpdateDateTime`, `productTypeName`) with `400 Bad Request`.
- **Business Rules & Data Integrity:** Prevents deleting a `ProductType` that has associated `Products` (`409 Conflict` + `DeleteBehavior.Restrict` foreign key).
- **Pagination & Filtering:** Case-insensitive name search (`name`) and paginated results (`pageNumber`, `pageSize`) on `GET /api/products`.
- **Interactive API Docs:** OpenAPI specification (`/openapi/v1.json`) and **Scalar UI** (`/scalar/v1`) with integrated Bearer Token authentication.
- **Automated Testing & Scripts:** Unit tests (Domain & Application handlers), HTTP integration tests (`WebApplicationFactory<Program>`), and PowerShell/SQL automation scripts in `scripts/`.

---

## Option 1: Quick Start with Docker Compose (Recommended)

Starts **PostgreSQL 17**, **Keycloak 26.1** (with `docker/keycloak/arpa-realm.json` pre-imported), and the **.NET 10 API** automatically, applying EF Core migrations on startup.

### Prerequisites
- [Docker Desktop](https://docker.com)

### Run the Stack
```bash
docker compose up --build
```

Once running:
- **Scalar API Documentation:** `http://localhost:5000/scalar/v1`
- **OpenAPI JSON:** `http://localhost:5000/openapi/v1.json`
- **Keycloak Admin Console:** `http://localhost:8080` (`admin` / `admin`)

---

## Option 2: Manual Local Setup (Standalone PostgreSQL & Keycloak)

Automation scripts are provided in `scripts/` to bootstrap a standalone local environment without Docker.

### Prerequisites
- [.NET 10 SDK](https://microsoft.com)
- [PostgreSQL 17+](https://postgresql.org) and [Java 21+ (OpenJDK)](https://adoptium.net) *(installed automatically on Windows via `winget` by the setup scripts if missing)*

### Steps
1. **Install/verify PostgreSQL and create the dedicated user (`arpa_user`) and database (`arpadb`):**
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\setup-postgres.ps1
   ```
   *(Or manually on any OS: `psql -U postgres -f scripts/init-db.sql`)*

2. **Bootstrap Keycloak 26.1, import `arpa-realm.json`, and configure .NET User Secrets:**
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\setup-keycloak.ps1
   ```

3. **Run the API in a second terminal:**
   ```bash
   dotnet run --project src/ArpaBackendChallenge.Api
   ```
   Open the Scalar UI at the URL shown in the console (typically `http://localhost:5041/scalar/v1`).

---

## Authenticating Requests & End-to-End Verification

Pre-configured test credentials in `arpa-realm`:
- **Realm:** `arpa-realm` | **Client ID:** `arpa-api`
- **Username:** `admin` | **Password:** `admin123`

### Automated Smoke Test (PowerShell)
Verifies token generation, CRUD operations, pagination, and `409 Conflict` handling against the live stack:
```powershell
# Against local dotnet run (default port 5041):
powershell -ExecutionPolicy Bypass -File .\scripts\smoke-test.ps1

# Against Docker Compose (port 5000):
powershell -ExecutionPolicy Bypass -File .\scripts\smoke-test.ps1 -BaseUrl "http://localhost:5000"
```

### Obtain an Access Token Manually (`curl`)
```bash
curl -X POST "http://localhost:8080/realms/arpa-realm/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=arpa-api" \
  -d "grant_type=password" \
  -d "username=admin" \
  -d "password=admin123"
```

---

## Running Automated Tests

All 13 unit and integration tests run self-contained (using EF Core In-Memory and a test authentication handler) without requiring Docker or external services:

```bash
dotnet test
```

## API Endpoints

### Product Types (`/api/product-types`)
- `GET /api/product-types` — List all product types *(Public)*
- `GET /api/product-types/{id}` — Get a product type by ID *(Public)*
- `POST /api/product-types` — Create a product type *(Requires Bearer Token)*
- `PUT /api/product-types/{id}` — Update a product type *(Requires Bearer Token)*
- `DELETE /api/product-types/{id}` — Delete a product type *(Requires Bearer Token; returns `409 Conflict` if products are associated)*

### Products (`/api/products`)
- `GET /api/products?name=&pageNumber=1&pageSize=10` — List products with optional name filter and pagination *(Public)*
- `GET /api/products/{id}` — Get a product by ID *(Public)*
- `POST /api/products` — Create a product *(Requires Bearer Token)*
- `PUT /api/products/{id}` — Update a product *(Requires Bearer Token)*
- `DELETE /api/products/{id}` — Delete a product *(Requires Bearer Token)*
