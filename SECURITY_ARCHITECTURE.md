# Security Architecture

## Security principles
- Default deny
- Least privilege
- Tenant isolation
- Secure by default
- Explicit human approval for consequential actions
- Short-lived credentials and managed identities

## Identity
- OAuth 2.0/OIDC identity provider
- MFA for privileged and financial/compliance actions
- Session revocation support
- Backend derives identity and organization membership from trusted claims plus server-side membership records
- Clients cannot assert authorization solely from an organization identifier

## Authorization
- Role-based permissions at organization scope
- Resource-level checks for participant and ownership constraints
- Administrative access recorded and audited
- Permission changes take effect without stale cached authorization

## Input and output
- Strict schema validation
- Parameterized database access
- HTML encoding and CSP
- CSRF protection for cookie-based flows where applicable
- Output excludes hidden, sensitive or unshared fields

## Files
- Client-side and server-side file validation
- Configurable size and MIME allowlists
- Malware quarantine and scan before availability
- Object storage private by default
- Expiring signed links
- Hash and version metadata
- Legal hold and retention controls

## Secrets
- Azure Key Vault or equivalent
- Managed identities
- No secrets in source, logs or Docker Compose committed values
- Secret rotation runbooks

## Abuse cases
- Fake RFQs and quotations
- Fake or expired certificates
- Account takeover
- Unauthorized document access
- Cross-tenant identifier guessing
- Payment manipulation
- Malicious upload content
- AI prompt injection

## Supply-chain security
- Dependency vulnerability and secret scanning
- Container and infrastructure scanning
- Signed builds or provenance review
- Minimal base images
- Regular patching

## Data protection
- TLS in transit
- Encryption at rest
- Field-level protection for highly sensitive values where justified
- Sensitive logs are prohibited or redacted
- Personal data export and deletion workflows follow product policy

## Threat model
STRIDE modeling is required before each major feature. The final threat model, abuse cases and data flow diagrams are Phase 0 follow-up artifacts.
