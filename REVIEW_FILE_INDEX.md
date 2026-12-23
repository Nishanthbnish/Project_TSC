# REVIEW FILE INDEX — AgriTrade Nexus / Project_TSC

Repository-rooted review index for the Milestone 4.1 independent architectural review.  
Scope date: 2026-12-23.  
This index is descriptive only: no new feature implementation or Milestone 5 work is included.

## Sharing/redaction rules

- **Sensitive configuration: Yes** means the file contains or references credentials, connection strings, secrets, Data Protection key paths, authentication configuration or secret-bearing runtime configuration. It must be reviewed/redacted before external sharing.
- **Sensitive configuration: No** means no live secret is present in the inspected source. Test-only credentials and placeholders are not live secrets.
- Never share `.local-data-protection-keys/`, `.local-document-storage/`, user secrets, authentication cookies, tokens or actual business-document binaries.

## 1. Core DbContext and entity configurations

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/AgriTradeDbContext.cs` | EF Core DbContext and all table/schema, key, index, relationship and schema mappings. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/AgriTradeDbContextModelSnapshot.cs` | Current EF model snapshot for migration diffing. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Identity/ApplicationUser.cs` | Identity user entity. | P0 | No | No |
| `src/backend/AgriTrade.Api/Organizations/Organization.cs` | Tenant organization and concurrency entity. | P1 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationMember.cs` | Organization membership lifecycle entity. | P0 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationMemberRole.cs` | Organization access-role entity. | P0 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationBusinessRole.cs` | Organization business-role entity. | P1 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationInvitation.cs` | Invitation token hash and expiry entity. | P0 | No | No |
| `src/backend/AgriTrade.Api/Audit/AuditEvent.cs` | Audit event persistence entity. | P1 | No | No |

## 2. EF Core migrations and designer files

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223093037_InitialFoundation.cs` | Initial foundation migration. | P1 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223093037_InitialFoundation.Designer.cs` | EF designer metadata for initial migration. | P1 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223102537_Milestone3IdentityOrganizations.cs` | Identity and organization migration. | P0 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223102537_Milestone3IdentityOrganizations.Designer.cs` | EF designer metadata for identity/organization migration. | P0 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223142311_Milestone4BusinessVerificationDocuments.cs` | Neutralized stale legacy migration artifact; retained for repository/history review and not the applied migration. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223142712_Milestone4BusinessVerificationDocuments.cs` | Applied Milestone 4 verification/document migration. | P0 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223142712_Milestone4BusinessVerificationDocuments.Designer.cs` | EF designer metadata for applied Milestone 4 migration. | P0 | No | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223154944_Milestone41DocumentVersionEvidence.cs` | Exact document-version evidence and scan-result migration. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Infrastructure/Persistence/Migrations/20261223154944_Milestone41DocumentVersionEvidence.Designer.cs` | EF designer metadata for the exact-version migration. | P0 | Yes | No |

## 3. Authentication and authorization controllers

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Controllers/AuthController.cs` | Registration, login, MFA, password reset and email verification. | P0 | Yes | Yes |
| `src/backend/AgriTrade.Api/Controllers/AdminController.cs` | Development-only platform administrator provisioning. | P0 | No | Yes |
| `src/backend/AgriTrade.Api/Shared/Authorization/SessionAssurance.cs` | Centralized current-session MFA claim assurance. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Shared/Authorization/OrganizationRolePolicy.cs` | Canonical organization role and delegation policy. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Identity/IEmailDeliveryAdapter.cs` | Email adapter abstraction. | P2 | No | No |
| `src/backend/AgriTrade.Api/Identity/DevelopmentEmailDeliveryAdapter.cs` | Development-only email delivery implementation. | P2 | No | No |

## 4. Organization and membership controllers

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Controllers/OrganizationsController.cs` | Organization creation, switching, invitations and membership lifecycle. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Organizations/Organization.cs` | Organization status and tenant root. | P1 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationMember.cs` | Active/suspended/removed membership state. | P0 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationMemberRole.cs` | Member role assignments. | P0 | No | No |
| `src/backend/AgriTrade.Api/Organizations/OrganizationInvitation.cs` | Invitation status, expiry and token hash. | P0 | No | No |
| `src/backend/AgriTrade.Api/Identity/InvitationTokenSecurity.cs` | Invitation token hash and verification. | P0 | No | No |

## 5. Verification and platform review controllers

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Controllers/VerificationController.cs` | Verification requirements, applications, evidence, decisions, downloads and eligibility. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Controllers/AdminController.cs` | Platform administrator provisioning and privileged session provisioning. | P0 | No | Yes |

## 6. Document security, storage and malware scanning

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Documents/DocumentSecurityValidator.cs` | Extension, size, MIME and signature validation. | P0 | No | No |
| `src/backend/AgriTrade.Api/Storage/IDocumentStorage.cs` | Document storage abstraction. | P1 | No | No |
| `src/backend/AgriTrade.Api/Storage/LocalDocumentStorage.cs` | Local document storage implementation. | P1 | No | No |
| `src/backend/AgriTrade.Api/Documents/IMalwareScanner.cs` | Malware scanner abstraction. | P0 | No | No |
| `src/backend/AgriTrade.Api/Documents/DevelopmentMalwareScanner.cs` | Development-only scanner adapter; throws outside Development. | P0 | No | No |

