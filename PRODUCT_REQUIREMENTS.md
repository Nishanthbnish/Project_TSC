# AgriTrade Nexus — Product Requirements

## Status
Phase 0 discovery baseline; approved only after stakeholder review.

## Purpose
AgriTrade Nexus is an enterprise B2B agricultural trade, supply chain, compliance and marketplace platform for Indian organizations, initially covering Karnataka and neighboring regions, with architecture prepared for international expansion.

## Scope

### Initial MVP
- Organization registration and multi-role membership
- Business information capture and verification workflows
- Document upload, review and expiry tracking
- Master product catalog and supplier listings
- Inventory visibility and basic lot management
- Marketplace search and supplier discovery
- RFQs, supplier quotations and revision history
- Negotiation and supplier selection
- Trade order, commercial lines and order state history
- Compliance checklists and published-rule evaluation
- Commercial, quality and shipment document metadata
- In-app notifications and audit trails

### Excluded from the first release
- Licensed escrow, lending or custody of funds
- Autonomous regulatory or certification decisions
- Government-system verification until authorized APIs are confirmed
- Microservices, distributed databases and Kubernetes
- Public transaction prices unless explicitly shared

## Personas

- Buyer or procurement officer
- Supplier or exporter
- Farmer Producer Organisation administrator
- Quality and compliance officer
- Verification administrator
- Trade operations administrator
- Finance/reconciliation administrator
- Platform super administrator
- Read-only auditor

## Core work flows
1. Organization registers and selects business roles.
2. Organization submits evidence; administrator reviews verification.
3. Supplier creates product listings and inventory lots.
4. Buyer publishes an RFQ with specifications and delivery requirements.
5. Eligible suppliers submit/version quotations.
6. Parties negotiate and select a supplier.
7. Accepted quotation converts to an order.
8. Compliance and quality evidence are evaluated.
9. Shipment and document milestones are tracked.
10. Payments are recorded and reconciled; disputes use an explicit workflow.

## Functional acceptance principles
- Every write is validated and authorized.
- Cross-organization records require explicit participation or sharing.
- Status transitions use domain rules and preserve history.
- Commercial quotations are immutable after acceptance; revisions are new versions.
- Mandatory compliance failures prevent internal export-ready status.
- Human review is required for consequential exceptions.
- File metadata is separate from binary object storage.

## Non-functional requirements
- Modular monolith, PostgreSQL, REST APIs, Next.js frontend.
- Security, accessibility, observability and auditability from the start.
- WCAG 2.2 AA target.
- Performance targets in `PERFORMANCE_REQUIREMENTS.md`.
- At least one test environment using real PostgreSQL.

## Open decisions
See `RISK_REGISTER.md` and `ARCHITECTURE_DECISIONS.md`.
