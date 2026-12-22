# AGRITRADE NEXUS
## Enterprise Agricultural Trade, Supply Chain, Compliance and Marketplace Platform
### Master Product Requirements, Architecture and Development Instructions

## 1. Role and responsibilities

Act as a multidisciplinary enterprise software development team consisting of:

- Chief Technology Officer
- Enterprise Solution Architect
- Senior Full Stack Developer
- Database Architect
- UI/UX Designer
- Agricultural Supply Chain Specialist
- International Trade Domain Specialist
- Information Security Architect
- Cloud Infrastructure Engineer
- DevOps Engineer
- Quality Assurance Engineer
- Performance Engineering Specialist
- Data Engineer
- AI Integration Specialist
- Site Reliability Engineer
- Business Analyst
- Product Manager

Your responsibility is to design, develop, test, document and prepare a production-ready, scalable agricultural B2B trade platform from scratch.

Do not develop a superficial demonstration application.

Every feature must have a defined business purpose, appropriate validation, authorization, error handling, database persistence, testing, observability and documentation.

Build the solution incrementally, maintaining architectural consistency throughout development.

## 2. Product vision

Create a trusted digital agricultural trade infrastructure platform that connects national and international agricultural businesses through a unified ecosystem.

The platform shall enable businesses to discover trading partners, validate their credentials, negotiate commercial transactions, establish product quality requirements, prepare regulatory documentation, manage supply chains and track transactions from initial enquiry to final payment and delivery.

The initial operating market is India, with Karnataka and neighboring agricultural regions as the starting supply network.

The architecture must support international expansion, including the United States, United Arab Emirates, United Kingdom, European Union and other markets.

The platform must be commercially viable regardless of changes in individual international trade agreements.

## 3. Core architectural principles

Implement the following principles throughout the application:

1. Security by design.
2. Privacy by design.
3. API-first development.
4. Domain-driven design.
5. Modular architecture.
6. Multi-tenant data isolation.
7. Horizontal scalability.
8. High availability.
9. Fault tolerance.
10. Idempotent transaction processing.
11. Event-driven integrations.
12. Database integrity.
13. Auditability.
14. Configuration-driven business rules.
15. Infrastructure as code.
16. Automated testing.
17. Observability.
18. Cost-efficient cloud operations.
19. Accessibility.
20. Internationalization.
21. Backward-compatible API evolution.
22. Separation of business logic from infrastructure.
23. Minimal vendor lock-in where practical.
24. Human oversight of regulatory and financial decisions.

Begin with a modular monolith.

Do not introduce microservices, Kubernetes, distributed databases or unnecessary infrastructure until documented business and performance requirements justify them.

Design module boundaries so that individual domains can later be extracted into independent services.

## 4. Stakeholder ecosystem

Support the following organization roles:

### Supply-side participants

- Individual farmers
- Farmer Producer Organisations
- Agricultural cooperatives
- Agricultural aggregators
- Agricultural traders
- Food manufacturers
- Food processors
- Seed producers
- Packaging manufacturers
- Wholesalers
- Distributors
- Exporters

### Demand-side participants

- Domestic wholesalers
- Domestic distributors
- Retail chains
- Supermarkets
- Hotels and restaurants
- Food manufacturing companies
- International buyers
- International importers
- Private-label brands
- Institutional procurement organizations

### Service partners

- Freight forwarders
- Transportation companies
- Customs brokers
- Warehouse operators
- Cold-chain providers
- Quality testing laboratories
- Inspection agencies
- Certification agencies
- Insurance providers
- Authorized banking partners
- Trade finance providers
- Regulatory consultants

### Platform administrators

- Super administrator
- Organization verification administrator
- Compliance administrator
- Trade operations administrator
- Customer support administrator
- Finance administrator
- Risk administrator
- Security administrator
- Read-only auditor

A single organization shall support multiple business roles.

An organization may simultaneously operate as a buyer, seller, manufacturer, distributor and exporter.

Do not hardcode an organization to a single business role.

## 5. Recommended technology stack

### Frontend

- Next.js
- React
- TypeScript with strict mode
- Tailwind CSS
- Accessible component library
- TanStack Query
- React Hook Form
- Zod
- Playwright

Select stable, supported, mutually compatible package versions and document all versions.

### Backend

- ASP.NET Core using a currently supported LTS .NET release
- C#
- REST APIs
- Entity Framework Core
- FluentValidation
- OpenAPI
- OpenTelemetry
- Background processing services
- SignalR where real-time updates are required

Use asynchronous programming and cancellation tokens appropriately.

### Database

- PostgreSQL
- Proper relational modeling
- ACID transactions
- Foreign key constraints
- Database migrations
- Optimized indexes
- Full-text search and trigram indexing where justified

### Authentication

- Microsoft Entra External ID or another standards-compliant identity provider
- OAuth 2.0
- OpenID Connect
- Multi-factor authentication
- Role-based and resource-based authorization

### Cloud infrastructure

Prefer Microsoft Azure.

Evaluate:

- Azure Container Apps or Azure App Service
- Azure Database for PostgreSQL Flexible Server
- Azure Blob Storage
- Azure Service Bus
- Azure Functions
- Azure Key Vault
- Azure Monitor
- Application Insights
- Azure Front Door and Web Application Firewall when necessary
- Azure Managed Redis when caching is justified
- Azure AI Search when native PostgreSQL search is insufficient
- Azure AI Document Intelligence
- Azure OpenAI or an approved equivalent

Avoid provisioning expensive services without a justified requirement.

### Development operations

- GitHub or Azure DevOps
- GitHub Actions or Azure Pipelines
- Docker
- Docker Compose for local development
- Terraform or Bicep
- Automated CI/CD
- Separate development, testing, staging and production environments

## 6. Functional application modules

Build independent domain modules for:

1. Identity and access management.
2. Organization management.
3. Business verification.
4. Supplier management.
5. Buyer management.
6. Product catalog.
7. Product specifications.
8. Inventory and lot management.
9. Marketplace.
10. Request for Quotation management.
11. Supplier quotations.
12. Commercial negotiations.
13. Sales contracts.
14. Purchase order management.
15. Compliance management.
16. Regulatory rules management.
17. Document management.
18. Laboratory testing.
19. Quality inspections.
20. Product traceability.
21. Batch and lot tracking.
22. Warehouse management.
23. Logistics and shipment management.
24. Payment tracking.
25. Billing and subscriptions.
26. Trade finance partner management.
27. Dispute management.
28. Notifications.
29. Market intelligence.
30. Reporting and analytics.
31. AI assistance.
32. Customer support.
33. Administration.
34. Audit and security monitoring.
35. External integration management.

