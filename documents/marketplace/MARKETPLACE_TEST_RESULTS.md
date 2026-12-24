# Milestone 7.1 testing report (2026-12-24)

| Check | Result |
| --- | --- |
| Backend tests (native PostgreSQL) | 51 passed, 0 failed, 2 skipped |
| Skipped: `CompetingReservationsAreSerializedByPostgreSql` | Obsolete placeholder; passed when temporarily enabled |
| Skipped: `SearchBaseline` | Opt-in; run separately at 10,000 and 100,000, passed |
| Frontend lint and production build | Passed |
| Playwright, seeded throwaway database | 17 passed |
| Demo seed, remove, and Production startup guard | Verified from the command line |

Browser coverage: desktop 1440, tablet 820 and phone 390 px in light and dark themes (horizontal overflow and screenshots), filters, comparison, shortlists, saved searches and suppliers, Load more, keyboard order for the first filter fields, accessible names of filter controls, loading, empty and error states.

Not covered: screen readers, contrast audit, concurrent load, and browser tests for quality release and allocation (no UI).

The seeded flow uses `seed-demo` data with `E2E_EMAIL=demo.buyer@example.test` and your password in `E2E_PASSWORD`.

# Milestone 7 testing and completion report (historical)

## Results

| Check | Result |
| --- | --- |
| Backend build | Passed, 0 warnings |
| Backend tests | 38 passed, 0 failed, 1 skipped (the older Milestone 6 opt-in reservation test) |
| Frontend lint and production build | Passed |
| Playwright against a seeded throwaway database | 6 passed. Run before two later display-only edits (facet labels, showing every price tier) |
| Playwright, final run without API or account | 5 passed, 1 skipped (seeded flow) |

`MarketplaceIntegrationTests` creates a throwaway `agritrade_it_<guid>` PostgreSQL database, applies all migrations from scratch and drops it afterwards.

The seeded Playwright flow needs a running API with at least two published listings, a supplier named "Eligible Spices", and `E2E_EMAIL` / `E2E_PASSWORD`. No committed seeding script exists; it was seeded once with a temporary test that reused the integration fixture.

Screenshots: `documents/designs/implementation/marketplace-*.png`.

Not tested: dark theme, mobile layouts, screen readers, load, execution plans, the frontend "Load more" buttons, and the new business-role and variant-status endpoints over HTTP.

## Requirement status

| Requirement | Status |
| --- | --- |
| Listing search, filters, sorting, keyset paging | Implemented and tested (API) |
| Visibility and price visibility rules | Implemented and tested |
| Facets | Implemented and tested |
| Comparison | Implemented and tested |
| Supplier directory and profile | Implemented and tested |
| Global search | Implemented and tested |
| Saved listings, shortlists, saved searches | Implemented and tested |
| Saved suppliers | Implemented and tested in the seeded browser flow only |
| Marketplace frontend | Implemented and tested (desktop, light theme) |
| Ranking | Partial: rule based only |
| In-stock listing publication | Blocked: no API approves lot quality or creates listing lot allocations |
| Attribute, specification and market filters | Deferred |
| Performance baseline | Deferred: not measured |
| AI recommendations, RFQ and trade features | Out of scope |

## Known limitations

- Price and MOQ sorting compare one unit only; no currency conversion.
- The supplier directory is ordered by id, not by name.
- Saved item limits are not strict under concurrent requests.
- The public header shows Login and Register even when signed in (existing behaviour).
- Trading eligibility depends on verification data; only a demonstration requirement is seeded (see the architecture document).
