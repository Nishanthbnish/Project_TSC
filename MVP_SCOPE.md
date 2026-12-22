# MVP Scope

## Objective
Establish a secure, persistent foundation and deliver the first verified marketplace-to-order journey before expanding logistics, finance and AI.

## MVP milestone boundaries

### Included
- Identity provider integration or standards-compliant local development adapter
- Organization, membership and role/permission management
- Organization onboarding and business document submission
- Manual verification workflow with evidence and review history
- Product categories, catalog products and supplier listings
- Basic inventory lots and reservation safeguards
- Tenant-scoped marketplace search
- RFQ, quotation, negotiation and order foundations
- Compliance checklist evaluation using published rules
- Document metadata, versions and expiring access links
- Audit events and notifications
- OpenAPI, health checks and observability

### Deferred
- Micropayment custody or lending
- Automatic government verification and sanctions adjudication
- Advanced warehouse operations
- Carrier and banking integrations
- AI-assisted regulatory decisions
- Demand forecasts and advanced BI
- Mobile applications

## Release acceptance criteria
1. A buyer and supplier can complete onboarding and verification in separate organizations.
2. Supplier can publish an authorized listing linked to a catalog product.
3. Buyer can publish, invite suppliers and receive quotation versions.
4. Unauthorized cross-tenant access fails in API and document tests.
5. Accepted quotation creates an order without overwriting prior commercial versions.
6. Compliance evaluation records exact rule versions and cannot mark export-ready while mandatory checks fail.
7. Database constraints prevent negative inventory and double allocation.
8. Automated tests cover migrations, state transitions and key authorization paths.

## Approval gates
- Owner approval of scope and architecture before implementation
- Security review before document and authentication implementation
- Database review before migrations
- Pilot feature approval before integration expansion