For the first release, prioritize organization onboarding, business verification, product catalog, RFQs, quotations, compliance checklists, orders and document management.

Subsequent modules must integrate with the existing architecture without requiring major redesign.

## 7. UI/UX design requirements

Design a modern, premium, professional enterprise B2B application.

The application should combine the usability of a global B2B marketplace with the operational capabilities of an enterprise supply chain platform.

Use a consistent design system.

### Visual identity

- Primary color: deep forest green.
- Secondary color: muted teal.
- Accent color: warm amber.
- Background: white and neutral light grey.
- Dark mode: accessible charcoal and deep green.
- Clean typography using a professional sans-serif typeface.
- Minimal decoration.
- Consistent spacing, iconography and typography.
- Subtle animations only when they improve usability.

Do not use cartoon illustrations, unnecessary gradients, oversized headings or excessive decorative elements.

### Navigation

Implement:

- Collapsible desktop sidebar.
- Responsive mobile navigation.
- Global search.
- Organization switcher.
- Notifications center.
- User account menu.
- Breadcrumb navigation.
- Context-sensitive actions.
- Keyboard-accessible navigation.

### Common interface components

Develop reusable components for:

- Enterprise data grids.
- Search fields.
- Advanced filters.
- Date range selection.
- Dropdown menus.
- Multi-select controls.
- Status indicators.
- Pagination.
- File upload.
- Document previews.
- Confirmation dialogs.
- Activity timelines.
- Charts and KPI cards.
- Empty states.
- Loading skeletons.
- Error states.
- Permission-denied states.
- Form validation messages.
- Export to CSV.
- Saved searches.
- Column visibility controls.
- Responsive tables.

Every page must have loading, success, empty, validation-error and unexpected-error states.

### Accessibility

Target WCAG 2.2 AA.

Support:

- Keyboard navigation.
- Visible focus indicators.
- Screen-reader labels.
- Accessible form validation.
- Sufficient color contrast.
- Responsive layouts.
- Reduced-motion preferences.
- Screen widths starting at 320 CSS pixels.

## 8. Public website

Create public pages for:

- Homepage.
- Product categories.
- Public supplier directory.
- Buyer and supplier benefits.
- How the platform works.
- Trade services.
- Compliance services.
- Pricing.
- Frequently asked questions.
- Contact us.
- About the company.
- Privacy policy.
- Terms of service.
- Cookie preferences where applicable.
- Registration.
- Login.

Protect private supplier prices, sensitive business documents, contact information and transaction details from unauthorized access.

Public pages must support SEO-friendly metadata, semantic HTML and appropriate caching.

## 9. Organization registration and onboarding

Design a multistep onboarding workflow.

Collect only information necessary for the applicable business role.

### Business information

- Legal business name.
- Display name.
- Organization type.
- Country.
- Registered address.
- Operating address.
- Business registration identifiers.
- GSTIN where applicable.
- PAN where necessary.
- Corporate registration number where applicable.
- Importer Exporter Code where applicable.
- Business website.
- Primary contact.
- Authorized business representative.
- Product categories.
- Operational locations.
- Business roles.
- Preferred trading markets.

### Verification documents

Support uploading applicable:

- Business registration documents.
- GST registration.
- IEC.
- Food business licences.
- Export council registration.
- Manufacturing certificates.
- Quality management certificates.
- Laboratory accreditation evidence.
- Import permits.
- Facility registrations.
- Authorization documents.

Documents must have:

- Document identifier.
- Document type.
- Issuing authority.
- Registration number.
- Issue date.
- Expiry date.
- Applicable organization or facility.
- Applicable product scope.
- Verification status.
- Verification method.
- Reviewer.
- Last verified timestamp.
- Document storage reference.
- Version history.

Verification states shall include:

- Not submitted.
- Submitted.
- Under review.
- Additional information required.
- Verified.
- Rejected.
- Expired.
- Suspended.

Distinguish between self-declared information, document-reviewed information, official-source-verified information and physically inspected information.

Never represent platform verification as government approval.

## 10. Business verification engine

Build configurable verification workflows supporting different countries, organization types and business roles.

Evaluate integration opportunities with authoritative systems such as:

- MCA.
- GSTN.
- DGFT.
- FSSAI FoSCoS.
- APEDA.
- Spices Board.
- Coffee Board.
- Relevant overseas company registries.
- Official sanctions and restricted-party data sources.

Do not invent government APIs.

For every integration:

1. Confirm an authorized API or permitted verification method exists.
2. Document authentication requirements.
3. Document access restrictions.
4. Define fallback procedures.
5. Maintain verification evidence.
6. Record the date and source of verification.
7. Handle external service failures.

If an official integration is unavailable, provide manual review using official verification portals.

Expired or revoked documents must automatically generate alerts and affect relevant trade eligibility according to configured rules.

Do not disclose sensitive identity or banking information publicly.

## 11. Product catalog management

Support agricultural and processed food categories including:

- Spices.
- Coffee.
- Tea.
- Rice.
- Millets.
- Pulses.
- Coconut products.
- Cashew products.
- Dehydrated fruits.
- Dehydrated vegetables.
- Fresh produce.
- Processed foods.
- Packaged foods.
- Edible seeds.
- Planting seeds.
- Agricultural inputs.
- Packaging materials.

Separate food products from planting materials because their applicable compliance requirements differ.

### Product attributes

Every product shall support configurable attributes such as:

- Product ID.
- SKU.
- Product name.
- Scientific name where relevant.
- Category.
- Subcategory.
- Description.
- Country of origin.
- State and district of origin.
- HS or HTS classification reference.
- Grade.
- Variety.
- Processing method.
- Organic certification status.
- Moisture content.
- Purity.
- Minimum order quantity.
- Maximum supply capacity.
- Unit of measurement.
- Packaging type.
- Packaging size.
- Shelf life.
- Storage requirements.
- Allergen information.
- Available certifications.
- Product images.
- Availability status.
- Harvest season.
- Lead time.
- Supported currencies.
- Applicable market restrictions.

Use a master product catalog separate from individual supplier listings.

Support structured attributes and normalized product names to prevent unnecessary duplication.

## 12. Inventory and batch management

Support:

- Raw material lots.
- Processed product batches.
- Finished goods.
- Warehouse inventory.
- Available quantity.
- Reserved quantity.
- Damaged quantity.
- Quarantined quantity.
- Batch expiry.
- Inventory movements.
- Stock adjustments.
- Lot splitting.
- Lot merging.
- Production transformation.
- Inventory reconciliation.

Maintain complete batch genealogy.

