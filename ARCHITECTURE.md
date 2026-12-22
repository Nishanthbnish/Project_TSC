# Architecture Overview

## Architectural style
Begin with a modular monolith: independently owned domain modules inside one deployable backend, separated by application and domain boundaries. Module extraction should require no major redesign.

## Technology decisions
- Frontend: Next.js, React, TypeScript strict mode, Tailwind CSS
- Backend: ASP.NET Core LTS, C#, REST, EF Core
- Database: PostgreSQL
- Identity: Microsoft Entra External ID or standards-compliant provider, pending final selection
- Storage: Blob/object storage with database metadata
- Messaging: database outbox plus broker abstraction
- Observability: OpenTelemetry and Azure Monitor/Application Insights
- Target cloud: Azure, subject to cost and data-location review

## System context

```mermaid
flowchart LR
  Buyer[Buyer / Procurement] --> Web[Next.js Web Application]
  Supplier[Supplier / Exporter] --> Web
  Admin[Verification / Operations] --> Web
  Web --> API[ASP.NET Core Modular Monolith]
  API --> PG[(PostgreSQL)]
  API --> Obj[(Object Storage)]
  API --> IdP[Identity Provider]
  API --> Queue[Message Broker / Outbox]
  API --> Ext[Approved External Integrations]
```

## Backend module structure
- Identity and access
- Organizations and membership
- Verification and documents
- Catalog and listings
- Inventory and lot management
- Marketplace and RFQ
- Trading and quotations
- Compliance
- Quality and traceability
- Logistics
- Finance and billing
- Notifications
- Integrations
- Administration and audit

## Layering
Each module should use:
- Domain entities and state transitions
- Application use cases and validation
- API contracts and handlers
- Infrastructure adapters
- Persistence projections and migrations

Cross-module calls use application interfaces or domain events, not direct table access.

## Multi-tenancy
Every protected transaction carries authenticated subject, organization membership and resource ownership context. Tenant data is filtered by organization scope. Cross-organization visibility requires a participant or explicit sharing record.

## Reliability
- Optimistic concurrency for state and inventory
- ACID transactions for domain writes
- Transactional outbox for integration events
- Idempotency records for retries and webhooks
- Timeouts, bounded retries and circuit breakers for external dependencies

## Deployment baseline
Containerized frontend/backend, PostgreSQL, object storage and managed secrets. Docker Compose is sufficient for local development.

## Unresolved decisions
- External identity provider final selection
- Hosting region and data residency
- Exact .NET LTS and frontend package versions
- Document malware scanning implementation
- Regulatory content ingestion ownership
