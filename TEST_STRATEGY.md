# Test Strategy

## Test levels

### Unit
- Domain state transitions
- Currency and quantity calculations
- Compliance applicability
- Supplier matching eligibility and scoring
- Authorization decisions

### Integration
- Real PostgreSQL through isolated Testcontainers or equivalent
- EF migrations and constraints
- Concurrent inventory reservations
- API validation and authorization
- Document storage adapters
- Outbox/inbox processing
- Idempotency and webhook replay
- Cross-tenant isolation

### End-to-end
Playwright journeys include:
1. Buyer registration
2. Supplier registration
3. Document submission
4. Administrator verification
5. Product listing
6. RFQ creation
7. Supplier quotation
8. Negotiation
9. Order creation
10. Compliance evaluation
11. Quality evidence
12. Shipment tracking
13. Payment reconciliation
14. Transaction closure

### Failure testing
- Duplicate API requests
- Expired authentication
- Unauthorized access
- External timeout
- Database interruption
- Queue retries
- Corrupted upload
- Expired certificate
- Failed laboratory result
- Concurrent inventory reservation
- Duplicate payment event
- Invalid ranges/currency/quantities
- Excessively large payload

## Quality gates
- Build and formatting
- Static analysis
- Unit and integration tests
- Migration validation
- Security and dependency scans
- Tenant-isolation tests
- Accessibility checks
- Smoke tests in staged deployments

## Test data
Use clearly labelled synthetic data only. Never copy production personal or trade data into test systems.

## Pass criteria
Critical authorization, financial, compliance and inventory paths require deterministic automated coverage and executed passing tests.