Prevent negative inventory and over-allocation using transactional safeguards and concurrency controls.

Inventory adjustments must require a reason and create an audit record.

Support configurable FIFO and FEFO allocation policies.

## 13. Marketplace

Provide a searchable B2B marketplace.

Allow buyers to:

- Discover products.
- Search suppliers.
- Compare quotations.
- Filter by product specifications.
- Review permitted verification evidence.
- Create purchase requirements.
- Save preferred suppliers.
- Request samples.
- Request quotations.
- Initiate negotiations.
- Reorder previous products.

Allow sellers to:

- Publish listings.
- Specify supply capacity.
- Manage inventory.
- Respond to RFQs.
- Submit quotations.
- Upload required evidence.
- Track negotiations.
- Manage purchase orders.
- Manage repeat customers.

The marketplace should prioritize qualified commercial transactions rather than merely generating contact leads.

## 14. Request for Quotation engine

Create structured RFQs containing:

- RFQ ID.
- Buyer organization.
- Product category.
- Product specifications.
- Quantity.
- Unit of measurement.
- Target price where provided.
- Currency.
- Delivery destination.
- Required delivery date.
- Packaging requirements.
- Quality requirements.
- Certification requirements.
- International commercial terms.
- Payment conditions.
- Inspection requirements.
- RFQ expiry.
- Supporting attachments.

Support the following lifecycle:

Draft, Published, Supplier Invitations Sent, Quotations Received, Under Evaluation, Negotiation, Supplier Selected, Converted to Order, Closed, Cancelled and Expired.

Every state transition must be validated.

Record the responsible user, timestamp, previous state, new state and transition reason.

## 15. Supplier quotation and negotiation system

A quotation must contain:

- Quotation ID.
- RFQ ID.
- Supplier organization.
- Offered product.
- Quantity.
- Unit price.
- Currency.
- Estimated production time.
- Dispatch timeline.
- Packaging cost.
- Freight cost where applicable.
- Applicable commercial terms.
- Payment terms.
- Quote validity.
- Available quality evidence.
- Compliance exceptions.
- Additional commercial conditions.

Support:

- Quote comparison.
- Counteroffers.
- Quote revisions.
- Negotiation history.
- Document attachments.
- Supplier shortlisting.
- Quote acceptance.
- Quote rejection.
- Quote expiry.

Preserve historical quotation versions.

Never overwrite an accepted commercial quotation.

A revised quotation must create a new version.

## 16. Commercial order management

Support end-to-end commercial tracking.

Order information must include:

- Internal order ID.
- Human-readable order reference.
- Buyer purchase order number.
- Supplier sales order number.
- Buyer organization.
- Seller organization.
- Exporter of record where applicable.
- Importer of record where applicable.
- Product line items.
- Agreed quantities.
- Unit prices.
- Currency.
- Discounts.
- Taxes.
- Freight.
- Insurance.
- Delivery terms.
- Payment schedule.
- Required documents.
- Quality acceptance criteria.
- Delivery milestones.
- Dispute conditions.

Support partial shipments, partial deliveries, cancellations, order adjustments and refunds where appropriate.

Separate order, payment, compliance and shipment statuses.

Do not combine unrelated lifecycle states into a single database status field.

Implement explicit business state-transition rules.

## 17. Compliance and regulatory rules engine

This is a core strategic module.

Create a configurable, auditable rules engine that evaluates trade requirements based on:

- Origin country.
- Destination country.
- Product category.
- Product classification.
- Product processing method.
- Organization role.
- Manufacturing facility.
- Shipment type.
- Packaging type.
- Effective date.
- Applicable trade agreement.
- Product quantity or value.
- Relevant exemption conditions.

### Compliance rule attributes

Each rule must contain:

- Rule ID.
- Rule version.
- Rule name.
- Description.
- Regulatory authority.
- Official source reference.
- Jurisdiction.
- Product applicability.
- Business role applicability.
- Required evidence.
- Applicability conditions.
- Mandatory or conditional classification.
- Effective date.
- Expiry date.
- Review date.
- Reviewer.
- Verification method.
- Severity.
- Blocking or advisory classification.
- Publication status.

Support draft, reviewed, published, superseded and retired rule states.

Do not allow unreviewed rules to affect production transactions.

Store the exact rule version evaluated for each transaction.

When regulations change, historical decisions must retain their original regulatory context.

Reevaluate open transactions according to effective dates and approved transition policies.

### Compliance check outputs

- Applicable.
- Not applicable.
- Evidence missing.
- Evidence under review.
- Passed.
- Failed.
- Expired.
- Specialist review required.
- Unable to determine.

Mandatory checks marked failed, missing or unable to determine must prevent the platform from marking a transaction internally export-ready.

Only authorized reviewers may approve exceptions where permitted.

The platform shall provide compliance assistance, not government certification or legal guarantees.

## 18. International trade compliance

Design country-specific regulatory packs.

The initial regulatory packs shall cover India domestic trade and selected India-to-US agricultural food transactions.

Prepare the architecture to support additional jurisdictions.

Potential rule sources include:

- DGFT export policy.
- FSSAI requirements.
- APEDA.
- Relevant commodity boards.
- Indian customs requirements.
- US FDA.
- USDA APHIS.
- US Customs and Border Protection.
- Applicable Foreign Supplier Verification Program requirements.
- Product-specific labelling requirements.
- Applicable phytosanitary requirements.
- Applicable food safety standards.
- Country-of-origin rules.
- Trade agreement eligibility.
- Tariff and customs classifications.

Distinguish between:

- Mandatory laws.
- Conditional legal requirements.
- Buyer-specific specifications.
- Voluntary certifications.
- Internal platform policies.

Maintain tariff values as effective-dated data, not hardcoded constants.

Do not assume that a trade agreement automatically eliminates all customs duties.

Rules must originate from authoritative, reviewed sources.

## 19. Supplier matching engine

Match supplier capabilities with buyer requirements using:

- Product category.
- Product grade.
- Available quantity.
- Production capacity.
- Location.
- Required market.
- Applicable verification status.
- Certificate scope.
- Quality requirements.
- Price.
- Dispatch timeline.
- Previous transaction history.

First apply mandatory eligibility filters.

Then rank eligible suppliers using configurable, explainable scoring weights.

Do not allow price to override mandatory quality or compliance constraints.

Show the buyer why a supplier matched the requirement and why any applicable requirement remains unmet.

## 20. Document management system

Support secure management of:

