# Milestone 6 API Routes

## Listings
- `POST /api/v1/listings?organizationId={id}`
- `GET /api/v1/listings?organizationId={id}&status=&pageSize=&cursor=`
- `GET /api/v1/listings/{listingId}?organizationId={id}`
- `POST /api/v1/listings/{listingId}/prices?organizationId={id}`
- `POST /api/v1/listings/{listingId}/publish?organizationId={id}`

## Warehouses
- `POST /api/v1/inventory/warehouses?organizationId={id}`
- `GET /api/v1/inventory/warehouses?organizationId={id}`

## Inventory
- `POST /api/v1/inventory/lots?organizationId={id}`
- `GET /api/v1/inventory/lots?organizationId={id}&warehouseId=&productVariantId=&pageSize=`
- `POST /api/v1/inventory/lots/{lotId}/movements/{movementType}?organizationId={id}`
- `POST /api/v1/inventory/lots/{lotId}/reservations?organizationId={id}`
- `POST /api/v1/inventory/reservations/{reservationId}/release?organizationId={id}`

All mutations require authenticated organization context, antiforgery and listing/inventory authorization. Public warehouse addresses are not returned by these supplier APIs.
