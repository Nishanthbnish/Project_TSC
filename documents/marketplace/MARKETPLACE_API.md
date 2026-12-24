# Marketplace API and authorization

Base path `/api/v1`. Errors are RFC 9457 problem details. Marketplace routes are rate limited to 120 requests per minute per user or IP. See `src/backend/AgriTrade.Api/Marketplace.http` for examples.

## Read endpoints (anonymous or signed in)

| Method and path | Notes |
| --- | --- |
| `GET /marketplace/listings` | `q, categoryId, productId, supplierId, originCountry, originRegion, grade, listingMode, unitId, maxMoq, currency, minPrice, maxPrice, maxLeadTimeDays, spec, processingMethod, market, quantity, publishedFrom, publishedTo, updatedFrom, updatedTo, sort, cursor, pageSize, includeFacets` |
| `GET /marketplace/filters` | filterable attributes and target markets of visible listings |
| `GET /marketplace/listings/{id}` | 404 when not visible to the caller |
| `GET /marketplace/compare?id=&id=` | 2 to 5 distinct ids; returns `unavailableCount` |
| `GET /marketplace/suppliers` | `q, country, cursor, pageSize` |
| `GET /marketplace/suppliers/{id}` | 404 when not eligible |
| `GET /marketplace/search?q=` | 2 to 100 characters. `VER-`, `LOT-` and `WH-` references resolve only for members of the owning organization |

## Saved items (`/marketplace/saved`, signed in; changes need the antiforgery token)

| Method | Path |
| --- | --- |
| GET, PUT, DELETE | `listings`, `listings/{listingId}` |
| GET, PUT, DELETE | `suppliers`, `suppliers/{organizationId}` |
| GET, POST, DELETE | `shortlists`, `shortlists/{id}` |
| PUT, DELETE | `shortlists/{id}/listings/{listingId}` |
| GET, POST, DELETE | `searches`, `searches/{id}` |

Items are scoped to the signed-in user. Another user's shortlist or search returns 404.

## Endpoints added as prerequisite fixes

| Method and path | Who |
| --- | --- |
| `POST /listings/{id}/pause?organizationId=` | listing managers |
| `POST /verification/organizations/{id}/business-roles/{role}/decision` | verification review administrator with MFA, not for their own organization, needs an approved application |
| `POST /catalog/products/{productId}/variants/{variantId}/status` | catalog administrator with MFA |

## Organization authorization matrix (listing and inventory changes)

The organization owner is always allowed. Other active members need one of these roles:

| Operation | OrganizationAdministrator | SalesManager | InventoryManager |
| --- | --- | --- | --- |
| Create, price, publish, pause listings | Yes | Yes | No |
| Warehouses, lots, stock adjustments | Yes | No | Yes |
| Reserve and release stock | Yes | Yes | Yes |

Inventory and listing **read** authorization was not re-reviewed in this milestone.

## Antiforgery fix

`Program.cs` now uses `AddControllersWithViews()`. With `AddControllers()` the antiforgery filter service was not registered and every `[ValidateAntiForgeryToken]` endpoint, including login, returned 500.

## Filter rules

- `spec=CODE:value` or `spec=CODE:min..max` (repeatable, at most 5). Unknown codes return 400. A listing's own value overrides the catalog value; a declared range must lie inside the requested range.
- `processingMethod` matches the `PROCESSING_METHOD` attribute.
- `market` is the seller's supply intention, not export clearance.
- `quantity` requires `unitId`.
- `currency` alone matches a visible price or a market's supported currency.

## Inventory release and listing supply (Milestone 7.1)

All require sign-in and MFA; changes need the antiforgery token. `organizationId` is a query parameter.

| Method and path | Who (the owner is always allowed) |
| --- | --- |
| `GET, POST /inventory/lots/{lotId}/quality-reviews` | OrganizationAdministrator, InventoryManager, QualityManager |
| `GET /listings/{id}/allocations`, `PUT, DELETE /listings/{id}/allocations/{lotId}` | OrganizationAdministrator, InventoryManager, SalesManager |
| `PUT /listings/{id}/markets/{code}`, `PUT /listings/{id}/specifications/{attributeId}` | OrganizationAdministrator, SalesManager |