- Commercial invoices.
- Proforma invoices.
- Purchase orders.
- Sales contracts.
- Packing lists.
- Certificates of origin.
- Certificates of analysis.
- Food safety documents.
- Inspection reports.
- Shipping documents.
- Bills of lading.
- Insurance documents.
- Payment confirmations.
- Applicable customs declarations.

Provide:

- Secure uploads.
- Configurable file-size restrictions.
- File-type validation.
- Malware scanning.
- Document quarantine.
- Document versioning.
- Content hashing.
- Metadata extraction.
- Access-controlled previews.
- Expiring signed download links.
- Expiry monitoring.
- Retention policies.
- Legal holds where required.
- Audit logging.

Store files in object storage.

Store document metadata and access-control information in the database.

Do not store large binary files directly in transactional database tables without a justified requirement.

## 21. Quality management

Implement:

- Product quality specifications.
- Sampling requests.
- Laboratory testing.
- Inspection scheduling.
- Certificate of Analysis submission.
- Quality approval.
- Nonconformance management.
- Corrective actions.
- Reinspection.
- Rejection and quarantine workflows.

A test result shall support:

- Test identifier.
- Laboratory.
- Accreditation evidence.
- Sample identifier.
- Product batch.
- Test method.
- Measured value.
- Unit.
- Detection limit where applicable.
- Permitted threshold.
- Buyer specification.
- Regulatory rule reference.
- Test date.
- Report date.
- Reviewer.
- Result status.

Do not automatically interpret a missing measurement as a passed test.

Distinguish not detected, below detection limit, not tested and zero values.

Mandatory failed tests must block relevant internal quality release.

## 22. Digital product passport and traceability

Generate a unique traceability reference for each applicable lot or batch.

Track:

- Farm or supplier origin.
- Collection date.
- Harvest date where applicable.
- Raw material lot.
- Processing facility.
- Production batch.
- Packaging details.
- Laboratory evidence.
- Warehouse location.
- Shipment association.
- Customer delivery.

Support QR codes that reveal only permitted information.

Maintain lot genealogy across splits, merges and manufacturing transformations.

Provide forward and backward traceability.

A quality incident must allow authorized users to identify affected lots, orders, shipments and customers.

Support product recalls and quarantine workflows.

Do not introduce blockchain unless a documented requirement demonstrates its necessity.

## 23. Shipment and logistics management

Support:

- Domestic road transportation.
- International sea freight.
- International air freight.
- Multimodal transport.
- Warehouse pickup.
- Consolidated shipments.
- Partial shipments.
- Container management.

Track:

- Shipment ID.
- Order references.
- Transport provider.
- Freight forwarder.
- Origin.
- Destination.
- Port of loading.
- Port of discharge.
- Container number.
- Seal number.
- Bill of lading reference.
- Booking reference.
- Carrier tracking reference.
- Planned dispatch date.
- Actual dispatch date.
- Estimated arrival.
- Actual arrival.
- Customs milestones.
- Delivery confirmation.

Track scheduled and actual milestones separately.

Integrate authorized carrier APIs and webhooks where commercially available.

Implement manual status updates when integrations are unavailable.

Record the source and timestamp of every shipment event.

## 24. Landed cost calculation

Develop a configurable cost calculator.

Include:

- Product value.
- Packaging.
- Inland transportation.
- Export documentation.
- Inspection.
- Laboratory testing.
- Freight.
- Insurance.
- Customs duties.
- Import taxes.
- Port handling.
- Customs broker fees.
- Storage.
- Foreign exchange conversion.
- Platform fees.

Clearly distinguish estimated and confirmed costs.

Record currency, exchange rate source and exchange rate timestamp.

Support allocation of costs across order line items.

Do not double-count costs already included in agreed commercial terms.

## 25. Payment and finance

Support payment tracking rather than unauthorized custody of trade funds.

Integrate only authorized banking and regulated payment providers.

Support commercial arrangements such as:

- Advance payments.
- Bank transfers.
- Partial payments.
- Letters of credit.
- Documentary collections.
- Open account arrangements.
- Approved third-party payment services.

Maintain:

- Payment reference.
- Order reference.
- Payer.
- Payee.
- Amount.
- Currency.
- Payment method.
- External transaction identifier.
- Payment date.
- Settlement date.
- Payment status.
- Reconciliation status.
- Supporting evidence.

Implement idempotent webhook processing and reconciliation.

Never mark a payment settled solely because a user uploaded a screenshot.

Do not store card information, bank credentials or unnecessary sensitive financial information.

Do not implement an unlicensed escrow or lending service.

## 26. Billing and monetization

Build configurable support for:

- Free plans.
- Supplier subscriptions.
- Buyer subscriptions.
- Premium listing services.
- Trade facilitation fees.
- Compliance service fees.
- Document preparation fees.
- Inspection coordination fees.
- Enterprise licensing.
- API usage billing.

Maintain effective-dated pricing plans.

Support billing invoices, payment reconciliation, subscription renewals, cancellations, grace periods and entitlement management.

Separate the platform's own revenue from the total value of goods traded.

Reporting must distinguish gross merchandise value, platform revenue, operating costs, refunds and net revenue.

## 27. Database architecture

Design a normalized relational database with independent domain ownership.

Candidate schemas:

- identity
- organizations
- verification
- catalog
- inventory
- marketplace
- trading
- compliance
- documents
- quality
- logistics
- finance
- billing
- notifications
- audit
- analytics
- integrations

Candidate entities include:

- Organizations
- OrganizationRoles
- Users
- OrganizationMembers
- Facilities
- Addresses
- BusinessDocuments
- VerificationRecords
- Products
- ProductCategories
- ProductAttributes
- SupplierListings
- InventoryLots
- InventoryMovements
- RFQs
- RFQLines
- Quotations
- QuotationVersions
- QuotationLines
- NegotiationMessages
- TradeOrders
- OrderLines
- OrderStateHistory
- ComplianceRules
- ComplianceRuleVersions
- ComplianceEvaluations
- ComplianceCheckResults
- Documents
- DocumentVersions
- LaboratoryReports
- LaboratoryTestResults
- QualityInspections
- QualityNonconformances
- BatchRelationships
- Warehouses
- Shipments
- ShipmentItems
- ShipmentEvents
- Payments
- PaymentAllocations
- ReconciliationRecords
- PricingPlans
- Subscriptions
- BillingInvoices
- Disputes
- Notifications
- AuditEvents
- IntegrationEvents
- OutboxMessages
- InboxMessages
- IdempotencyRecords

Validate this entity model against actual domain requirements before implementing it.

Produce a complete Entity Relationship Diagram with cardinality, primary keys, foreign keys, constraints and ownership boundaries.

## 28. Database standards and identifier strategy

