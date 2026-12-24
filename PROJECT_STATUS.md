# Project Status

## Current phase
Milestone 7.1 — Marketplace stabilization and commercial readiness; implemented, awaiting owner review. RFQ work has not started.

## Milestone 7.1 (2026-12-24)
### Completed
- Internal inventory release (`PendingReview`, `Released`, `Quarantined`, `Rejected`, `Expired`) with role checks, MFA, reviewer, reason, evidence reference and history. `Released` means available for internal commercial allocation; it is not certification or regulatory approval.
- Listing-to-lot allocation with organization, variant, unit, status, expiry and over-allocation checks, enforced by row locks and database triggers.
- In-stock listings publish and stay visible only while released, unexpired allocated stock covers the minimum order quantity.
- Demonstration eligibility is rejected at startup outside Development; demonstration records are labelled in the UI.
- Filters: grade, typed specifications, processing method, origin, target market, order quantity, listing mode, currency, publication and update dates.
- `seed-demo` / `remove-demo` for fictional local data (`documents/development/DEMO_DATA.md`).
- Search query tuning from the benchmark (`documents/marketplace/performance/`).
- Fixed: the security stamp refresh dropped MFA claims, so MFA-protected actions returned 403 (approved by the owner). Fixed: the public header overflowed at phone width.

### Database
- Development database `agritrade`: 8 migrations applied, including `Milestone7Marketplace` and `Milestone71InventoryRelease`. Backed up first, rehearsed on a restored copy (up, down, up). Users and organizations preserved. Demo data was not seeded there.

### Test results
- Backend: 51 passed, 0 failed, 2 skipped (an obsolete placeholder reservation test, which passed when temporarily enabled; and the opt-in benchmark, run separately and passed).
- Frontend lint and production build passed. Playwright: 17 passed against a throwaway seeded database.
- Performance (P95, local sequential requests): all scenarios met their targets at 10,000 listings; at 100,000 all but browse with facets (811 ms against 750 ms).

### Known issues
- No UI for quality release, allocation, specifications or target markets (API only).
- A supplier's own authorized member releases its stock; there is no independent reviewer or separation of duties.
- Allocation needs the same unit on lot and listing.
- Older listing and inventory endpoints do not return RFC 9457 errors.
- Search load under concurrency was not measured.
- Dark theme brand text has low contrast; on phones the filter panel is long before results.
- `New folder/` (old frontend scaffold with `node_modules`) is untracked; deletion awaits owner approval.
- Orphan file `Migrations/20261223142311_Milestone4BusinessVerificationDocuments.cs` is never executed; left in place.
- Milestone 7.1 changes are not committed.

## Milestone 7 (history)

Previously: Milestone 7 — Intelligent B2B Marketplace and Enterprise Search; implemented with the limitations below, awaiting owner and independent architectural review

The owner approved starting Milestone 7 in chat on 2026-12-24. No independent review of Milestone 6 was performed; only an AI prerequisite review, whose blockers were fixed in this milestone.

## Milestone 7
### Completed
- Prerequisite fixes: organization role checks on inventory and listing changes, damage adjustments no longer reduce physical quantity, demonstration verification no longer grants eligibility by default, business-role decision, variant status and listing pause endpoints.
- Fixed a pre-existing defect: every antiforgery-protected endpoint, including login, returned 500.
- Marketplace search, facets, comparison, supplier directory, global search and private saved items (API and frontend).
- Migration `Milestone7Marketplace` (additive).

### Decisions
- Search uses PostgreSQL with rule-based ranking; no external search engine or AI.
- Keyset pagination; no currency conversion; price visibility is enforced in filtering and sorting.

### Test results
- Backend: 38 passed, 0 failed, 1 skipped. Frontend lint and build passed.
- Playwright: 6 passed against a seeded throwaway database; final run without seed data 5 passed, 1 skipped.

### Superseded
The Milestone 7 known issues were addressed or restated under Milestone 7.1 above. Milestones 5 to 7 were committed as `f74ddc3`.

### Documentation
`documents/marketplace/`

## Completed work
- Added verification requirement, version, application, evidence, decision and state history entities.
- Added business document, document version and scan-result entities.
- Applied migration `20261223142712_Milestone4BusinessVerificationDocuments`.
- Seeded a clearly labelled demonstration requirement.
- Added local document storage outside public web directories.
- Added PDF/JPEG/PNG signature, MIME and 10 MB validation.
- Added authenticated document upload and download authorization.
- Added draft, submission, evidence review, overall decision and eligibility APIs.
- Added verification and administrator frontend routes.
- Added verification architecture, state machine and document storage documentation.
- Restricted document upload and overall application decisions to valid application states.
- Download authorization now validates organization membership and exact latest document-version quarantine status.
- Evidence review validates the exact referenced document version rather than mutable parent metadata.
- Verification application list mapping now batch-loads requirement rows and avoids per-row queries.
- Organization member role projection now batch-loads roles and avoids N+1 queries.
- Production Data Protection key storage now requires an external configured key directory.
- Added the global `catalog` schema with categories, products, aliases, variants, attributes, units, classifications, packaging, media and status history.
- Applied migration `20261223174625_Milestone5EnterpriseProductCatalog` to an isolated test database and the local development database.
- Seeded 15 clearly labelled reference categories and 9 controlled units of measure.
- Added CatalogService, catalog API contracts, authorization policy and `CatalogController` routes.
- Added public catalog search/detail pages and the MFA-restricted catalog administration workspace.
- Added supplier listings, pricing and inventory management entities and APIs.
- Enhanced catalog search with supplier and inventory filters.
- Added administrator workflows for supplier and inventory management.
- Integrated supplier listings with the global catalog schema.
- Added supplier listing, price-tier, listing-market, specification and status-history entities.
- Added warehouse, inventory lot, movement and reservation entities.
- Applied migration `20261223182204_Milestone6SupplierListingsInventory` to an isolated test database and confirmed the local development database is migrated.
- Added listing publication eligibility, supplier-role authorization, decimal pricing, lot allocation and stock reconciliation controls.
- Added PostgreSQL row locking for reservation, release and adjustment concurrency.

## Test evidence
- Backend build: passed.
- Backend tests: 17 passed, 1 skipped.
- Native PostgreSQL 800 kg reservation row-lock test: passed.
- Frontend build and lint: passed.
- Playwright smoke tests: 4 passed.
- Isolated Milestone 6 PostgreSQL migration: passed.
- Runtime health endpoint and public category/search endpoints: passed.
- Anonymous verification route: 401.
- Fictional PDF upload and application submission: passed.
- Application `VER-2026-000001` was created locally.
- Added migration `20261223154944_Milestone41DocumentVersionEvidence` and applied it locally.
- MFA, role-policy and exact document-version unit coverage passed.
- Final continuation build passed after exact-version, state-machine, download authorization and N+1 corrections.

## Remaining work
- Administrator evidence/application browser workflow.
- Two-party cross-tenant document integration test.
- Document replacement, expiry and renewal automation.
- Additional information request response UI.
- Concurrent review decision tests.
- Native integration test database automation and execution-plan baselines.
- Cross-tenant and concurrent invitation/decision integration coverage.
- Production Data Protection and malware/object-storage providers.

## Next recommended action
Owner review of Milestone 7.1, then decide on committing it and on deleting `New folder/`. Obtain an independent architectural review of Milestones 6 to 7.1. Do not start RFQs or later trading milestones until approval is recorded.
