# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Time2Pay tracks hours worked, pay rates and (planned) actual payments for one or more jobs. Core principle: the database stores only facts entered by people; hours, accrued earnings and balances are calculated, never stored.

## Who writes what

- **Backend: the user writes it themselves.** Explain, review and show examples in chat, but do not edit backend code unless they explicitly ask for the change.
- **Frontend (`src/Time2Pay.WebApp`): Claude writes it.** The exception is the API hooks in `src/hooks`: sometimes the user writes them, sometimes Claude. If the request does not say who, ask.

## Commands

Run from the repository root (PowerShell).

```powershell
.\scripts\dev-infra.ps1 up                                      # PostgreSQL, Keycloak, Aspire Dashboard (also: down, restart, logs)
dotnet run --project src/Time2Pay.API --launch-profile https    # API on http://localhost:5228 and https://localhost:5229, Scalar UI at /docs
dotnet build Time2Pay.slnx

.\scripts\ef.ps1 Time2Pay migrations add <Name>                 # wraps dotnet ef, fills in project, startup project, context and output folder
.\scripts\ef.ps1 Time2Pay database update
```

There are no test projects yet; `dotnet test` in CI runs nothing.

Frontend, from `src/Time2Pay.WebApp`:

```powershell
npm run dev        # http://localhost:5173
npm run build      # tsc -b && vite build
npm run lint
npm run gen:api    # regenerates src/api/schema.d.ts from the API running on :5228
```

## Backend

.NET 11, EF Core 11 (Npgsql). N-tier, dependencies point downwards only: `API → BLL → DAL`, with `DTO` (contracts) and `Shared` (constants, enums, SQL helpers, `DateRange`) below them. Package versions live in `Directory.Packages.props`, common build settings in `Directory.Build.props`.

**Request flow.** Controller → service → `Time2PayDbContext` directly (no repositories). Services run the FluentValidation validator themselves and return `Result` / `Result<T>`; expected failures are never thrown. Controllers call `result.Match(..., ToProblem)`, and `BaseController.ToProblem` maps `ErrorType` to a status code and ProblemDetails. The error code becomes the ProblemDetails `title`; the frontend matches on some of these codes (`STATISTICS_ERRORS` in `src/api/types.ts`), so renaming a code in `BLL/Errors` can break it.

**Ownership.** `UserId` is the Keycloak subject claim; there is no users table. Every query must be scoped with the `ByUserId` extension or compare the owner explicitly, as the create methods do. Entities that belong to a job implement `IEmploymentScoped`, which gives them `ByUserId` and `ByEmploymentId` (in `EmploymentHelpers`).

**Mapping.** Written by hand, no mapping library. Each entity has a static `*Helpers` class in `BLL/Helpers/<Entity>`:

- One `Expression<Func<TEntity, TModel>>` is the only place that maps an entity to its model. `ProjectToModel()` returns it for `.Select(...)`, so the mapping runs in SQL and only the needed columns are read; `ToModel()` uses the same expression compiled, for entities already in memory. Add a new field there once and both work.
- `ToEntity()` maps a create model to a new entity and generates its id. The owner (`userId` or `employmentId`) is a parameter, never taken from the request body.
- `ProjectToSetters()` (`ProjectToUpdate()` for employments) maps an update model to `ExecuteUpdateAsync` setters.

Read queries use `ProjectToModel()` instead of loading entities. Services and controllers never map fields inline.

**Writes.** Creates go through `SaveChangesAsync`, where `UpdateAuditEntityInterceptor` fills the audit fields. Updates and deletes use `ExecuteUpdateAsync` / `ExecuteDeleteAsync`, which bypass the interceptor, so setters must set `LastModifiedAtUtc` explicitly.

**Entities.** Ids are strings, `<prefix><guid v7>`, created by `IdGenerator.PrefixId<T>()` from `IPrefix`. Employments are soft-deleted; query filters hide them and everything that belongs to them.

**Validation.** Create and update validators share an abstract `*ValidatorBase<TModel>` over the DTO interface. Messages are constants in `Shared/Constants.cs`; `{Placeholders}` in them are filled in by FluentValidation.

## Database

PostgreSQL, schema `time_2_pay`, snake_case names. The API applies migrations on startup in every environment; in Development it also seeds a test employment with an empty `UserId`.

- Business rules are also enforced by CHECK constraints in `DAL/Configuration`, with SQL and names built by `SqlHelpers`. Two constraints with the same name on one table do not fail: EF silently keeps the last one.
- Enums have `None = 0`, are stored as strings and are limited by a CHECK built from the enum's values. Adding or renaming a value therefore needs a migration.
- `work_days.duration_minutes` is a computed column.
- `docs/database.md` describes the target design and is partly ahead of or behind the code (payments, exchange rates, calendar, ASP.NET Identity users). The code is the source of truth.

Not finished: payments (`Payment` entity exists, its configuration is commented out), statistics for `SalaryType.Actual` and for monthly rates.

## Frontend

`src/Time2Pay.WebApp`: React 19, TypeScript, Vite, Mantine. UI text is in Ukrainian.

- API types come from the generated `src/api/schema.d.ts`; never edit it by hand. `src/api/types.ts` holds aliases and display labels for enums.
- `$api` in `src/api/client.ts` (openapi-fetch + openapi-react-query) attaches the token and turns non-2xx responses into `ApiError`. Components use it through the hooks in `src/hooks`, which also invalidate the related queries.
- Auth is Keycloak via `react-oidc-context` (realm `time2pay`, client `time2pay-webapp`; the API's audience is `time2pay-api`). The realm is not in the repository and is configured by hand.

## Deployment

A push to `main` builds the `api` and `webapp` images and publishes them to GHCR with the `main` tag. `compose.prod.yaml` runs them behind nginx (`nginx/default.conf`), which serves the web app at `/`, strips `/api/` before proxying to the API, and serves Keycloak on its own subdomain. The database and Aspire Dashboard ports are bound to `127.0.0.1` on purpose and are reached through an SSH tunnel. Web app settings from `.env.production` are baked in at image build time.