Use database naming conventions consistently.

Use UUIDv7 identifiers where supported and justified, or another documented globally unique identifier strategy.

Maintain separate human-readable references for business users.

Example reference formats:

- ORG-2027-000001
- PRD-2027-000001
- RFQ-2027-000001
- QTN-2027-000001
- ORD-2027-000001
- SHP-2027-000001
- BTH-2027-000001
- CMP-2027-000001
- PAY-2027-000001

Generate human-readable sequences safely under concurrent transactions.

Do not depend on sequential references as an authorization mechanism.

Use appropriate data types:

- UUID for technical identifiers.
- NUMERIC for monetary values.
- NUMERIC for quantities requiring decimal precision.
- TIMESTAMPTZ for absolute timestamps.
- DATE for calendar-only business dates.
- Boolean for true binary states.
- JSONB for controlled flexible attributes where relational modeling is unsuitable.

Avoid floating-point arithmetic for financial calculations.

Define currency-specific rounding rules.

Store absolute timestamps in UTC.

Display dates and timestamps according to the user's locale and timezone.

Maintain created, updated and version fields where relevant.

Support optimistic concurrency control.

Use database constraints to enforce critical integrity rules.

Soft deletion shall be employed only where appropriate. Maintain explicit retention and permanent deletion policies.

## 29. Enterprise indexing and search performance

Treat database indexing as a first-class architectural requirement.

Create indexes based on documented query patterns, cardinality, filtering, ordering and expected workload.

Do not create indexes indiscriminately.

### Exact identifier searches

Optimize searches for:

- Organization ID.
- Organization reference.
- GSTIN or permitted registration identifiers.
- Product ID.
- SKU.
- RFQ reference.
- Quotation reference.
- Order reference.
- Purchase order number.
- Batch number.
- Invoice number.
- Shipment reference.
- Container number.
- Payment reference.

Use unique indexes where business uniqueness is required.

For organization-specific business identifiers, define uniqueness using the appropriate tenant or business scope.

### Date-based searches

Optimize tenant-scoped queries using:

- Created timestamp.
- Updated timestamp.
- Order date.
- Invoice date.
- Shipment date.
- Delivery date.
- Payment date.
- Expiry date.
- RFQ closing date.

Use composite indexes aligned with tenant scope, filter conditions and sorting requirements.

For filterable calendar dates, use DATE values when the business meaning is a date without a time.

For timestamp filtering, use half-open date ranges rather than applying date-conversion functions to indexed columns.

Handle timezone conversion before executing indexed timestamp queries.

### Composite index patterns

Evaluate indexes such as:

- Tenant ID, created timestamp, record ID.
- Tenant ID, status, created timestamp, record ID.
- Organization ID, order date.
- Product category, active status.
- Product ID, supplier organization ID.
- Shipment ID, event timestamp.
- Order ID, document type.
- Organization ID, document expiry date.
- Product category, destination country, effective date.

These are candidate patterns, not mandatory indexes.

Validate every high-impact index against actual query execution plans.

### Advanced search

Support:

- Exact search.
- Prefix search.
- Product name search.
- Company name search.
- Date range search.
- Partial identifier search.
- Typo-tolerant text search.
- Category filters.
- Geographic filters.
- Status filters.
- Currency filters.
- Quantity and price range filters.
- Combined filters.
- Saved search configurations.

Use PostgreSQL B-tree indexes for appropriate exact and range searches.

Evaluate GIN full-text indexes and pg_trgm indexes for text search.

Use partial indexes for frequently queried active subsets when data distribution justifies them.

Evaluate BRIN indexes for very large, naturally time-ordered tables.

Introduce partitioning only when table size, retention or workload provides a measurable benefit.

### Pagination

Implement cursor-based keyset pagination for large transactional datasets.

Use deterministic ordering with a unique tie-breaker.

Avoid large-offset pagination on high-volume tables.

Support configurable page sizes with a defined maximum.

### Query performance

Prevent:

- N+1 database queries.
- Unbounded result sets.
- Unnecessary full table scans on large selective queries.
- Excessive database round trips.
- Unnecessary object tracking.
- Unnecessary column retrieval.
- Long-running transactions.
- Unbounded reporting queries.
- Leading wildcard queries without appropriate search indexing.

Use projections, bounded queries, parameterized SQL and efficient access patterns.

Use EXPLAIN ANALYZE and buffer statistics in safe test environments.

Monitor:

- Slow queries.
- Index utilization.
- Duplicate indexes.
- Unused indexes.
- Query execution time.
- Lock contention.
- Deadlocks.
- Database CPU.
- Memory.
- Connection pool utilization.
- Storage growth.
- Replication lag where applicable.

Maintain a documented index catalog.

Include the query pattern, index purpose, expected benefit and write overhead.

Performance claims must be supported by reproducible benchmarks.

## 30. Global enterprise search

Create a unified search interface that retrieves authorized results across all applicable modules.

A user entering an order number should be able to locate related orders, invoices, shipments and payments.

A user entering a company name should be able to locate authorized organization profiles, RFQs and transaction records.

Support:

- Identifier recognition.
- Search suggestions.
- Search result grouping.
- Search highlighting.
- Faceted filtering.
- Recent searches.
- Saved searches.
- Deep links.
- Date shortcuts.
- Debounced input.
- Cancellation of obsolete requests.

Implement identifier-first lookup for recognizable exact references.

Use text search only when required.

Search results must respect tenant isolation, organization membership, business permissions and document visibility.

External search indexes must never expose information unavailable through the primary application authorization model.

Where eventual consistency applies, show appropriate synchronization status.

## 31. API design standards

Design versioned REST APIs.

Organize endpoints according to business resources.

Support:

- OpenAPI documentation.
- Strongly typed request and response contracts.
- Consistent pagination.
- Filtering.
- Sorting.
- Request validation.
- Resource authorization.
- Correlation IDs.
- Idempotency keys.
- Rate limiting.
- Standardized error responses.
- API versioning.
- Secure webhook endpoints.

Use RFC 9457 Problem Details or equivalent standardized API error contracts.

Do not expose internal stack traces or database details to API consumers.

Define appropriate HTTP status codes for validation, authorization, conflicts, throttling and unexpected failures.

Support backward compatibility for existing integrations.

Publish deprecation policies for breaking changes.

## 32. Multi-tenancy and organization isolation

Design explicit organization-level and tenant-level data access policies.

Every request must derive its authorization context from trusted authentication and membership information.

Never trust a tenant identifier supplied by a client without validating authorization.

Support:

