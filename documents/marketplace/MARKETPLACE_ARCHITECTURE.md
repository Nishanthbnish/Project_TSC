# Marketplace and search architecture (Milestone 7)

Module `AgriTrade.Api/Marketplace` inside the modular monolith. It reads catalog, listing, organization and verification data and owns only the `marketplace` schema (saved items).

- `MarketplaceSearchService`: visibility, listing search, facets, comparison, supplier directory, global search.
- `SavedItemsService`: private per-user saved listings, suppliers, shortlists and searches.

No external search engine, cache or AI service is used.

## Visibility policy

A listing is visible only when all of these hold:

1. Status is `Active`, it has a publication time and it has not expired.
2. Visibility is `Public`, or `Authenticated` and the caller is signed in. `Private` listings never appear.
3. The product variant and master product are active.
4. The supplier is eligible for `PublishSupplierListing` (`TradingEligibilityService`): active organization with an active member, an approved and not superseded verification application with approved blocking evidence, and an approved supplier business role.

Demonstration verification requirements grant eligibility only when the environment is Development **and** `Marketplace:AllowDemonstrationEligibility=true` (default `false`). The only requirement seeded so far is a demonstration one, so a normal developer database shows an empty marketplace unless that flag is set.

Prices: `Public` tiers are visible to everyone, `Authenticated` tiers to signed-in users, `Quotation` tiers to nobody. Price filtering and sorting use only tiers the caller can see.

## Search

- Keyword: case-insensitive substring over listing title, grade, product name, scientific name, active aliases and supplier trading name. A keyword starting `LST-` is an exact reference lookup. LIKE wildcards are escaped.
- Filters: category (including its direct children), product, supplier, origin country and region, grade, listing mode, unit, maximum MOQ, currency, price range, maximum dispatch days.
- Units: `maxMoq` uses the stored unit conversions. Price filters, price sorts and MOQ sort match one unit only. There is no currency conversion.
- Facets: category, origin and listing mode over the whole filtered set, 20 values each.
- Pagination: keyset cursor, at most 50 per page. The cursor is bound to the filters, sort and sign-in state.

## Ranking

Rule based, with no paid placement and no AI:

| Sort | Order |
| --- | --- |
| `relevance` (default with a keyword) | exact reference, title prefix, title contains, other match; then newest |
| `newest` (default without a keyword) | publication time |
| `leadTime` | dispatch days ascending |
| `moq` | minimum order ascending (one unit) |
| `priceAsc` / `priceDesc` | lowest visible tier price of the listing (one unit and currency) |

Ties break on listing id.

## Supplier directory

Lists eligible suppliers with name, reference, country, state, description, website, approved business roles and visible listing count. Contact details, tax identifiers and documents are never projected. Ordering is by id, so it is stable but not alphabetical. Eligibility is a platform status, not a government certification.

## Saved searches and saved items

A saved search stores the search criteria as `jsonb` and is run again against current data; results are not stored. Saved listings, suppliers and shortlist entries store ids only, and visibility is re-checked on every read, so withdrawn items show as unavailable. Limits per user: 100 saved listings, suppliers and searches; 20 shortlists of 100 entries. Limits are checked in the application and are not strict under concurrent requests.

## Performance baseline

**Not measured.** No load test or `EXPLAIN ANALYZE` baseline exists. Trigram indexes were added for name matching, but the keyword predicate is an `OR` across several tables and PostgreSQL may not use them. Price sorting and facets evaluate the whole filtered set. Capture execution plans with representative data before making any performance claim.

## Not included

Attribute/specification filters and market filters (no API creates listing specifications or markets), recommendations, RFQ, quotations, orders, payments and shipments.