## 7. Document and verification domain entities

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Documents/BusinessDocument.cs` | Mutable document aggregate metadata plus current storage reference. | P0 | No | No |
| `src/backend/AgriTrade.Api/Documents/DocumentVersion.cs` | Immutable exact document-version metadata. | P0 | No | No |
| `src/backend/AgriTrade.Api/Documents/DocumentScanResult.cs` | Exact document and optional document-version scan result. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Verification/VerificationRequirement.cs` | Verification requirement catalog. | P1 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationRequirementVersion.cs` | Versioned verification requirement. | P1 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationApplication.cs` | Verification application state and concurrency fields. | P0 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationApplicationRequirement.cs` | Requirement status inside an application. | P0 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationEvidence.cs` | Evidence linked to document and exact document version. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Verification/VerificationStateHistory.cs` | Application state transition history. | P1 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationDecision.cs` | Administrative application decision record. | P0 | No | No |
| `src/backend/AgriTrade.Api/Verification/VerificationInformationRequest.cs` | Additional-information request record. | P1 | No | No |
| `src/backend/AgriTrade.Api/Verification/TradingEligibilityEvaluation.cs` | Eligibility evaluation persistence entity. | P1 | No | No |

## 8. Eligibility and authorization services

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Verification/Application/TradingEligibilityService.cs` | Centralized capability eligibility evaluation. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Shared/Authorization/SessionAssurance.cs` | Central session MFA assurance. | P0 | Yes | No |
| `src/backend/AgriTrade.Api/Shared/Authorization/OrganizationRolePolicy.cs` | Canonical organization role validation. | P0 | Yes | No |

## 9. Composition, health and configuration

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `src/backend/AgriTrade.Api/Program.cs` | API composition, cookies, Identity, CORS, antiforgery, rate limiting, health, storage/scanner providers and Data Protection. | P0 | Yes | Yes |
| `src/backend/AgriTrade.Api/appsettings.json` | Base ASP.NET configuration. | P2 | No | No |
| `src/backend/AgriTrade.Api/appsettings.Development.json` | Development-only ASP.NET configuration. | P2 | No | No |
| `src/backend/AgriTrade.Api/WeatherForecast.cs` | Unused template data model. | P2 | No | No |
| `src/backend/AgriTrade.Api/Controllers/WeatherForecastController.cs` | Unused template endpoint. | P2 | No | No |

## 10. Automated tests

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `tests/AgriTrade.Tests/AgriTrade.Tests.csproj` | xUnit backend test project. | P1 | No | No |
| `tests/AgriTrade.Tests/UnitTest1.cs` | EF mappings, email adapter, invitation tokens, document validation, MFA claims, role policy and exact-version mapping tests. | P0 | Yes | No |
| `src/frontend/tests/identity-foundation.spec.ts` | Playwright public authentication and dashboard redirect smoke tests. | P1 | No | No |
| `src/frontend/tests/README.md` | Playwright test instructions and scope. | P2 | No | No |
| `src/frontend/playwright.config.ts` | Playwright browser/base URL configuration. | P1 | No | No |

## 11. Milestone 4.1 review reports and status