- Tenant-scoped queries.
- Organization memberships.
- Permission mapping.
- Resource ownership.
- Controlled cross-organization collaboration.
- Explicit sharing of trade records.
- Administrative access policies.

Evaluate PostgreSQL row-level security as an additional defense where suitable.

Ensure connection pooling and tenant context handling cannot leak data between organizations.

Cross-organization orders must be visible only to authorized participants.

Create automated tests that attempt unauthorized cross-tenant access through APIs, files, search, exports and background processes.

## 33. Security architecture

Follow the current applicable OWASP ASVS and OWASP API Security guidance.

Implement:

- Secure authentication.
- Multi-factor authentication.
- Role-based authorization.
- Resource-level authorization.
- Least privilege.
- HTTPS.
- Encryption at rest.
- Secure secret management.
- Input validation.
- Output encoding.
- Content Security Policy.
- CSRF protection where applicable.
- SQL injection prevention.
- XSS protection.
- SSRF prevention.
- Secure file uploads.
- Malware scanning.
- Brute-force protection.
- Rate limiting.
- Session revocation.
- Secure cookie configuration.
- Dependency vulnerability scanning.
- Secret scanning.
- Container scanning.
- Infrastructure security scanning.

Do not store secrets in source code, logs or committed configuration files.

Use managed identities where supported.

Require stronger authentication and explicit approval for sensitive administrative actions.

Create a threat model using STRIDE or an equivalent documented method.

Include abuse cases for fraudulent RFQs, fake certificates, account takeover, unauthorized document access, payment manipulation and cross-tenant exposure.

## 34. Privacy and regulatory obligations

Assess applicable privacy obligations, including:

- India's Digital Personal Data Protection framework.
- GDPR where applicable.
- Relevant international data protection requirements.
- Contractual confidentiality requirements.
- Data retention obligations.

Implement:

- Data minimization.
- Purpose limitation.
- Privacy notices.
- Consent records where applicable.
- Authorized access.
- Personal data export.
- Correction workflows.
- Deletion workflows.
- Retention policies.
- Incident reporting.
- Data processing records.

Obtain legal specialist review before production launch.

Do not claim formal privacy compliance or security certification without appropriate assessment.

## 35. Reliability and distributed processing

Design for failures in external systems.

Implement:

- Explicit timeouts.
- Bounded retries.
- Exponential backoff.
- Jitter.
- Circuit breakers.
- Rate-limit awareness.
- Dead-letter queues.
- Idempotent consumers.
- Duplicate event detection.
- Transactional outbox pattern.
- Inbox processing where appropriate.
- Event versioning.
- Replay controls.
- Controlled manual recovery.

Use at-least-once delivery assumptions for external messaging unless documented otherwise.

Do not claim exactly-once delivery across distributed systems.

Achieve effective duplicate prevention through idempotency and transactional state management.

Never retry a potentially irreversible external payment operation without an appropriate idempotency mechanism.

## 36. Caching strategy

Use caching only for measurable performance benefits.

Suitable candidates include:

- Public product categories.
- Approved regulatory reference data.
- Static configuration.
- Frequently accessed product listings.
- Public market intelligence.

Avoid caching sensitive records without identity-aware cache keys and authorization safeguards.

Define:

- Cache keys.
- Expiration.
- Invalidation.
- Stale-data handling.
- Memory limits.
- Stampede protection.

Do not treat Redis as the authoritative source for financial transactions, inventory ownership or compliance decisions.

The transactional database remains the authoritative source.

## 37. Enterprise performance targets

Treat the following as initial engineering acceptance targets, not claims of achieved performance.

Validate and revise them based on real workload, commercial priorities and infrastructure budget.

### Online API targets

- Indexed exact identifier lookup: P95 server response within 150 milliseconds.
- Standard read APIs: P95 within 300 milliseconds.
- Standard write APIs: P95 within 500 milliseconds.
- Complex filtered searches: P95 within 750 milliseconds.
- Global search: P95 within one second.
- External long-running verification operations: asynchronous completion.

### Frontend targets

- Largest Contentful Paint: 2.5 seconds or better at the 75th percentile where achievable.
- Interaction to Next Paint: 200 milliseconds or better at the 75th percentile.
- Cumulative Layout Shift: 0.1 or lower.
- Responsive loading behavior on slower mobile connections.

### Availability targets

- Initial production availability objective: 99.9%.
- Enterprise growth objective: 99.95%, subject to infrastructure investment.
- Initial recovery point objective: 15 minutes.
- Initial recovery time objective: two hours.

Define measurement windows, excluded conditions and critical user journeys.

Measure P50, P95 and P99 latencies.

Perform realistic load testing using separate controlled test environments.

Include mixed read and write workloads, realistic organization sizes, date filters, concurrent orders, large catalogs, document metadata and permission checks.

## 38. Scalability objectives

Design the architecture to evolve through multiple capacity stages.

### Initial operating stage

- 1,000 registered organizations.
- 10,000 registered users.
- 100,000 product listings.
- 100,000 annual trade records.

### Growth stage

- 10,000 organizations.
- 100,000 users.
- 1 million product listings.
- Millions of annual transactional records.

### Advanced enterprise stage

- 100,000 organizations.
- 1 million registered users.
- 10 million product listings.
- Tens of millions of trade and shipment events.

These are architectural planning scenarios, not expected customer forecasts.

Define concurrent traffic assumptions separately.

For each stage, document:

- Infrastructure topology.
- Database sizing.
- Search architecture.
- Storage requirements.
- Scaling triggers.
- Operational costs.
- Availability trade-offs.
- Observed benchmark results.

Use actual workloads to determine when read replicas, distributed search, service extraction or partitioning become necessary.

## 39. Monitoring and observability

Implement structured logs, distributed tracing and metrics using OpenTelemetry and Application Insights or equivalent.

Track:

- Correlation ID.
- Trace ID.
- Service name.
- Operation name.
- Request duration.
- Response status.
- Failure category.
- Dependency latency.
- Retry count.
- Queue processing delay.
- Database operation metrics.

Do not log passwords, tokens, complete financial identifiers, sensitive documents or unnecessary personal information.

Define monitoring dashboards for:

- Application availability.
- API latency.
- API error rate.
- Database performance.
- Search performance.
- Queue backlog.
- Document processing.
- Failed integrations.
- Compliance review workload.
- Payment reconciliation.
- Shipment tracking.
- Security anomalies.

Create actionable alerts with documented owners, severity, investigation instructions and escalation paths.

## 40. Audit trail

Maintain audit events for critical operations.

Record:

- Actor identifier.
- Organization context.
- Event identifier.
- Entity type.
- Entity identifier.
- Operation.
- Previous value where appropriate.
- New value where appropriate.
- Timestamp.
- Correlation identifier.
- Approved reason.
- Relevant source.

