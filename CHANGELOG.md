# Changelog

## 2026-12-23 — Frontend design system and application foundation
- Replaced the Next.js starter homepage with the AgriTrade Nexus public website.
- Added public navigation and sections for marketplace, buyers, suppliers, trade services, compliance and company information.
- Added responsive enterprise header, footer, card, status, KPI and workspace components.
- Added login, registration, buyer registration and supplier registration interfaces.
- Added buyer, supplier and administrator dashboard foundations with explicit unavailable states.
- Added responsive application sidebar, top navigation, search, organization workspace and settings foundation.
- Added light/dark theme controls and environment-based API configuration.
- Added implementation screenshots under `documents/designs/implementation`.
- Authentication, organization persistence and trading data APIs remain unimplemented.

## 2026-12-23 — PostgreSQL and EF Core foundation
- Installed and verified PostgreSQL 18 natively on Windows.
- Created the `agritrade` database and dedicated application role.
- Stored the application connection credential in ASP.NET user secrets outside Git.
- Added Npgsql and EF Core 10 foundation packages.
- Added `AgriTradeDbContext`, foundation health entity and initial migration.
- Applied `20261223093037_InitialFoundation` successfully.
- Added live and database-ready API health endpoints.
- Verified database persistence through `/health/ready`.

## 2026-12-22 — Local execution setup
- Added Windows setup, start, stop and health-check scripts.
- Added local execution validation documentation.
- Updated README and project status.

## 2026-12-22 — Engineering foundation investigation
- Added the engineering foundation review and local database setup documents.
- Confirmed API startup is independent of database connectivity.

## 2026-12-22 — Phase 1 engineering foundation
- Added Next.js, ASP.NET Core and xUnit project foundations.

## 2026-12-22 — Phase 0 initialization
- Added the complete Phase 0 architectural documentation set.
