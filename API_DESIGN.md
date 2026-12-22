# API Design

## Style
Versioned REST APIs organized around business resources. JSON is the primary representation.

## Conventions
- API prefix: `/api/v1`
- Authentication: Bearer OAuth 2.0 access token
- Organization context: trusted token/membership plus explicit organization route or header only after authorization validation
- Correlation ID: `X-Correlation-ID`; generated if absent
- Idempotency: `Idempotency-Key` for create/payment/shipment-sensitive operations
- Cancellation: ASP.NET Core cancellation tokens propagate to database and external calls

## Error contract
Use RFC 9457 Problem Details:
- `400` validation
- `401` unauthenticated
- `403` resource or permission denied
- `404` absent or not authorized
- `409` state or concurrency conflict
- `422` domain rule failure
- `429` throttled
- `503` dependency unavailable

## Pagination
- Offset pagination may be used only for small administrative datasets
- Keyset pagination is mandatory for large RFQ, order, shipment and audit datasets
- Maximum page size is defined centrally
- Sorting is explicit and deterministic

## Initial resource groups
- `/organizations`, `/organizations/{id}/members`
- `/verification-requests`, `/documents`
- `/products`, `/supplier-listings`, `/inventory-lots`
- `/rfqs`, `/quotations`, `/orders`
- `/compliance/evaluations`
- `/shipments`, `/payments`
- `/notifications`, `/audit-events`

## State transitions
APIs expose named transition operations where appropriate rather than allowing generic status updates. Every transition validates current state and records actor, reason and timestamp.

## OpenAPI
OpenAPI documents all request/response schemas, security requirements and deprecation metadata. Breaking changes require a new API version.

## Webhooks
- Signed and timestamped
- Replay protected
- Idempotent inbox processing
- Separate event type and delivery ID
- Secrets retained outside source control

## Performance
P95 targets are defined in `PERFORMANCE_REQUIREMENTS.md`. API paths must support projections and bounded queries.
