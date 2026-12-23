# Local PostgreSQL Database Setup

## Verified local state

- PostgreSQL: 18.7 native Windows installation
- Service: `postgresql-x64-18`, running
- Host: `localhost`
- Port: `5432`
- Database: `agritrade`
- Application role: `agritrade`
- Authentication: SCRAM-SHA-256
- Secret storage: ASP.NET development user secrets outside Git
- Migration: `20261223093037_InitialFoundation` applied
- Table: `foundation_health_records`
- Health check: `/health/ready`

## Secret configuration

The application reads `ConnectionStrings:DefaultConnection` from ASP.NET configuration. The local development value is stored in .NET user secrets and must not be written to source control.

Verify or update it with:

```powershell
dotnet user-secrets list --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=agritrade;Username=agritrade;Password=<local-secret>" --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
```

## Migration commands

```powershell
dotnet ef migrations list --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj --startup-project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
dotnet ef database update --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj --startup-project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
```

## Verification

```powershell
& 'C:\Program Files\PostgreSQL\18\bin\pg_isready.exe' -h localhost -p 5432
Invoke-RestMethod http://localhost:5099/health/live
Invoke-RestMethod http://localhost:5099/health/ready
```

## Security notes

- The `postgres` administrator password must not be stored in repository files.
- The `agritrade` application role is local and should not be granted superuser privileges.
- Passwordless trust authentication is not used for normal operation.
- The original local-only SCRAM configuration was restored.
