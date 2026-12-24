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
- Filters: category (including its direct children), product, supplier, origin country and region, grade, listing mode, unit, maximum MOQ, currency, price range, maximum dispatch days, typed specifications, processing method, target market, order quantity, publication and update dates.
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

## Stock and allocation (Milestone 7.1)

An allocation earmarks lot stock for one listing; it is not an order reservation and does not change lot balances. Active allocations of a lot never exceed its available quantity, so the same stock cannot back two listings. Damage, quarantine or stock decreases trim the newest allocations, reservations cannot take allocated stock, and a lot leaving `Released` loses its allocations. Expired lots are excluded at query time. An `InStock` listing is visible only while sellable stock covers its minimum order quantity. `InventoryQualityReview` is the extension point for Milestone 12.

## Performance

Measured results are in `performance/benchmark-10000.md` and `benchmark-100000.md`: synthetic data in a throwaway database, one local machine, sequential requests. Rerun with:

```powershell
$env:AGRITRADE_BENCH = "10000,100000"
$env:AGRITRADE_BENCH_OUT = "$PWD\documents\marketplace\performance"
dotnet test tests\AgriTrade.Tests -c Release --filter SearchBaseline
```

The first 100,000 run missed targets for product reference (321 ms), name and alias search (about 1.2 s) and facets (2.7 s). Three changes fixed most of it: eligible supplier ids are loaded before the search so PostgreSQL can estimate them; product and supplier name matches are resolved to ids first; facets use one grouped query. Browse with facets remains above target at 811 ms P95 because the stock check runs for every in-stock listing. Eligibility is therefore read just before the listing query rather than inside it; a suspension applies from the next query.

## Not included

Recommendations, RFQ, quotations, orders, payments and shipments.
