# Milestone 3.1 Identity Completion and Security Hardening — Proposed Design

## Status
Proposed implementation design for independent review before feature completion.

## Existing implementation review

- Backend: ASP.NET Core 10 modular API foundation.
- Identity: `Microsoft.AspNetCore.Identity` backed by PostgreSQL/EF Core.
- Session: HttpOnly application cookie with development Lax/SameAsRequest settings and production guidance for Secure/Strict.
- Mutations: antiforgery header and cookie flow.
- Organization: organization, member, business role and invitation entities with PostgreSQL migration.
- Authorization: backend membership checks for organization resources.
- Frontend: credentialed fetch API client and login/registration/buyer/supplier screens.

## Material security gaps

1. Email confirmation is not required by the Identity configuration.
2. Password reset and resend-verification flows are absent.
3. TOTP MFA is not configured or exposed.
4. Platform roles and provisioning are absent.
5. Invitation acceptance/cancellation/removal and role revocation are absent.
6. Existing sessions are not revoked when membership status changes.
7. The global rate limiter is not aligned with login/reset/invitation abuse patterns.
8. Secure cookie and Data Protection restart behavior require production configuration review.
9. The frontend dashboard checks session after render rather than using server-resolved route protection.
10. Integration tests for Identity and tenant isolation are not substantial.

## Approved implementation design

### Identity completion

- Set email confirmation requirements according to policy while allowing unverified users to create organizations only if approved authorization policy permits it.
- Use `UserManager.GenerateEmailConfirmationTokenAsync` and `VerifyUserTokenAsync`.
- Use `UserManager.GeneratePasswordResetTokenAsync` and `ResetPasswordAsync`.
- Return identical password-reset responses for registered and unregistered addresses.
- Use an `IEmailSender<ApplicationUser>` adapter backed by a local development sink. It records a non-production verification/reset link only in an explicitly protected development store or log sink.
- No SMTP or paid provider is required for this milestone.

### MFA

- Use ASP.NET Core Identity TOTP APIs: authenticator key, shared key/QR setup data, verification codes, recovery codes and reset operations.
- Require reauthentication before enrollment/reset/disable operations.
- Store MFA secrets only through framework-managed user fields and configured recovery-code storage.
- Require platform administrators to have MFA before entering protected administrator routes.

### Platform administration

- Add platform role constants for Super Administrator, Verification Administrator, Compliance Administrator, Support Administrator and Read-only Auditor.
- Public registration cannot add platform roles.
- Add a local development provisioning command or script that explicitly selects an existing user and role.
- Require no hardcoded credentials or committed password values.
- Add protected `/api/v1/admin` authorization policy foundations and an administrator workspace route.
- No full verification workflow is added.

### Membership lifecycle

- Add invitation acceptance, cancel, list and expiry APIs.
- Tokens remain hashed in PostgreSQL; development-only acceptance links are delivered only through a clearly marked local email sink.
- Accept is transactional: validate email and status, find or require matching account, create active membership, assign the invited access role and mark invitation accepted.
- Add suspend/reactivate/remove endpoints for owner or administrator authorization.
- Prevent removal or suspension of the final active owner.
- On suspension/removal, update the security stamp for the affected user and clear/replace organization claims at the next request.
- Add ownership transfer only when review approves; for Milestone 3.1 it may remain explicitly disabled.

### Security policy

- Add named login/reset/invitation rate-limit partitions by IP and normalized email where available.
- Keep the existing global limiter as a fallback.
- Preserve SecurityStampValidator for session validation.
- Add Data Protection key persistence in a documented local key directory; production storage remains a separate deployment decision.
- Keep CORS restricted to the approved frontend origin.
- Keep mutations antiforgery-protected; document same-origin/BFF preference for production.
- Frontend routes use session API checks and backend `[Authorize]` remains authoritative.

## Database changes

Only after migration review:

- User fields for verification status are already present or framework-managed.
- Platform role assignments use the existing ASP.NET Identity role tables.
- Invitation entity gains accepted-by user identifier and status timestamps if required.
- Member entity gains suspension and revocation timestamps if not already present.
- Audit events gain security and membership event types.
- Index review: unique normalized email, unique organization-member pair, member organization/status, invitation organization/email/status and expiry, audit organization/timestamp and actor/timestamp.

No migration will run without a build and SQL review.

## API increments

- `POST /api/v1/auth/email-verification/resend`
- `POST /api/v1/auth/email-verification/verify`
- `POST /api/v1/auth/password-reset/request`
- `POST /api/v1/auth/password-reset/confirm`
- `POST /api/v1/auth/mfa/setup`
- `POST /api/v1/auth/mfa/verify`
- `POST /api/v1/auth/mfa/recovery-codes`
- `GET /api/v1/auth/mfa/status`
- Organization member and invitation lifecycle endpoints under `/api/v1/organizations/{organizationId}`
- Protected `/api/v1/admin/session` and admin provisioning status endpoints.

## Test increments

- Identity duplicate and lockout tests.
- Email verification and reset token tests.
- TOTP setup/verification tests.
- Invitation expiry/acceptance/reuse tests.
- Final-owner removal and suspension tests.
- Public and cross-tenant authorization tests.
- Missing/invalid antiforgery tests.
- Native PostgreSQL migration tests with explicit test-database safety checks.
- Browser Playwright smoke journeys for verification, reset, invitation and login.

## Acceptance gate

Milestone 3.1 is complete only after the migration, authorization matrix, test suite and frontend flows pass and an independent security review identifies no critical unresolved issue.
