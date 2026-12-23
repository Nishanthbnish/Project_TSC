# Milestone 4.1 Findings and Resolutions

## Resolution Summary
- Added exact `DocumentVersionId` references for evidence and malware scan results.
- Separated verification read roles from privileged review roles.
- MFA verification now requires both `amr=mfa` and `mfa_completed=true` claims.
- Centralized organization access-role canonicalization is used for invitations and member updates.
- Replaced the global one-key rate limiter with endpoint, identity/IP partitioned identity-sensitive limiting.
- Retained non-mutating database readiness checks.
- Retained centralized trading eligibility evaluation.

## Remaining Items
- Fresh-database and migration-from-base automation.
- Cross-tenant integration tests.
- Concurrent invitation and decision tests.
- Production Data Protection key strategy.
- Production malware scanner integration.