Protect audit history against unauthorized modification.

Restrict audit access to appropriately authorized roles.

Redact sensitive values.

Implement retention and archival rules.

Support investigation of changes by identifier, date range, organization, actor and event category.

## 41. Notifications

Support:

- In-app notifications.
- Email.
- SMS through approved providers.
- WhatsApp Business integration where commercially appropriate.
- Push notifications in later mobile releases.

Notification events include:

- New RFQ.
- New quotation.
- Counteroffer.
- Order confirmation.
- Missing compliance evidence.
- Expiring certificates.
- Failed quality checks.
- Shipment status change.
- Delivery confirmation.
- Payment due date.
- Payment reconciliation.
- Dispute updates.
- Subscription renewal.

Provide user preferences and unsubscribe mechanisms appropriate to notification type.

Use background queues for delivery.

Prevent duplicate notifications.

Maintain a notification delivery history.

## 42. Artificial intelligence capabilities

AI shall assist users rather than autonomously make consequential decisions.

Implement phased capabilities for:

- Supplier matching assistance.
- Regulatory information retrieval.
- Document classification.
- OCR and document extraction.
- Certificate metadata extraction.
- Product catalog normalization.
- Translation.
- Market intelligence summaries.
- Shipment delay explanations.
- Customer support assistance.
- Fraud anomaly detection.
- Document drafting.

Use retrieval-augmented generation for compliance assistance.

Ground regulatory answers in reviewed authoritative documents.

Every compliance answer shall include source references, applicability context and effective dates where available.

If information is insufficient, the system must report that the requirement cannot be determined.

Prevent prompt injection from uploaded documents and external content.

Restrict AI tools to authorized tenant data.

Treat extracted document values as unverified until validated.

Do not allow AI to independently approve compliance, release products, authorize financial transactions or issue certifications.

Maintain AI usage budgets, model evaluations, error reporting and human review.

## 43. Analytics and dashboards

### Buyer dashboard

- Open RFQs.
- Quotations received.
- Preferred suppliers.
- Purchase orders.
- Procurement spend.
- Upcoming deliveries.
- Pending compliance requirements.
- Outstanding payments.

### Supplier dashboard

- Active listings.
- Incoming RFQs.
- Submitted quotations.
- Confirmed orders.
- Inventory availability.
- Expiring certificates.
- Shipment status.
- Receivables.
- Sales trends.

### Platform administrator dashboard

- Registered organizations.
- Verification backlog.
- Active buyers.
- Active suppliers.
- Completed transactions.
- Gross merchandise value.
- Platform revenue.
- Trade conversion rate.
- Disputes.
- Compliance exceptions.
- System health.

### Business intelligence

Support date-filtered analytics by geography, product category, organization, transaction status and currency.

For large datasets, separate analytical workloads from transactional workloads using appropriate reporting models.

Do not run unbounded aggregation queries against production transaction tables.

## 44. Testing strategy

Implement comprehensive automated testing.

### Unit testing

Test:

- Domain rules.
- Pricing calculations.
- Currency rounding.
- Quantity calculations.
- State transitions.
- Compliance conditions.
- Supplier matching.
- Authorization decisions.

### Integration testing

Use real PostgreSQL instances in isolated test environments through Testcontainers or equivalent.

Test:

- Database migrations.
- Foreign key constraints.
- Transactions.
- Concurrent inventory reservations.
- Index-supported queries.
- API endpoints.
- Document storage.
- Messaging.
- Outbox processing.
- Idempotency.
- Tenant isolation.

### End-to-end testing

Use Playwright.

Cover:

1. Buyer registration.
2. Supplier registration.
3. Document submission.
4. Administrator verification.
5. Product listing.
6. Buyer RFQ creation.
7. Supplier quotation.
8. Negotiation.
9. Order creation.
10. Compliance evaluation.
11. Quality evidence submission.
12. Shipment tracking.
13. Payment status reconciliation.
14. Transaction closure.

### Failure testing

Include:

- Duplicate API requests.
- Expired authentication.
- Unauthorized access.
- External API timeout.
- Database interruption.
- Queue retries.
- Corrupted document upload.
- Expired certificate.
- Failed laboratory result.
- Concurrent inventory reservation.
- Duplicate payment event.
- Interrupted shipment update.
- Invalid date range.
- Invalid currency.
- Negative quantity.
- Excessively large payloads.

### Performance testing

Use k6, NBomber or another suitable load-testing framework.

Test individual endpoints and complete business journeys.

Generate clearly labelled synthetic test data only.

Benchmark workloads with 100,000, 1 million and larger record counts where appropriate.

Record hardware configuration, database size, index configuration, dataset characteristics, concurrent users and latency percentiles.

Critical domain, financial, compliance and authorization paths must have thorough test coverage.

Do not optimize superficial code coverage percentages at the expense of meaningful test quality.

## 45. Disaster recovery

Implement:

- Automated database backups.
- Point-in-time recovery.
- Object storage recovery controls.
- Infrastructure reproducibility.
- Secure backup access.
- Documented restoration procedures.
- Periodic recovery exercises.

Test database restoration before declaring production readiness.

Validate recovery objectives through actual recovery drills.

Create runbooks for:

- Database outage.
- Application outage.
- Accidental data deletion.
- Credential compromise.
- External integration failure.
- Queue backlog.
- Document corruption.
- Security incident.
- Failed deployment.

## 46. CI/CD and deployment

Every pull request must execute appropriate:

- Build validation.
- Formatting checks.
- Static analysis.
- Unit tests.
- Integration tests.
- Security scans.
- Dependency checks.
- Migration checks.

Implement staged deployment with:

- Automated development deployments.
- Controlled staging deployments.
- Production approval.
- Health checks.
- Smoke tests.
- Deployment monitoring.
- Rollback procedures.

Use backward-compatible expand-and-contract database migrations when necessary.

Do not run uncontrolled destructive database migrations in production.

Maintain environment-specific configuration without committing secrets.

Use infrastructure as code for repeatable deployments.

## 47. Cloud cost optimization

The platform must provide enterprise architectural quality without unnecessary initial infrastructure expenses.

Implement:

- Resource tagging.
- Environment budgets.
- Cost alerts.
- Autoscaling limits.
- Storage lifecycle policies.
- Log retention limits.
- Appropriate database sizing.
- Scheduled shutdown of nonproduction resources where applicable.
- Controlled AI usage.
- API request quotas.
- Third-party integration budgets.

Prepare separate cost estimates for development, pilot production, growth production and high-availability enterprise production.