| Relative path | Purpose | Priority | Milestone 4.1 modified | Sensitive configuration |
|---|---|---:|---|---:|
| `documents/review/milestone-4-1/FINDINGS_AND_RESOLUTIONS.md` | Milestone 4.1 findings/resolution summary. | P0 | Yes | No |
| `documents/review/milestone-4-1/SECURITY_VALIDATION.md` | Security-control validation evidence and remaining validation gaps. | P0 | Yes | No |
| `documents/review/milestone-4-1/MIGRATION_INTEGRITY_REVIEW.md` | Migration application and exact-version migration review. | P0 | Yes | No |
| `documents/review/milestone-4-1/DATABASE_INDEX_INVENTORY.md` | Review inventory of relevant PostgreSQL/EF indexes. | P1 | Yes | No |
| `documents/review/milestone-4-1/PERFORMANCE_BASELINE.md` | Build/test/performance baseline and remaining profiling work. | P1 | Yes | No |
| `documents/review/milestone-4-1/TEST_RESULTS.md` | Executed unit/build test evidence. | P0 | Yes | No |
| `documents/review/milestone-4-1/REMAINING_RISKS.md` | Explicit unresolved and deferred risks. | P0 | Yes | No |
| `PROJECT_STATUS.md` | Current phase, completed work, evidence and next action. | P0 | Yes | No |
| `CHANGELOG.md` | Chronological implementation and validation history. | P1 | Yes | No |

# Consolidated 20-finding status matrix

## Status criteria

- **Fixed and tested**: implementation source and at least an executed automated test or executed runtime/health evidence exist.
- **Fixed but not tested**: implementation source exists, but no meaningful automated test/EXPLAIN/runtime evidence covers the correction.
- **Partially fixed**: only part of the finding is addressed or remaining concurrency, integration or provider safeguards are absent.
- **Not fixed**: no substantive implementation exists.
- **Deferred**: owner-approved future scope or provider/test work, explicitly postponed.
- **Blocked**: required external decision, environment or dependency prevents completion.

