# Database Index Strategy

## Principles
Indexes are derived from approved query patterns, tenant scope and sort requirements. Every high-impact index is validated with EXPLAIN (ANALYZE, BUFFERS) in a representative test environment.

## Common patterns
- Organization or tenant + status + created_at DESC
- Organization or tenant + identifier/reference
- Organization + document expiry date
- Product category + active status
- Product + supplier organization
- RFQ organization + status + closing date
- Order organization + order date or status
- Shipment event shipment + event timestamp
- Payment order + reconciliation status
- Compliance evaluation entity + evaluated timestamp

## Identifier indexes
- Unique technical UUID primary keys
- Unique human-readable references where scoped as the public business reference
- Unique organization business identifiers within the appropriate jurisdiction and scope
- Composite organization and purchase-order number or supplier sales-order number
- Unique container number only if explicitly confirmed by domain scope

## Text search
- Exact and prefix text: B-tree
- Product and organization name search: pg_trgm only if benchmarked
- Multi-language full text: GIN full-text indexes if PostgreSQL-native search proves sufficient
- Leading wildcard exact-search alternatives must be avoided for large tables

## Pagination
Use cursor-based keyset pagination for large lists, with a stable unique tie-breaker. Page size must be bounded.

## Index catalog requirements
Maintain, for each index:
- Name and table
- Column order
- Partial or expression details
- Query pattern
- Expected selectivity
- Expected benefit
- Estimated write overhead
- Creation/retention rationale
- Validation date and benchmark evidence

## Deferred indexes
Partitioning, BRIN, read replicas and distributed search will be deferred until measured workload demonstrates need.

## Monitoring
Track index use, duplicate indexes, slow statements, long transactions, lock waits and deadlocks.

## Milestone 4 implemented indexes

- `verification_requirements.Code`: unique exact requirement code lookup.
- `(VerificationRequirementId, VersionNumber)`: unique requirement version lookup.
- `(OrganizationId, Status, CreatedAtUtc, Id)`: organization verification queue and cursor pagination.
- `(AssignedReviewerUserId, Status, SubmittedAtUtc)`: administrator assignment queues.
- Unique `(ApplicationId, RequirementVersionId)`: prevent duplicate requirement attachments.
- `(ApplicationId, Status)`: evidence review by application/status.
- `(ApplicationId, OccurredAtUtc, Id)`: verification state history keyset pagination.
- `(OrganizationId, Category, ExpiryDate)`: organization document expiry and category lookup.
- `(OrganizationId, UploadedAtUtc, Id)`: organization document history.
- `(DocumentId, VersionNumber)`: unique document version lookup.
- `(DocumentId, ScannedAtUtc)`: document scan history.
- `(OrganizationId, Capability, EvaluatedAtUtc)`: scoped eligibility history.
