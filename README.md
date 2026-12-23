# AgriTrade Nexus

AgriTrade Nexus is an enterprise agricultural trade platform currently in Phase 1 engineering foundation.

## Current runtime

- Frontend: `http://localhost:3000`
- Backend API: `http://localhost:5099`
- OpenAPI: `http://localhost:5099/openapi/v1.json`
- Live health: `http://localhost:5099/health/live`
- Database readiness: `http://localhost:5099/health/ready`
- PostgreSQL: native PostgreSQL 18, local database `agritrade`

## Implemented foundation

- Next.js frontend scaffold.
- ASP.NET Core .NET 10 API scaffold.
- EF Core 10 and Npgsql PostgreSQL provider.
- Local database and application role.
- Initial EF migration creating `foundation_health_records`.
- Database-ready health endpoint.
- CORS for `http://localhost:3000`.
- One DbContext model test.

Business modules, authentication and tenant isolation are not implemented yet.

## Prerequisites

- Windows
- .NET SDK 10
- Node.js and npm
- Native PostgreSQL 18
- ASP.NET development user secrets for the local connection string

## Configure local database secret

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=<local-secret>" --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
```

## Start and validate

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-local.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\check-health.ps1
dotnet build src/backend/AgriTrade.slnx
dotnet test src/backend/AgriTrade.slnx --no-build
```

## Database setup

See:

- `documents/database/LOCAL_DATABASE_SETUP.md`
- `documents/testing/LOCAL_EXECUTION_VALIDATION.md`

Do not commit database passwords or use Docker/SQLite as a substitute for this PostgreSQL foundation.

## Repository rules

- Follow `MASTER_SPECIFICATION.md` and `AGENTS.md`.
- Do not claim database-backed or end-to-end functionality that is not implemented.
- Do not commit passwords or local secrets.
- Do not provision paid cloud infrastructure without approval.
- Wait for independent architectural review before implementing business features.
