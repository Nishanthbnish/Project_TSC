# Local Execution Validation

## Current implementation status

The repository currently contains template/scaffold functionality only:

- The frontend is the generated Next.js starter page.
- The backend exposes a generated WeatherForecast endpoint.
- There is no organization, authentication, product, marketplace or trade implementation.
- There is no PostgreSQL provider, DbContext or migration.
- The existing empty xUnit test has no assertions.

See `documents/testing/ENGINEERING_FOUNDATION_REVIEW.md` for the complete architecture and runtime findings.

## Windows scripts

From the repository root:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup-local.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\start-local.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\check-health.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\stop-local.ps1
```

## Prerequisites

- Windows with user access to the repository.
- .NET SDK 10.
- Node.js 24 and npm 11 or approved compatible versions.
- PostgreSQL 18 native installation for the database foundation; Docker is not required.
- PostgreSQL is not yet confirmed installed.

## Startup behavior

`start-local.ps1` launches the backend and frontend in separate PowerShell windows. It does not start or configure PostgreSQL.

`check-health.ps1` verifies:

- Next.js root page.
- Backend OpenAPI JSON.
- Generated WeatherForecast endpoint.

It does not verify database connectivity because no database-backed functionality exists.

## PostgreSQL blocker

Until PostgreSQL is installed and EF Core/Npgsql is implemented:

- Database reads and writes cannot be tested.
- Migrations cannot be applied.
- Seed data cannot be persisted.
- Authentication and tenant isolation cannot be tested.

Do not replace PostgreSQL with SQLite or an in-memory implementation.

## Actual validation available today

### Can be validated

- Frontend build and process startup.
- Backend build and process startup.
- OpenAPI document availability.
- Template WeatherForecast response.
- Empty test project execution.

### Cannot be validated

- PostgreSQL connection.
- EF migrations or constraints.
- Persistent application restart behavior.
- Authentication.
- Organization onboarding.
- Buyer/supplier workflows.
- Catalog or marketplace search.
- Authorization and tenant isolation.
