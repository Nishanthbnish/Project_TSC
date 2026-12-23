# Milestone 4 Test Evidence

## Executed automated tests

- Backend build: passed.
- Backend tests: 7 passed, 0 failed.
- Frontend production build: passed.
- Frontend lint: passed.
- Playwright smoke tests: 2 passed, 0 failed.
- PostgreSQL migration: 20261223142712 applied successfully.
- Local health: frontend, live, ready, OpenAPI and template endpoint passed.

## Runtime workflow evidence

- Created verification application `VER-2026-000001`.
- Draft application contained one clearly labelled demonstration requirement.
- Uploaded a fictional PDF document through authenticated multipart upload.
- Document returned `DevelopmentPassed` scan status and version 1.
- Submitted application changed status to `Submitted`.
- Verification requirement endpoint requires authentication and returned 401 anonymously.

## Not yet tested

- Full administrator evidence and application approval workflow.
- Cross-tenant document download denial with two organizations.
- Expiry and notification processing.
- Concurrent verification decisions.
- Native PostgreSQL integration test host automation.
- Malware scanner production adapter.
- Full end-to-end Playwright buyer/supplier verification workflow.