| # | Finding | Classification | Actual source reference | Executed evidence / gap |
|---:|---|---|---|---|
| 1 | Verification administrator authorization | Fixed but not tested | `src/backend/AgriTrade.Api/Controllers/VerificationController.cs`: `IsReviewAdminAsync`, `DecideApplication` | Implementation separates `PlatformSuperAdministrator` and `VerificationAdministrator`; read-only auditor is not in `ReviewAdminRoles`. No role-by-role integration test has been executed. |
| 2 | Current-session MFA assurance | Fixed and tested | `src/backend/AgriTrade.Api/Shared/Authorization/SessionAssurance.cs`; `AuthController.LoginMfa`; `VerificationController.HasVerifiedSessionMfa` | Unit test verifies both MFA claims are required: 10 backend tests passed in the latest build. End-to-end privileged-session role testing remains absent. |
| 3 | Document quarantine enforcement | Fixed but not tested | `VerificationController.DownloadDocument`; `VerificationController.ReviewEvidence` | Pending/quarantined/failed/rejected exact-version checks exist. No executable cross-tenant/quarantine integration test has been run. |
| 4 | Immutable document versioning | Fixed but not tested | `VerificationController.UploadDocument`; `DocumentVersion.cs`; `VerificationEvidence.cs`; `DocumentScanResult.cs`; migration `20261223154944_*` | Migration applied and exact-version mapping unit test passed. No end-to-end historical replacement test or migration upgrade/fresh database test is present. |
| 5 | Correct trading eligibility | Fixed but not tested | `Verification/Application/TradingEligibilityService.cs`; `VerificationController.Eligibility` | Central read-only capability evaluation replaced existence-only approval logic. No eligibility-specific automated test was executed. |
| 6 | Verification state machine | Partially fixed | `VerificationController.UploadDocument`, `SubmitApplication`, `ReviewEvidence`, `DecideApplication` | Draft/correction upload and valid review/decision state guards exist, plus own-organization decision blocking. Optimistic concurrency and complete concurrency tests are absent. |
| 7 | Membership authorization hardening | Fixed but not tested | `OrganizationsController.Invite`, `UpdateMember`, `AcceptInvitation`; `OrganizationRolePolicy.cs` | Role canonicalization and owner/member stamp invalidation are implemented. Concurrent invitation acceptance and last-owner race tests are not executed. |
| 8 | MFA enrollment security | Fixed but not tested | `AuthController.MfaSetup`, `MfaVerify`, `LoginMfa` | Already-enrolled setup returns a conflict and login adds MFA claims. End-to-end MFA enrollment/login/recovery testing is absent. |
| 9 | Refactor controller responsibilities | Partially fixed | `Verification/Application/TradingEligibilityService.cs`; `VerificationController`; `OrganizationsController` | Eligibility was centralized and list projections reduced; controllers still contain significant domain orchestration. No broad application-service extraction was attempted. |
| 10 | Centralized authorization | Partially fixed | `Shared/Authorization/SessionAssurance.cs`; `OrganizationRolePolicy.cs`; `VerificationController`; `OrganizationsController` | Shared MFA and role policies exist, but membership and resource checks remain duplicated across controllers. |
| 11 | File/database consistency | Partially fixed | `VerificationController.UploadDocument`; `Storage/LocalDocumentStorage.cs` | Upload compensation deletes the new storage object on later catch, but interruption, orphan cleanup, duplicate request and failed transaction compensation require dedicated integration testing. |
| 12 | Health endpoint correction | Fixed and tested | `src/backend/AgriTrade.Api/Program.cs`: `/health/ready`; `AgriTradeDbContext.Database.CanConnectAsync` | `/health/ready` uses non-mutating `CanConnectAsync` and runtime health checks passed. |
| 13 | Rate-limiting correction | Fixed but not tested | `src/backend/AgriTrade.Api/Program.cs`: `identity-sensitive` | Endpoint plus authenticated identity/IP partitioning replaces the fixed global key. No benchmark or partition-behavior test was executed. |
| 14 | Eliminate unnecessary GET mutations | Fixed and tested | `VerificationController.Eligibility`; `TradingEligibilityService.IsEligibleAsync` | Eligibility GET is read-only. 10 backend unit tests and a successful backend build validate the current source compilation; no direct mutation-count test exists. |
| 15 | N+1 query prevention | Fixed but not tested | `VerificationController.ListApplications`; `OrganizationsController.List/Members` | Paged verification requirements and organization member roles are batched. No SQL query-count assertion or query-plan capture was executed. |
| 16 | Efficient pagination | Partially fixed | `VerificationController.ListApplications` | Page/page-size and deterministic application ordering exist; cursor pagination is not implemented. |
| 17 | Index validation | Partially fixed | `AgriTradeDbContext.cs`; migrations; `documents/review/milestone-4-1/DATABASE_INDEX_INVENTORY.md` | Composite and exact-version indexes are mapped and migration-applied. Missing/duplicate/unused index analysis and `EXPLAIN ANALYZE` with buffers are absent. |
| 18 | Migration integrity | Partially fixed | Migration 42712; migration 54944; snapshot; stale 42311 artifact | EF migration list contains 42712 and 54944 as intended; 54944 applied locally. No fresh-database and previous-milestone upgrade integration test was executed; stale 42311 source remains neutralized rather than deleted. |
| 19 | Production environment safeguards | Partially fixed | `Program.cs`; `DevelopmentEmailDeliveryAdapter.cs`; `DevelopmentMalwareScanner.cs`; `LocalDocumentStorage.cs` | Development-only scanner fails outside Development and production Data Protection key directory is fail-fast. Development email/local storage remain configured as singleton providers and have no production provider fail-safe/failover implementation. |
| 20 | Repository cleanup | Partially fixed | `Program.cs`; `WeatherForecast.cs`; `WeatherForecastController.cs`; `PROJECT_STATUS.md`; `CHANGELOG.md` | No `AddMvc` registration remains and Milestone status docs are synchronized. Template weather model/controller files remain in source. |

# Executed validation evidence

- Backend build: passed on the latest continued Milestone 4.1 validation.
- Backend unit tests: 10 passed, 0 failed.
- Unit coverage includes EF mappings, invitation tokens, document MIME/signature validation, MFA claim pairs, organization role canonicalization and exact evidence/scan document-version properties.
- EF migration `20261223154944_Milestone41DocumentVersionEvidence` was generated and applied to local PostgreSQL.
- EF migration list verified applied migration history includes the 42712 and 54944 Milestone migrations.
- Runtime health verification has passed for live and database-ready endpoints.
- Frontend production build and lint previously passed; Playwright smoke tests previously passed: 2 passed, 0 failed.
- Fresh PostgreSQL database migration, upgrade migration, role matrix integration tests, concurrency tests, EXPLAIN ANALYZE, file-failure recovery tests and query-count tests have not been executed.

# Independent review caution

Do not treat source presence or successful compilation as proof of integration behavior. Before proceeding to Milestone 5, an independent reviewer should execute the missing integration, concurrency, migration and infrastructure checks listed in `REMAINING_RISKS.md`.
