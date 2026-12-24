# Enterprise Master Catalog Architecture

## Scope
Milestone 5 implements the global master product catalog and category management. It is separate from organization-specific listings, inventory and trading offers.

## Module
- `Catalog/Domain`: categories, products, variants, aliases, attributes, units, classifications, packaging and media entities.
- `Catalog/Application`: category, product, variant, attribute and lifecycle use cases.
- `Catalog/Contracts`: API request/response DTOs.
- `Catalog/Policies`: platform MFA and catalog-administration permissions.
- `Controllers/CatalogController`: thin HTTP adapter and resource authorization.

## Lifecycle
Permitted transitions are implemented in `CatalogService`:
- Draft -> UnderReview
- UnderReview -> Rejected or Active
- Draft/Rejected/Inactive -> Active
- Active -> Inactive
- Inactive/Rejected -> Archived

Status history and audit events are persisted with the product change.

## Authorization
Public catalog reads expose only active search results and active media. Catalog administration requires the current session MFA claims and `PlatformSuperAdministrator` or `CatalogAdministrator` role. Classification review additionally recognizes `ComplianceAdministrator` through the centralized policy.

## Deferred
No supplier listing, stock, quotation, order or bulk-import execution is included.
