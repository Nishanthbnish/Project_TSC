# Identity and Organization Security Approval Gate

**Review date:** 2026-12-23

**Scope:** Milestone 3.1 identity, organization, membership, invitation, MFA and platform-administrator foundation.

**Source of truth:** `MASTER_SPECIFICATION.md`, `AGENTS.md`, `ARCHITECTURE_DECISIONS.md`, `SECURITY_ARCHITECTURE.md`, `AUTHORIZATION_MATRIX.md`, `DATABASE_DESIGN.md`, `DATABASE_INDEX_STRATEGY.md`.

## Executive recommendation

**Conditional approval — no Critical findings identified.** Milestone 4 should not begin until the High production blockers below are either resolved or formally accepted through independent architecture/security review.

The implementation has strong local tenant-isolation foundations and no confirmed cross-tenant read/write bypass. The most important unresolved items are production deployment choices, complete integration test automation and several authorization workflows that remain future milestones.

## Findings

### Critical

No Critical finding identified in the reviewed implementation.

### High

#### H-1 — Production Data Protection key persistence is unresolved

- **Evidence:** `src/backend/AgriTrade.Api/Program.cs:108-116`.
- The development environment persists ASP.NET Core Data Protection keys to a local directory.
- The non-development branch uses framework defaults and does not persist keys to an approved protected multi-instance store.
- Cookies and antiforgery tokens may become invalid across deployments or restarts if keys rotate or are unavailable.

- **Impact:** Production session instability, invalidation across instances and failure of security-cookie continuity.
- **Classification:** Production-only dependency.
- **Disposition:** Blocker for production. Local Milestone 3.1 approval is acceptable if deployment is not multi-instance or production.
- **Required action:** Store keys in Azure Key Vault, a database-backed key store approved by the security team, or another protected shared key repository.

#### H-2 — Platform provisioning is development-only but relies on an environment secret and a broad role endpoint

- **Evidence:** `src/backend/AgriTrade.Api/Controllers/AdminController.cs:32-97`.
- The provisioning endpoint is active only in Development.
- It is not authenticated by a principal role; it is protected by `ADMIN_PROVISIONING_KEY` and a custom header.
- It verifies that the target account has MFA enabled.
- Public registration cannot add platform roles.

- **Impact:** Any process or user able to obtain the local provision key could assign platform roles to an MFA-enabled account. It is not exposed by production environment gating.
- **Classification:** High local privilege-escalation risk if the key is disclosed; no production exposure by code environment gate.
- **Corrective control:** Keep the key out of source/logs, rotate it for shared workstations, run provisioning through a separate one-shot command and consider requiring a signed/authorized operator session.
- **Milestone 4 gate:** Independent approval is required for the provisioning threat model and key handling.

#### H-3 — Authorization test coverage does not yet prove every sensitive cross-tenant write path

- **Evidence:** Organization access checks in `src/backend/AgriTrade.Api/Controllers/OrganizationsController.cs:199-213`, `287-303`, `318`, `374-455`, `490-561`.
- Runtime smoke tests demonstrate public 401 and a buyer cross-tenant 404.
- Automated tests currently cover EF mappings and local email adapter behavior, not every GET/PUT/POST/PATCH/DELETE member and invitation action.
- **Impact:** A future controller or model change could bypass resource ownership even if the UI remains restricted.
- **Classification:** High test-gap risk.
- **Required action:** Add controller or WebApplicationFactory integration tests using a dedicated native PostgreSQL test database. Cover unauthorized update, switch, list, invite, accept, cancel and member change operations.

### Medium

#### M-1 — Membership revocation may invalidate sessions through security stamps, now validated every request

- **Evidence:** `src/backend/AgriTrade.Api/Controllers/OrganizationsController.cs:490-561` updates the member security stamp.
- `src/backend/AgriTrade.Api/Program.cs:49-52` validates security stamps with `ValidationInterval = TimeSpan.Zero` after the review fix.

- **Impact:** Suspended or removed member access is revoked on subsequent authenticated requests.
- **Status:** Corrected locally.
- **Remaining risk:** Existing browser cookies are not explicitly enumerated or revoked; security stamp validation is framework-level and should be covered by integration tests.

