# Project Status

## Current phase
Milestone 7 — Intelligent B2B Marketplace and Enterprise Search; implemented with the limitations below, awaiting owner and independent architectural review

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

### Known issues and dependencies
- `Milestone7Marketplace` is not applied to the development database. It needs permission to create `pg_trgm`.
- In-stock listings cannot be published (no lot quality approval or allocation API).
- Without `Marketplace:AllowDemonstrationEligibility=true` in Development, existing data shows an empty marketplace.
- Performance has not been measured. Attribute and market filters are deferred.
- Inventory and listing read authorization has not been re-reviewed.
- Staged `New folder/frontend/` files look like an accidental copy; left untouched.
- Milestone 5 to 7 changes are not committed.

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
Owner and independent architectural review of Milestones 6 and 7. Do not start RFQs or later trading milestones until approval is recorded.
