# AgriTrade Nexus

AgriTrade Nexus is a modular enterprise agricultural B2B marketplace and supply-chain platform for the initial Indian market, designed for controlled international expansion.

## Current state

- Phase: 1 — Engineering Foundation
- Frontend: Next.js, React, TypeScript and Tailwind CSS
- Backend: ASP.NET Core .NET 10 modular monolith foundation
- Database: PostgreSQL through Docker Compose for local development
- Cloud resources: not provisioned
- Government, banking and regulatory integrations: not implemented or assumed

## Repository structure

- `MASTER_SPECIFICATION.md` — source product requirements
- `AGENTS.md` — repository engineering rules
- `src/frontend` — Next.js web application
- `src/backend/AgriTrade.Api` — ASP.NET Core API foundation
- `tests/AgriTrade.Tests` — backend xUnit foundation
- `docker-compose.yml` — local PostgreSQL service
- Phase 0 architecture and implementation documents in the repository root

## Prerequisites

- Node.js 24 or a supported compatible release
- npm 11 or a compatible release
- .NET SDK 10.0
- Docker Desktop with Compose

## Local setup

```powershell
cd "C:\Users\nissanil\OneDrive - Publicis Groupe\Documents\Project_TSC"
docker compose up -d postgres
npm --prefix src/frontend install
npm --prefix src/frontend run dev
dotnet run --project src/backend/AgriTrade.Api/AgriTrade.Api.csproj
```

## Validation

```powershell
npm --prefix src/frontend run build
dotnet build src/backend/AgriTrade.slnx
dotnet test src/backend/AgriTrade.slnx --no-build
```

## Repository rules

- Read `AGENTS.md` before implementation.
- Follow `MASTER_SPECIFICATION.md` as the source of truth.
- Work incrementally and obtain approval for each milestone.
- Do not claim regulatory, security or integration compliance without evidence.
- Update `PROJECT_STATUS.md` and `CHANGELOG.md` after each milestone.

## Next action
Owner review of Phase 0 documents and decisions, especially:
1. Identity provider
2. Initial cloud topology and region
3. Verified India–US compliance scope and specialist ownership
4. MVP approval before Phase 1 implementation