#### M-2 — Password reset now updates the security stamp, but recovery behavior needs integration testing

- **Evidence:** `src/backend/AgriTrade.Api/Controllers/AuthController.cs:266-276`.
- Password reset calls `UpdateSecurityStampAsync` after a successful reset.
- **Impact:** Existing sessions should be invalidated, but no automated test proves this end-to-end.
- **Status:** Hardening correction applied.
- **Required action:** Test reset of an existing account and verify previously issued cookies fail session validation.

#### M-3 — Email verification is enforced before MFA in login logic

- **Evidence:** `src/backend/AgriTrade.Api/Controllers/AuthController.cs:104-114`.
- Unconfirmed users receive HTTP 403 before MFA challenge.
- Password reset and verification responses do not disclose whether the account exists.
- Registration duplicate handling may disclose account existence by design.
- **Impact:** Prevents unverified users from reaching MFA login, but registration remains intentionally distinguishable.
- **Status:** Corrected and runtime HTTP 403 evidence observed.
- **Remaining risk:** Account enumeration remains possible on public registration if detailed duplicate behavior is acceptable to product policy. Password reset and verification resend remain enumeration-safe.

#### M-4 — Invitation replay and malformed tokens now have safe validation

- **Evidence:** `src/backend/AgriTrade.Api/Identity/InvitationTokenSecurity.cs:1-31`; `src/backend/AgriTrade.Api/Controllers/OrganizationsController.cs:374-455`.
- Invitation status and expiry are checked before membership creation.
- The token is hashed and compared with fixed-time SHA-256 comparison.
- Malformed hexadecimal input is now rejected instead of returning a server exception.
- Unit tests cover malformed, wrong and valid tokens.

- **Remaining risks:** No database-level conditional update prevents concurrent duplicate acceptance. The membership unique index `(OrganizationId, UserId)` provides the final integrity constraint, but concurrent replay behavior should be integration-tested.
- **Classification:** Medium until concurrency tested.

#### M-5 — Organization concurrency protection is not yet backed by a PostgreSQL row-version mechanism

- **Evidence:** `src/backend/AgriTrade.Api/Infrastructure/Persistence/AgriTradeDbContext.cs:56-57`.
- `Organization.RowVersion` is an EF concurrency token backed by a regular application property, not PostgreSQL `xmin` or an incrementing database trigger.
- **Impact:** Concurrent organization updates may lack a strong lost-update guarantee.
- **Required action:** Use a database-backed `xmin` mapping or increment the version in each update with an atomic condition and test conflicts.
- **Status:** Material database change deferred pending review.

#### M-6 — Platform role provisioning does not require an authenticated caller session

- **Evidence:** `src/backend/AgriTrade.Api/Controllers/AdminController.cs:32-97`.
- The endpoint uses the development secret key but does not require an existing authenticated administrator operator.
- It requires MFA on the target account.
- **Impact:** A holder of the provisioning key can assign roles without a separate operator identity.
- **Classification:** Medium local/bootstrap risk.
- **Required action:** For production and shared environments, use an authenticated, MFA-protected, audited bootstrap workflow or external identity provider.

### Low

#### L-1 — Antiforgery cookie uses HttpOnly=false as required by the frontend header pattern

- **Evidence:** `src/backend/AgriTrade.Api/Program.cs:71-77`.
- The antiforgery request cookie is visible to browser JavaScript because the token must be read and sent as `X-XSRF-TOKEN`.
- The authentication cookie remains HttpOnly.
- **Risk:** Low. Use HTTPS and Strict/SameSite production settings. Do not place secrets in the antiforgery value.

#### L-2 — CORS is restricted to a single localhost origin

- **Evidence:** `src/backend/AgriTrade.Api/Program.cs:20-24`.
- Local development credentialed CORS is explicit.
- Production origin configuration is absent and must be deployment-specific.
- **Risk:** Low locally and production-only until deployment.

#### L-3 — Local Data Protection key directory is not OS-encrypted

- **Evidence:** startup warning: “No XML encryptor configured. Key may be persisted to storage in unencrypted form.”
- `src/backend/AgriTrade.Api/Program.cs:108-116`.
- **Risk:** Low to Medium on an unmanaged workstation if repository or user profile access is compromised.
- The directory is not a Git source file and is under the API project.
- Add OS or enterprise encryption in production.

