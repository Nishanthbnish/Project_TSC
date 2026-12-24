# Marketplace database

Migration `Milestone7Marketplace` is additive: the `pg_trgm` extension, schema `marketplace` with five tables, and new indexes. `Milestone71InventoryRelease` adds `inventory.quality_reviews`, a lot quality status check, a positive allocation quantity check and deferred triggers (`listings.check_lot_allocation`) that block invalid or excess allocations; it converts the former `Approved` lot status to `PendingReview`. Both are applied to the development `agritrade` database (2026-12-24). Rolling 7.1 back drops the review history.

Apply it with:

```powershell
dotnet ef database update --project src\backend\AgriTrade.Api
```

The database role needs permission to create the `pg_trgm` extension.

## ERD

```mermaid
erDiagram
    USER ||--o{ SAVED_LISTING : saves
    USER ||--o{ SAVED_SUPPLIER : saves
    USER ||--o{ SHORTLIST : owns
    USER ||--o{ SAVED_SEARCH : owns
    SHORTLIST ||--o{ SHORTLIST_ITEM : contains
    SUPPLIER_LISTING ||--o{ SAVED_LISTING : referenced_by
    SUPPLIER_LISTING ||--o{ SHORTLIST_ITEM : referenced_by
    ORGANIZATION ||--o{ SAVED_SUPPLIER : referenced_by
```

All foreign keys cascade on delete. `saved_searches.CriteriaJson` is `jsonb`.

## Index inventory

| Index | Type | Purpose |
| --- | --- | --- |
| `IX_supplier_listings_title_trgm` | GIN trigram | title substring search |
| `IX_master_products_canonical_name_trgm` | GIN trigram | product name search |
| `IX_product_aliases_alias_trgm` | GIN trigram | alias search |
| `IX_organizations_trading_name_trgm` | GIN trigram | supplier name search |
| supplier listings `(Status, PublishedAtUtc, Id)` | B-tree | newest listings and keyset paging |
| saved listings `(UserId, ListingId)` | unique | ownership lookup, no duplicates |
| saved suppliers `(UserId, OrganizationId)` | unique | same |
| shortlists `(UserId, Name)` | unique | same |
| shortlist items `(ShortlistId, ListingId)` | unique | same |
| saved searches `(UserId, Name)` | unique | same |

Execution plans for marketplace queries are in `performance/plans-*.txt`. Milestone 7.1 added no search indexes.
