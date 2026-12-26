# Time2Pay

Time2Pay tracks hours worked, accrued earnings and actual payments for one or more jobs.
It stores only facts entered by people (work days, pay rates, payments) and reference data
(exchange rates); everything derived — hours per period, accrued earnings, balance owed — is calculated.

> Work in progress. Employments, work days, compensation rates and expected salary at an hourly rate
> are implemented; payments, actual salary and monthly rates are next.

## Tech stack

- .NET 11, ASP.NET Core (controllers)
- EF Core 11 with PostgreSQL 18 (Npgsql), snake_case naming
- React 19, TypeScript, Vite, Mantine, TanStack Query
- Keycloak for authentication (OpenID Connect)
- OpenTelemetry → .NET Aspire Dashboard
- Docker Compose for local infrastructure and production, nginx as the reverse proxy
- GitHub Actions for CI and Docker images

## Architecture

N-tier, one project per layer. Dependencies point downwards only.

```
Time2Pay.API  →  Time2Pay.BLL  →  Time2Pay.DAL
                      ↓
                 Time2Pay.DTO

Time2Pay.Shared is used by every layer.
```

| Project | Responsibility |
|---|---|
| `Time2Pay.API` | Controllers, HTTP concerns, mapping service errors to ProblemDetails |
| `Time2Pay.BLL` | Services, business rules, Result pattern, entity ↔ DTO mapping |
| `Time2Pay.DAL` | `Time2PayDbContext`, entities, EF configurations, migrations, interceptors |
| `Time2Pay.DTO` | Request and response contracts |
| `Time2Pay.Shared` | Constants, enums, value objects, SQL helpers |
| `Time2Pay.WebApp` | React single-page app; its API types are generated from the OpenAPI document |

Services return `Result` / `Result<T>` for expected failures (not found, conflict, validation);
the API turns them into ProblemDetails responses.

## Getting started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- EF Core CLI: `dotnet tool install -g dotnet-ef`

### 1. Start the infrastructure

```powershell
.\scripts\dev-infra.ps1 up
```

This starts PostgreSQL, Keycloak and the Aspire Dashboard. Other actions: `down`, `restart`, `logs`.

On the first run, open Keycloak and create the `time2pay` realm by hand with two clients: `time2pay-webapp`
(public, redirect URI and web origin `http://localhost:5173`) and `time2pay-api`. Access tokens must include `time2pay-api`
in the audience.

### 2. Run the API

```powershell
dotnet run --project src/Time2Pay.API --launch-profile https
```

The API applies migrations on startup. In Development it also seeds a test employment.

### 3. Run the web app

```powershell
cd src/Time2Pay.WebApp
npm install
npm run dev
```

After changing API contracts, run `npm run gen:api` while the API is running to regenerate the types.

| Service | URL |
|---|---|
| API | http://localhost:5228, https://localhost:5229 |
| Web app | http://localhost:5173 |
| API reference (Scalar) | https://localhost:5229/docs |
| OpenAPI document | https://localhost:5229/openapi/v1.json |
| Keycloak | http://localhost:8080 (`admin` / `admin`) |
| Aspire Dashboard | http://localhost:18888 |
| PostgreSQL | localhost:5432 (`postgres` / `postgres`, database `time2pay`) |

## API

All endpoints require a Keycloak access token. Each resource supports the same operations:

| Method | Route | Success |
|---|---|---|
| `GET` | `/{resource}` | `200 OK`, paginated |
| `GET` | `/{resource}/{id}` | `200 OK` |
| `POST` | `/{resource}` | `201 Created` |
| `PUT` | `/{resource}/{id}` | `204 No Content` |
| `DELETE` | `/{resource}/{id}` | `204 No Content` |

Resources:

- `/employments`
- `/employments/{employmentId}/workdays`
- `/employments/{employmentId}/rates`

`GET /employments/{employmentId}/workdays/statistics` returns worked days, hours and salary for a period.

Errors are returned as [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457).
Sample requests are in `src/Time2Pay.API/Time2Pay.API.http`.

## Database migrations

`scripts/ef.ps1` wraps `dotnet ef` and fills in the project, startup project, context
and output folder:

```powershell
.\scripts\ef.ps1 Time2Pay migrations add <MigrationName>
.\scripts\ef.ps1 Time2Pay database update
```

Any other `dotnet ef` arguments are passed through as is.

## Documentation

- [Database schema](docs/database.md), with the ER diagram source in `docs/database.eraser`

## CI

- `build.yml` restores, builds, tests and publishes the solution on pull requests to `main`.
- `docker.yml` builds the API and web app images on every push to `main` and publishes them to GitHub Container Registry.

## Production

`compose.prod.yaml` runs the published images with PostgreSQL, Keycloak, the Aspire Dashboard and nginx.
It reads secrets from `.env` and TLS certificates from `/etc/letsencrypt`.

```bash
docker compose -f compose.prod.yaml pull
docker compose -f compose.prod.yaml up -d
```
