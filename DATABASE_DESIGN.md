# Database Design

## Database
PostgreSQL is the transactional source of truth. Monetary values use NUMERIC; quantities use NUMERIC; timestamps use TIMESTAMPTZ; calendar dates use DATE.

## Identifier strategy
- UUIDv7 or equivalent for technical identifiers once implementation dependencies are verified
- Human-readable references (ORG, PRD, RFQ, QTN, ORD, SHP, BTH, CMP, PAY) generated in a tenant-safe transaction
- Technical IDs are used for authorization; human references are not authorization credentials

## Schema ownership

| Schema | Core ownership |
|---|---|
| identity | users, sessions/identities, external claims |
| organizations | organizations, members, roles, facilities, addresses |
| verification | verification records and business documents |
| catalog | categories, products, attributes, listings |
| inventory | lots, movements, reservations, genealogy |
| marketplace | RFQs, RFQ lines and invitations |
| trading | quotations, revisions, negotiation, orders |
| compliance | rules, versions, evaluations and results |
| documents | document metadata, versions, access audit |
| quality | laboratory reports, tests, inspections, incidents |
| logistics | shipments, items and events |
| finance | payments, allocations and reconciliation |
| billing | plans, subscriptions and invoices |
| notifications | preferences and delivery history |
| audit | append-oriented audit events |
| integrations | outbox, inbox, idempotency and external mappings |

## Principal relationships
- Organization 1—many Members and Facilities
- Organization many—many Roles through OrganizationRole
- Product 1—many SupplierListing
- RFQ 1—many RFQLines and Quotations
- Quotation 1—many QuotationVersions and Lines
- TradeOrder belongs to buyer and seller; OrderLine belongs to order and product
- Batch/Lot has many genealogy relationships
- Shipment 1—many ShipmentItems and ShipmentEvents
- ComplianceEvaluation 1—many ComplianceCheckResults
- Document 1—many DocumentVersions

## Integrity rules
- Foreign keys enforce entity relationships.
- Quantity and amount fields use check constraints or domain validation to reject negative values.
- Unique active listing and active subscription constraints are selected after workload review.
- State history records old/new status, actor, timestamp and reason.
- Optimistic concurrency uses row versions.
- Inventory reservation and movement operations use serializable or conditional atomic updates.
- Soft deletion is limited to records requiring retention.

## Event and reliability records
- OutboxMessages are committed with their originating domain transaction.
- InboxMessages enforce duplicate event handling.
- IdempotencyRecords use key scope and hashed request representation.

## Migration policy
- Versioned EF Core migrations
- Expand-and-contract for backward-compatible changes
- Review destructive migrations separately
- Migration rollback and data-backfill plans required

## Required diagrams
A Mermaid ERD will be created in a later documentation milestone once the domain model is validated; a PostgreSQL implementation design shall use the schema ownership above.