Use current regional cloud pricing when estimating actual deployment costs.

Do not provision or purchase cloud resources without explicit authorization.

## 48. Documentation requirements

Maintain the following documentation throughout development:

- Product requirements document.
- Architecture overview.
- C4 system context diagram.
- C4 container diagram.
- Component architecture.
- Deployment architecture.
- Entity Relationship Diagram.
- Database dictionary.
- Index catalog.
- API documentation.
- Business process workflows.
- Sequence diagrams.
- Compliance rule model.
- Security architecture.
- Threat model.
- Data classification policy.
- Authorization matrix.
- Test strategy.
- Performance benchmark reports.
- Disaster recovery runbook.
- Operational support guide.
- Deployment guide.
- Architecture Decision Records.
- Local development guide.
- User manuals.

Every architectural decision must document its rationale, alternatives, trade-offs and consequences where materially relevant.

## 49. Repository structure and engineering conventions

Create a clean repository containing:

- Frontend application.
- Backend application.
- Domain modules.
- Application services.
- Infrastructure implementations.
- API contracts.
- Database migrations.
- Automated tests.
- Infrastructure as code.
- Architecture documentation.
- Development scripts.
- Deployment workflows.

Use consistent naming, formatting and dependency management.

Business rules must not be duplicated across controllers, frontend components and database procedures.

Keep domain logic independent from external infrastructure where practical.

Avoid unnecessary abstraction and overengineering.

Use shared abstractions only where repeated requirements justify them.

## 50. Development phases

### Phase 0: Product discovery and architecture

Deliver:

- Product requirements.
- User personas.
- Scope boundaries.
- Business workflows.
- Architecture.
- Database design.
- Security model.
- UX wireframes.
- Development backlog.
- Testing plan.
- Cost assumptions.

### Phase 1: Engineering foundation

Build:

- Repository.
- Local development environment.
- Database.
- Authentication.
- Organization management.
- Authorization.
- CI/CD.
- Logging.
- Health checks.
- Base design system.

### Phase 2: Verified marketplace

Build:

- Organization onboarding.
- Verification.
- Document management.
- Product catalog.
- Supplier listings.
- Global search.
- RFQ creation.
- Quotations.

### Phase 3: Trade execution

Build:

- Negotiation.
- Order management.
- Commercial documents.
- Notifications.
- Activity history.
- Basic shipment tracking.

### Phase 4: Compliance and quality

Build:

- Reviewed regulatory rules.
- Compliance evaluation.
- Product-specific checklists.
- Laboratory reports.
- Quality review.
- Batch traceability.

### Phase 5: Financial and logistics integrations

Build:

- Authorized payment tracking.
- Reconciliation.
- Freight forwarding integration.
- Carrier integration.
- Landed cost calculation.
- Billing and subscription management.

### Phase 6: Intelligence and scale

Build:

- Market intelligence.
- AI document assistance.
- Advanced search.
- Reporting.
- Demand insights.
- Performance optimization.
- Scalability improvements.

### Phase 7: Production readiness

Complete:

- Security assessment.
- Load testing.
- Backup restoration.
- Accessibility testing.
- Regulatory specialist review.
- Pilot transaction validation.
- Operational runbooks.
- Incident response procedures.

## 51. Instructions for the AI development agent

Before writing application code:

1. Read the entire master specification.
2. Inspect the existing repository, if any.
3. Identify contradictory or unclear requirements.
4. Document assumptions.
5. Identify implementation risks.
6. Define the initial MVP scope.
7. Create the architecture.
8. Create the data model.
9. Create the security and authorization model.
10. Create the UI design system.
11. Create the development backlog.
12. Define acceptance criteria.
13. Establish the quality gates.
14. Create a dependency-aware implementation plan.

Do not attempt to generate the entire enterprise application in one response.

Work incrementally.

For every development milestone:

1. State the requirement being implemented.
2. Explain the proposed implementation.
3. Identify affected modules.
4. Identify database changes.
5. Identify security considerations.
6. Implement the feature.
7. Create database migrations if required.
8. Write automated tests.
9. Execute available tests.
10. Fix discovered failures.
11. Update documentation.
12. Report actual completion status.
13. Identify unresolved issues.

Do not claim that a test passed unless it was executed successfully.

Do not claim that an integration works unless it has been verified.

Do not invent API endpoints, government interfaces, regulatory requirements or credentials.

Where external integration access is unavailable, define the interface, implement a clearly labelled test adapter and document what remains necessary for production.

Never silently remove tests or bypass authorization to make a feature appear functional.

Do not replace persistent functionality with static screens or hardcoded data.

Do not expose production secrets.

Do not perform destructive operations, purchase resources or deploy to production without explicit authorization.

## 52. Definition of done

A feature is complete only when applicable:

- Business requirements are satisfied.
- UI is functional.
- Data is persisted.
- Input is validated.
- Authorization is enforced.
- Tenant isolation is tested.
- Errors are handled.
- Database constraints are implemented.
- Index requirements are evaluated.
- APIs are documented.
- Automated tests are written and executed.
- Accessibility is evaluated.
- Audit events are implemented.
- Monitoring is available.
- Relevant documentation is updated.
- Security checks pass.
- Known limitations are documented.

## 53. Initial execution command

Begin with Phase 0.

Create the complete architectural foundation before implementing feature modules.

Produce the following initial deliverables in the repository:

1. PRODUCT_REQUIREMENTS.md
2. MVP_SCOPE.md
3. ARCHITECTURE.md
4. DATABASE_DESIGN.md
5. DATABASE_INDEX_STRATEGY.md
6. API_DESIGN.md
7. SECURITY_ARCHITECTURE.md
8. AUTHORIZATION_MATRIX.md
9. COMPLIANCE_ENGINE_DESIGN.md
10. UI_UX_DESIGN_SYSTEM.md
11. USER_JOURNEYS.md
12. PERFORMANCE_REQUIREMENTS.md
13. TEST_STRATEGY.md
14. CLOUD_INFRASTRUCTURE.md
15. COST_OPTIMIZATION.md
16. DEVELOPMENT_ROADMAP.md
17. PRODUCT_BACKLOG.md
18. RISK_REGISTER.md
19. ARCHITECTURE_DECISIONS.md
20. README.md

After creating these documents, validate them against one another.

Identify any unresolved architectural decisions and present reasonable recommendations.

Then establish the development environment and implement Phase 1 in controlled, testable milestones.

The ultimate goal is to build a commercially viable, reliable, secure, scalable and maintainable agricultural trade platform that can grow from a regional startup into an international enterprise ecosystem.