#### L-4 — Development email adapter logs verification, reset and invitation links

- **Evidence:** `src/backend/AgriTrade.Api/Identity/DevelopmentEmailDeliveryAdapter.cs`.
- This adapter is local-only, but application logs can be copied or retained.
- **Risk:** Low in local isolated development. It must be excluded from production and replaced by an approved email delivery adapter.

## Cookie, session and CSRF review

- Authentication cookie: HttpOnly, sliding expiration, 8-hour lifetime.
- Secure policy: development `SameAsRequest`, production `Always`.
- SameSite: development `Lax`, production `Strict`.
- Antiforgery: header `X-XSRF-TOKEN`, separate antiforgery cookie, validated by MVC/Minimal HTTP pipeline.
- Security stamp validation: `TimeSpan.Zero` means validation on each request after the review correction.
- Password reset: successful reset updates security stamp.
- Missing production concern: persistent shared Data Protection keys and CORS origin policy.

## Authorization test evidence

| Scenario | Evidence | Status |
|---|---|---|
| Public organization list | Runtime smoke result HTTP 401 | Passed |
| Buyer accessing own organization | Runtime smoke result HTTP 200 | Passed |
| Buyer accessing supplier organization | Runtime smoke result HTTP 404 | Passed |
| Dashboard unauthenticated redirect | Playwright test | Passed |
| Homepage/login public route | Playwright test | Passed |
| Malformed invitation token | Unit test | Passed |
| Wrong invitation token | Unit test | Passed |
| Valid invitation token hash | Unit test | Passed |
| Identity entity and unique index mapping | Unit tests | Passed |
| Unverified login | Runtime smoke HTTP 403 | Passed |
| Password reset generic response | Runtime smoke 202-style response | Passed |
| Suspended/removed member access | Not automatically browser-tested | Blocked |
| Invitation replay | Not integration-tested | Blocked |
| Concurrent invitation acceptance | Not integration-tested | Blocked |
| Concurrent organization update | Not integration-tested | Blocked |
| MFA login browser journey | Not browser-tested | Blocked |
| Platform provisioning role policy | Not integration-tested | Blocked |

## Automated test evidence

- Backend tests: 5 passed, 0 failed.
- Playwright tests: 2 passed, 0 failed.
- Frontend health: frontend, live, ready, OpenAPI and template endpoint passed.
- Backend build: passed after security corrections.

## Secret and source review

No real database, application or administrator password was found in committed source files.

- Test-only database password `test-only` is a deliberately fake test connection password.
- README and database setup documentation use `<local-secret>` placeholders.
- Local Data Protection key directory is excluded from Git.
- Playwright test artifacts were excluded and removed.
- Verification/reset/invitation links are held by the development email sink and must never be implemented by production adapter logging.

## Local development blockers

- Native PostgreSQL test database automation is not complete.
- No integration test host or dedicated test database exists yet.
- Browser MFA, reset, verification and invitation journeys are not complete.
- SMTP and external identity provider are not needed locally for current approval.

## Production-only dependencies

- Approved production Data Protection key store.
- Production CORS origin and HTTPS deployment policy.
- Approved email provider adapter.
- External OIDC provider or formal alternative identity model.
- Production secret/key rotation and incident runbooks.
- MFA recovery/administrator reauthentication policy.

## Milestone 4 recommendation

**Do not begin Milestone 4 immediately.**

Proceed to Milestone 4 only after:

1. Independent review accepts H-1 production key-storage dependency.
2. Independent review accepts or hardens H-2 platform provisioning.
3. H-3 integration authorization tests cover organization writes, invitations, membership changes and platform routes.
4. M-4 concurrent invitation replay and M-5 organization concurrency protections are tested or explicitly deferred.
5. M-2 password-reset session invalidation is proven by integration test.
6. M-1 suspended/removed member access is proven by integration test.

If these conditions are recorded as accepted and the local native test database is in place, Milestone 4 may begin for planning, but no external verification or document implementation should proceed before the security gate is formally closed.
