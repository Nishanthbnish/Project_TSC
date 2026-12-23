# Identity and Organization Architecture

## Status
Milestone 3 implementation foundation; independent review required before production use.

## Identity framework
The implementation uses ASP.NET Core Identity with PostgreSQL persistence through Entity Framework Core. Password hashing, credential storage, security stamps and token providers are provided by the framework.

The local session is a secure HttpOnly application cookie. The development environment permits SameAsRequest and Lax cookie settings for localhost; production policy must use HTTPS, Strict or approved SameSite settings and managed secrets.

## Authentication

Implemented:
- User registration.
- Secure password login.
- Cookie logout.
- Session endpoint.
- Account lockout after repeated failed login attempts.
- CSRF token endpoint and CSRF validation for mutating controller actions.
- Correlation-ID audit events for registration, login and organization operations.

Not yet implemented:
- Email verification delivery.
- Password-reset delivery.
- MFA enrollment.
- External OIDC provider adapter.
- Session revocation UI and security-event review.
- Platform administrator provisioning workflow.

## Organization model

Persistence includes:
- Organizations.
- Organization members.
- Organization business roles.
- Organization member access roles.
- Organization invitations.
- Audit events.
- ASP.NET Identity users and security tables.

New organizations receive `NotSubmitted` verification status. Business roles are created with `PendingVerification` status.

## Authorization

Every organization resource check requires an active `OrganizationMember` relationship for the authenticated user. Organization creation creates the user and owner membership in one database transaction. Organization updates require owner membership.

The organization invitation flow is owner-controlled. Public organization endpoints require authentication; cross-tenant organization lookups are denied or hidden as 404.

Frontend route protection is additional defense; backend membership checks remain authoritative.

## Database ownership

Schemas:
- `identity`: ASP.NET Identity tables and credentials.
- `organizations`: organizations, memberships, business roles and invitations.
- `audit`: append-oriented audit events.
- `public`: foundation health records.

## API paths

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/logout`
- `GET /api/v1/auth/session`
- `GET /api/v1/auth/csrf`
- `GET /api/v1/organizations`
- `POST /api/v1/organizations`
- `GET /api/v1/organizations/{organizationId}`
- `PUT /api/v1/organizations/{organizationId}`
- `POST /api/v1/organizations/switch`
- `GET /api/v1/organizations/{organizationId}/members`
- `POST /api/v1/organizations/{organizationId}/members/invite`

## Known limitations

- Invitation acceptance, membership suspension and removal APIs require separate review and implementation.
- Organization access-role claims are stored but are not yet represented in a complete permission policy matrix.
- Platform administration roles are not publicly provisioned.
- Email delivery and external identity providers are unavailable in local development.
- The migration must be retested against a dedicated integration database before production release.
