# Changelog

## 2026-12-23 — Security approval gate
- Completed identity and organization security review.
- Added malformed/wrong/valid invitation-token unit tests.
- Corrected login result ordering and password-reset security stamp invalidation.
- Changed security stamp validation to run on every request.
- Applied sensitive endpoint rate limiting.
- Backend tests expanded to 5 passing tests.
- Security report: `documents/security/IDENTITY_SECURITY_REVIEW.md`.

## 2026-12-23 — Milestone 3.1 identity completion and hardening
- Added framework-managed email verification and password reset workflows.
- Added TOTP setup, verification, recovery codes and MFA login challenge APIs.
- Added platform administrator provisioning foundation.
- Added invitation acceptance/cancellation and member lifecycle APIs.
- Added security stamp invalidation and final-owner protections.
- Added verification, reset, MFA, invitation and administrator frontend routes.
- Added Playwright smoke tests: 2 passed.
- Backend tests: 3 passed.
- Unverified login was verified as HTTP 403.

## 2026-12-23 — Milestone 3 identity and organization foundation
- Added ASP.NET Core Identity with PostgreSQL persistence.
- Added secure cookie login, logout, lockout and session endpoints.
- Added antiforgery initialization and cookie-authenticated API mutations.
- Added organization, membership, business-role, invitation and audit entities.
- Applied `20261223102537_Milestone3IdentityOrganizations` migration.
- Added registration, login, organization creation/update/switch and membership APIs.
- Connected login and buyer/supplier onboarding UI to real APIs.
- Protected dashboard routing with session checks.
- Verified real buyer/supplier persistence and cross-tenant denial.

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

## 2026-12-23 — Milestone 3 validation
- Verified registration and organization persistence through PostgreSQL.
- Verified public API access returns 401.
- Verified buyer cross-tenant organization access returns 404.
- Backend tests passed: 2 succeeded, 0 failed.
- Frontend build and lint passed.
- Live and database-ready health endpoints passed.

## 2026-12-23 — Milestone 4 business verification and document management
- Added verification requirement, application, evidence, decision and eligibility entities.
- Added secure local document storage and document metadata/version/scan models.
- Applied migration `20261223142712_Milestone4BusinessVerificationDocuments`.
- Added one clearly labelled demonstration verification requirement.
- Added verification upload, submission, review, decision and eligibility APIs.
- Added verification workspace and administrator frontend routes.
- Verified fictional application creation, PDF upload and application submission.
- Backend tests: 7 passed.
- Playwright tests: 2 passed.

## 2026-12-23 — Milestone 4.1 independent architecture corrections
- Separated verification read-only auditor access from privileged review roles.
- Strengthened MFA session assurance to require paired MFA claims.
- Applied exact document-version migration and indexes.
- Partitioned identity-sensitive rate limits by endpoint and identity/IP.
- Added role canonicalization, MFA, role-policy and exact-version unit coverage.
- Backend build passed and backend tests increased to 10 passing tests.
- Added milestone review evidence under `documents/review/milestone-4-1/`.
- Enforced verification upload and decision state guards.
- Added exact-version quarantine checks and organization authorization to document downloads/evidence review.
- Removed verification application and organization member N+1 projections.
- Added production Data Protection key-directory fail-fast configuration.

## 2026-12-23 — Milestone 5 enterprise product catalog
- Added catalog categories, master products, aliases, variants, attributes, units, classifications, packaging, media and status history.
- Added migration `20261223174625_Milestone5EnterpriseProductCatalog` and applied it locally.
- Seeded 15 reference categories and 9 controlled units of measure.
- Added catalog application services, MFA catalog authorization and public/administrator APIs.
- Added public catalog search/detail routes and dashboard catalog administration UI.
- Backend tests: 13 passed. Frontend build/lint passed. Playwright: 3 passed.

## 2026-12-23 — Milestone 6 supplier listings and inventory
- Added supplier listing, price tier, market and allocation entities.
- Added warehouse, inventory lot, movement and reservation entities.
- Applied migration `20261223182204_Milestone6SupplierListingsInventory`.
- Added PostgreSQL stock reconciliation constraints and currency seed data.
- Added row-lock concurrency protection for reserve, release and adjustment operations.
- Added supplier workspace listing and inventory controls.
- Backend tests: 17 passed, 1 skipped. Native PostgreSQL concurrency test passed.
- Playwright smoke tests: 4 passed.

## 2026-12-24 — Milestone 7 marketplace and enterprise search
- Added marketplace listing search, facets, comparison, supplier directory, global search and saved listings, suppliers, shortlists and searches, with frontend pages.
- Added additive migration `Milestone7Marketplace` (not applied to the development database).
- Fixed antiforgery-protected endpoints, including login, returning 500.
- Fixed missing organization role checks, damage adjustments reducing physical quantity, and demonstration verification granting eligibility.
- Added business-role decision, product variant status and listing pause endpoints.
- Backend tests: 38 passed, 1 skipped. Playwright: 6 passed with seeded data.

## 2026-12-24 — Milestone 7.1 marketplace stabilization
- Added internal inventory quality release, listing-to-lot allocation, and listing target market and specification endpoints.
- Added migration `Milestone71InventoryRelease` (quality review history, status and quantity checks, allocation triggers); applied M7 and M7.1 to the development database.
- Enabled in-stock listing publication backed by allocated, released stock.
- Added grade, specification, processing method, target market, quantity and date filters, with frontend controls and demonstration labels.
- Added production rejection of demonstration eligibility and the `seed-demo` / `remove-demo` commands.
- Tuned marketplace queries and added an opt-in benchmark for 10,000 and 100,000 listings.
- Fixed MFA claims being dropped by security stamp refresh, and public header overflow on phones.
- Backend tests: 51 passed, 2 skipped. Playwright: 17 passed.
