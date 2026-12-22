# Architecture Decision Records

## ADR-001: Modular monolith
- **Status:** Proposed, acceptable for Phase 0
- **Decision:** Implement one deployable backend with module boundaries; avoid microservices.
- **Rationale:** Lower operational cost and faster initial delivery while preserving extraction boundaries.
- **Consequences:** Shared process and database require discipline around module ownership and transactions.

## ADR-002: PostgreSQL
- **Status:** Proposed
- **Decision:** Use PostgreSQL for transactional data and native search evaluation.
- **Rationale:** Relational integrity, JSONB, full-text/trigram capabilities and ecosystem fit.
- **Consequences:** Search and scaling require measured evaluation before introducing distributed search.

## ADR-003: REST APIs
- **Status:** Proposed
- **Decision:** Versioned REST APIs with OpenAPI and standardized Problem Details.
- **Rationale:** Broad integration compatibility and simple operations.
- **Consequences:** Requires explicit versioning and contract testing.

## ADR-004: Transactional outbox
- **Status:** Proposed
- **Decision:** Commit integration events atomically with domain transactions and process through an inbox/outbox pattern.
- **Rationale:** At-least-once reliability with duplicate protection.
- **Consequences:** Consumers must be idempotent; replay and dead-letter operations are required.

## ADR-005: OIDC external identity
- **Status:** Open
- **Recommendation:** Microsoft Entra External ID if Azure costs and country/user requirements are acceptable; otherwise a standards-compliant provider.
- **Decision needed before:** Phase 1 authentication implementation

## ADR-006: Document storage
- **Status:** Open
- **Recommendation:** Azure Blob-compatible private object storage with database metadata and quarantined upload workflow.
- **Decision needed before:** Phase 2 document implementation

## ADR-007: Regulatory content
- **Status:** Open
- **Recommendation:** Start with reviewed, manually maintained rule packs and official source references; no unsupported official API assumptions.
- **Decision needed before:** Compliance rule implementation

## ADR-008: Deployment platform
- **Status:** Open
- **Recommendation:** Azure App Service or Container Apps, selected after cost and scaling estimates.
- **Decision needed before:** Environment deployment
